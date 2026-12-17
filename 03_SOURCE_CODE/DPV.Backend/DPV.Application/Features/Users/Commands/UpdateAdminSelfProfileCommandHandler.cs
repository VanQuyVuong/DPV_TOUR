using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Users.Commands;

public sealed record UpdateAdminSelfProfileCommand(
    string? PhoneNumber = null,
    bool PhoneNumberProvided = false,
    string? FullName = null,
    bool FullNameProvided = false,
    DateTime? BirthDateUtc = null,
    bool BirthDateProvided = false,
    string? Gender = null,
    bool GenderProvided = false,
    string? Address = null,
    bool AddressProvided = false,
    string? Note = null,
    bool NoteProvided = false,
    string? IpAddress = null,
    string? CorrelationId = null);

/// <summary>
/// Allows the authenticated ADMIN to update only safe personal contact fields on their own
/// TAI_KHOAN (so_dien_thoai) and linked HO_SO_NHAN_SU (if present), recording an audit entry
/// in NHAT_KY_HE_THONG inside a MongoDB transaction. Never allows editing roles, status, username, or email.
/// </summary>
public sealed class UpdateAdminSelfProfileCommandHandler
{
    private const string AccountsTableName = "TAI_KHOAN";

    private readonly ICurrentUserService _currentUserService;
    private readonly IAdminProfileRepository _adminProfileRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UpdateAdminSelfProfileCommandHandler(
        ICurrentUserService currentUserService,
        IAdminProfileRepository adminProfileRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _adminProfileRepository = adminProfileRepository ?? throw new ArgumentNullException(nameof(adminProfileRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<UpdateAdminSelfProfileResultDto> HandleAsync(
        UpdateAdminSelfProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để cập nhật hồ sơ quản trị.");
        }

        var validated = AdminProfileValidators.ValidateSelfProfileUpdate(
            phoneNumber: command.PhoneNumber,
            phoneNumberProvided: command.PhoneNumberProvided,
            fullName: command.FullName,
            fullNameProvided: command.FullNameProvided,
            birthDateUtc: command.BirthDateUtc,
            birthDateProvided: command.BirthDateProvided,
            gender: command.Gender,
            genderProvided: command.GenderProvided,
            address: command.Address,
            addressProvided: command.AddressProvided,
            note: command.Note,
            noteProvided: command.NoteProvided,
            utcNow: _dateTimeProvider.UtcNow);

        var actorAccountId = _currentUserService.AccountId;

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var utcNow = _dateTimeProvider.UtcNow;
            var current = await _adminProfileRepository.GetAdminSelfProfileAsync(actorAccountId, utcNow, ct);
            if (current is null)
            {
                throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản quản trị.");
            }

            if (!string.Equals(current.Account.Status, Account.ActiveStatus, StringComparison.Ordinal))
            {
                throw new ForbiddenAppException("ACCOUNT_NOT_ACTIVE", "Tài khoản quản trị hiện không ở trạng thái hoạt động.");
            }

            if (validated.HasAnyStaffOnlyField && current.StaffProfile is null)
            {
                throw new ConflictAppException(
                    "STAFF_PROFILE_NOT_FOUND",
                    "Tài khoản quản trị hiện chưa liên kết hồ sơ nhân sự (HO_SO_NHAN_SU); chỉ có thể cập nhật số điện thoại tài khoản.");
            }

            var oldData = new Dictionary<string, string?>(StringComparer.Ordinal);
            var newData = new Dictionary<string, string?>(StringComparer.Ordinal);

            if (validated.HasPhoneNumber)
            {
                oldData["so_dien_thoai"] = current.Account.PhoneNumber;
                newData["so_dien_thoai"] = validated.PhoneNumber;

                await _adminProfileRepository.UpdateAccountContactAsync(
                    actorAccountId,
                    validated.PhoneNumber,
                    utcNow,
                    ct);
            }

            if (current.StaffProfile is not null && (validated.HasAnyStaffOnlyField || validated.HasPhoneNumber))
            {
                var nextFullName = validated.HasFullName ? validated.FullName! : current.StaffProfile.FullName;
                var nextBirthDate = validated.HasBirthDateUtc ? validated.BirthDateUtc : current.StaffProfile.BirthDateUtc;
                var nextGender = validated.HasGender ? validated.Gender : current.StaffProfile.Gender;
                var nextStaffPhone = validated.HasPhoneNumber ? validated.PhoneNumber : current.StaffProfile.PhoneNumber;
                var nextAddress = validated.HasAddress ? validated.Address : current.StaffProfile.Address;
                var nextNote = validated.HasNote ? validated.Note : current.StaffProfile.Note;

                if (validated.HasFullName)
                {
                    oldData["ho_ten"] = current.StaffProfile.FullName;
                    newData["ho_ten"] = nextFullName;
                }

                if (validated.HasBirthDateUtc)
                {
                    oldData["ngay_sinh"] = current.StaffProfile.BirthDateUtc?.ToString("O");
                    newData["ngay_sinh"] = nextBirthDate?.ToString("O");
                }

                if (validated.HasGender)
                {
                    oldData["gioi_tinh"] = current.StaffProfile.Gender;
                    newData["gioi_tinh"] = nextGender;
                }

                if (validated.HasAddress)
                {
                    oldData["dia_chi"] = current.StaffProfile.Address;
                    newData["dia_chi"] = nextAddress;
                }

                if (validated.HasNote)
                {
                    oldData["ghi_chu"] = current.StaffProfile.Note;
                    newData["ghi_chu"] = nextNote;
                }

                await _adminProfileRepository.UpdateLinkedStaffProfileAsync(
                    staffProfileId: current.StaffProfile.StaffProfileId,
                    fullName: nextFullName,
                    birthDateUtc: nextBirthDate,
                    gender: nextGender,
                    phoneNumber: nextStaffPhone,
                    address: nextAddress,
                    note: nextNote,
                    cancellationToken: ct);
            }

            var auditLog = new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: actorAccountId,
                action: AdminAuditActions.UpdateAdminProfile,
                tableName: AccountsTableName,
                recordId: actorAccountId,
                oldData: oldData,
                newData: newData,
                ipAddress: string.IsNullOrWhiteSpace(command.IpAddress) ? null : command.IpAddress.Trim(),
                createdAtUtc: utcNow,
                resourceType: AccountsTableName,
                resourceId: actorAccountId,
                result: SystemAuditLog.ResultSuccess,
                correlationId: string.IsNullOrWhiteSpace(command.CorrelationId) ? null : command.CorrelationId.Trim());

            await _auditLogRepository.CreateAsync(auditLog, ct);

            var updatedProfile = await _adminProfileRepository.GetAdminSelfProfileAsync(actorAccountId, utcNow, ct)
                ?? throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản quản trị sau khi cập nhật.");

            return new UpdateAdminSelfProfileResultDto(
                Profile: updatedProfile,
                AuditLogId: auditLog.Id,
                Message: "Đã cập nhật hồ sơ quản trị thành công.");
        }, cancellationToken);
    }
}
