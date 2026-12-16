using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.DTOs;
using DPV.Application.Features.Identity.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Identity.Commands;

public sealed record VerifyRegisterOtpCommand(
    string Email,
    string Otp);

/// <summary>
/// Verifies a registration OTP (strictly against active otp_hash, never previous backup hash)
/// and atomically consumes DANG_KY_CHO_XAC_MINH while creating TAI_KHOAN and TAI_KHOAN_VAI_TRO (KHACH_HANG)
/// inside a MongoDB Replica Set transaction.
/// Does NOT create KHACH_HANG / HO_SO_NHAN_SU and does NOT issue a JWT access token.
/// </summary>
public sealed class VerifyRegisterOtpCommandHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPendingRegistrationRepository _pendingRegistrationRepository;
    private readonly IOtpService _otpService;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public VerifyRegisterOtpCommandHandler(
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IPendingRegistrationRepository pendingRegistrationRepository,
        IOtpService otpService,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _pendingRegistrationRepository = pendingRegistrationRepository ?? throw new ArgumentNullException(nameof(pendingRegistrationRepository));
        _otpService = otpService ?? throw new ArgumentNullException(nameof(otpService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<VerifyRegisterOtpResultDto> HandleAsync(
        VerifyRegisterOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var policy = _otpService.Policy;
        IdentityValidators.ValidateVerifyRegisterOtp(command, policy.CodeLength);

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var otp = command.Otp.Trim();
        var utcNow = _dateTimeProvider.UtcNow;

        var pending = await _pendingRegistrationRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (pending is null)
        {
            throw new BadRequestAppException(
                "INVALID_OTP",
                "Mã OTP không hợp lệ hoặc phiên đăng ký không còn hiệu lực.");
        }

        if (pending.IsExpired(utcNow))
        {
            await _pendingRegistrationRepository.DeleteByIdAsync(pending.Id, cancellationToken);
            throw new BadRequestAppException(
                "REGISTRATION_EXPIRED",
                "Phiên đăng ký đã hết hạn sau 30 phút. Vui lòng thực hiện đăng ký lại.");
        }

        if (pending.HasExceededMaxAttempts(policy.MaxFailedAttempts))
        {
            throw new TooManyRequestsAppException(
                "OTP_MAX_ATTEMPTS_EXCEEDED",
                $"Bạn đã nhập sai mã OTP quá {policy.MaxFailedAttempts} lần. Mã OTP hiện tại không còn hiệu lực, vui lòng yêu cầu gửi lại mã mới.");
        }

        if (pending.IsOtpExpired(utcNow))
        {
            throw new BadRequestAppException(
                "OTP_EXPIRED",
                "Mã OTP đã hết hạn. Vui lòng yêu cầu gửi lại mã OTP mới.");
        }

        // Verify strictly against active OtpHash (never PreviousOtpHash) using constant-time comparison.
        if (!_otpService.VerifyHash(normalizedEmail, otp, pending.OtpHash))
        {
            var updatedAttempts = await _pendingRegistrationRepository.IncrementFailedAttemptsAsync(
                pending.Id,
                pending.OtpHash,
                utcNow,
                cancellationToken);

            if (updatedAttempts >= policy.MaxFailedAttempts)
            {
                throw new TooManyRequestsAppException(
                    "OTP_MAX_ATTEMPTS_EXCEEDED",
                    $"Bạn đã nhập sai mã OTP {policy.MaxFailedAttempts} lần. Mã OTP hiện tại đã bị vô hiệu, vui lòng yêu cầu gửi lại mã mới.");
            }

            throw new BadRequestAppException(
                "INVALID_OTP",
                "Mã OTP không chính xác. Vui lòng kiểm tra lại.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var txNow = _dateTimeProvider.UtcNow;

            var consumed = await _pendingRegistrationRepository.FindOneAndDeleteForVerificationAsync(
                pendingId: pending.Id,
                expectedOtpHash: pending.OtpHash,
                utcNow: txNow,
                maxFailedAttempts: policy.MaxFailedAttempts,
                cancellationToken: ct);

            if (consumed is null)
            {
                throw new ConflictAppException(
                    "OTP_ALREADY_USED_OR_INVALID",
                    "Mã OTP đã được sử dụng, đã hết hạn hoặc đã được thay thế bởi mã OTP mới.");
            }

            if (await _accountRepository.ExistsByEmailAsync(consumed.Email, ct))
            {
                throw new ConflictAppException(
                    "EMAIL_ALREADY_EXISTS",
                    "Email đã được sử dụng bởi một tài khoản khác.");
            }

            if (await _accountRepository.ExistsByUsernameAsync(consumed.Username, ct))
            {
                throw new ConflictAppException(
                    "USERNAME_ALREADY_EXISTS",
                    "Tên đăng nhập đã được sử dụng bởi một tài khoản khác. Vui lòng đăng ký lại với tên đăng nhập khác.");
            }

            var customerRole = await _roleRepository.GetByCodeAsync(Role.CustomerRoleCode, ct)
                ?? throw new InvalidOperationException(
                    "Không tìm thấy vai trò mặc định 'KHACH_HANG' trong collection VAI_TRO. Vui lòng khởi tạo Schema V2 trước.");

            var accountId = _accountRepository.GenerateId();
            var assignmentId = _roleRepository.GenerateAssignmentId();

            var account = Account.CreateVerifiedCustomerRegistration(
                id: accountId,
                username: consumed.Username,
                normalizedEmail: consumed.Email,
                passwordHash: consumed.PasswordHash,
                utcNow: txNow);

            var roleAssignment = new AccountRoleAssignment(
                id: assignmentId,
                accountId: account.Id,
                roleId: customerRole.Id,
                assignedAtUtc: txNow,
                endedAtUtc: null,
                assignedByAccountId: null,
                reason: "Đăng ký khách hàng công khai qua xác minh Email OTP");

            await _accountRepository.CreateAsync(account, ct);
            await _roleRepository.AssignRoleAsync(roleAssignment, ct);

            return new VerifyRegisterOtpResultDto(
                AccountId: account.Id,
                Username: account.Username,
                Email: account.Email,
                Roles: [Role.CustomerRoleCode],
                Status: account.Status,
                EmailVerified: account.IsEmailVerified,
                Message: "Đăng ký và xác minh Email thành công. Vui lòng đăng nhập bằng tên đăng nhập và mật khẩu.");
        }, cancellationToken);
    }
}
