using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Users.Commands;

public sealed record UpdateAccountStatusCommand(
    string AccountId,
    string Status,
    string? Reason = null,
    string? IpAddress = null,
    string? CorrelationId = null);

/// <summary>
/// Updates administrative account status (HOAT_DONG / DA_KHOA) for ADM-01 and records
/// an audit trail entry in NHAT_KY_HE_THONG inside a MongoDB transaction.
/// Guards against self-lockout and locking the last active ADMIN account.
/// </summary>
public sealed class UpdateAccountStatusCommandHandler
{
    private const string AccountsTableName = "TAI_KHOAN";

    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IAdminAccountRepository _adminAccountRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public UpdateAccountStatusCommandHandler(
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IAdminAccountRepository adminAccountRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _adminAccountRepository = adminAccountRepository ?? throw new ArgumentNullException(nameof(adminAccountRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<UpdateAccountStatusResultDto> HandleAsync(
        UpdateAccountStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để thực hiện thao tác này.");
        }

        var (accountId, targetStatus, normalizedReason) = AdminAccountValidators.ValidateUpdateStatus(
            command.AccountId,
            command.Status,
            command.Reason);

        var actorAccountId = _currentUserService.AccountId;

        if (string.Equals(accountId, actorAccountId, StringComparison.Ordinal) &&
            string.Equals(targetStatus, Account.LockedStatus, StringComparison.Ordinal))
        {
            throw new ConflictAppException(
                "CANNOT_LOCK_SELF",
                "Bạn không thể tự khóa tài khoản quản trị đang đăng nhập.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var utcNow = _dateTimeProvider.UtcNow;
            var target = await _accountRepository.GetByIdAsync(accountId, ct);
            if (target is null)
            {
                throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");
            }

            if (string.Equals(target.Status, targetStatus, StringComparison.Ordinal))
            {
                throw new ConflictAppException(
                    "ACCOUNT_STATUS_UNCHANGED",
                    $"Tài khoản hiện đã ở trạng thái '{targetStatus}'.");
            }

            if (!target.CanTransitionAdministrativeStatusTo(targetStatus))
            {
                throw new ConflictAppException(
                    "INVALID_ACCOUNT_STATUS_TRANSITION",
                    $"Không thể chuyển trạng thái tài khoản từ '{target.Status}' sang '{targetStatus}'. Chỉ hỗ trợ chuyển đổi giữa '{Account.ActiveStatus}' và '{Account.LockedStatus}'.");
            }

            if (string.Equals(targetStatus, Account.LockedStatus, StringComparison.Ordinal) &&
                target.IsActive())
            {
                var targetActiveRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(
                    target.Id,
                    utcNow,
                    ct);

                if (targetActiveRoles.Contains(Role.AdminRoleCode, StringComparer.Ordinal))
                {
                    var activeAdminCount = await _adminAccountRepository.CountActiveAccountsWithRoleAsync(
                        Role.AdminRoleCode,
                        utcNow,
                        ct);

                    if (activeAdminCount <= 1)
                    {
                        throw new ConflictAppException(
                            "CANNOT_LOCK_LAST_ADMIN",
                            "Không thể khóa tài khoản ADMIN đang hoạt động cuối cùng của hệ thống.");
                    }
                }
            }

            var previousStatus = target.Status;
            target.ApplyAdministrativeStatus(targetStatus, utcNow);
            await _adminAccountRepository.UpdateAdministrativeStatusAsync(target, ct);

            var newData = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["trang_thai"] = target.Status
            };

            if (!string.IsNullOrWhiteSpace(normalizedReason))
            {
                newData["ly_do"] = normalizedReason;
            }

            var auditLog = new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: actorAccountId,
                action: string.Equals(targetStatus, Account.LockedStatus, StringComparison.Ordinal)
                    ? SystemAuditLog.ActionLockAccount
                    : SystemAuditLog.ActionUnlockAccount,
                tableName: AccountsTableName,
                recordId: target.Id,
                oldData: new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["trang_thai"] = previousStatus
                },
                newData: newData,
                ipAddress: string.IsNullOrWhiteSpace(command.IpAddress) ? null : command.IpAddress.Trim(),
                createdAtUtc: utcNow,
                resourceType: AccountsTableName,
                resourceId: target.Id,
                result: SystemAuditLog.ResultSuccess,
                correlationId: string.IsNullOrWhiteSpace(command.CorrelationId) ? null : command.CorrelationId.Trim());

            await _auditLogRepository.CreateAsync(auditLog, ct);

            var actionMessage = string.Equals(targetStatus, Account.LockedStatus, StringComparison.Ordinal)
                ? "Đã khóa tài khoản thành công."
                : "Đã mở khóa tài khoản thành công.";

            return new UpdateAccountStatusResultDto(
                AccountId: target.Id,
                Username: target.Username,
                PreviousStatus: previousStatus,
                Status: target.Status,
                FailedLoginCount: target.FailedLoginCount,
                LockedUntilUtc: target.LockedUntilUtc,
                UpdatedAtUtc: target.UpdatedAtUtc,
                AuditLogId: auditLog.Id,
                Message: actionMessage);
        }, cancellationToken);
    }
}
