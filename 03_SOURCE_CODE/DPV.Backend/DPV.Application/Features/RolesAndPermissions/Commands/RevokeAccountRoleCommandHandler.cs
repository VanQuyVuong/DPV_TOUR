using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Application.Features.RolesAndPermissions.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.RolesAndPermissions.Commands;

public sealed record RevokeAccountRoleCommand(
    string AccountId,
    string RoleCode,
    string? Reason = null,
    string? IpAddress = null,
    string? CorrelationId = null);

/// <summary>
/// Revokes an active role assignment by setting TAI_KHOAN_VAI_TRO.ngay_ket_thuc = utcNow,
/// recording append-only LICH_SU_VAI_TRO and NHAT_KY_HE_THONG entries atomically inside a
/// MongoDB transaction. Guards against self ADMIN revocation, revoking the last active ADMIN,
/// and leaving an account with zero active roles.
/// </summary>
public sealed class RevokeAccountRoleCommandHandler
{
    private const string RoleAssignmentTableName = "TAI_KHOAN_VAI_TRO";
    private const string AccountResourceType = "TAI_KHOAN";

    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IAdminAccountRepository _adminAccountRepository;
    private readonly IAdminRoleManagementRepository _roleManagementRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RevokeAccountRoleCommandHandler(
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IAdminAccountRepository adminAccountRepository,
        IAdminRoleManagementRepository roleManagementRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _adminAccountRepository = adminAccountRepository ?? throw new ArgumentNullException(nameof(adminAccountRepository));
        _roleManagementRepository = roleManagementRepository ?? throw new ArgumentNullException(nameof(roleManagementRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<RevokeAccountRoleResultDto> HandleAsync(
        RevokeAccountRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để thực hiện thao tác này.");
        }

        var (accountId, roleCode, normalizedReason) = AdminRoleValidators.ValidateRevokeRole(
            command.AccountId,
            command.RoleCode,
            command.Reason);

        var actorAccountId = _currentUserService.AccountId;

        if (string.Equals(accountId, actorAccountId, StringComparison.Ordinal) &&
            string.Equals(roleCode, Role.AdminRoleCode, StringComparison.Ordinal))
        {
            throw new ConflictAppException(
                "CANNOT_REVOKE_OWN_ADMIN_ROLE",
                "Bạn không thể tự thu hồi vai trò ADMIN của tài khoản đang đăng nhập.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var utcNow = _dateTimeProvider.UtcNow;
            var targetAccount = await _accountRepository.GetByIdAsync(accountId, ct);
            if (targetAccount is null)
            {
                throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");
            }

            var role = await _roleRepository.GetByCodeAsync(roleCode, ct);
            if (role is null)
            {
                throw new NotFoundAppException("ROLE_NOT_FOUND", $"Không tìm thấy vai trò '{roleCode}' trong danh mục VAI_TRO.");
            }

            var effectiveAssignments = await _roleManagementRepository.GetEffectiveAssignmentsByAccountIdAsync(
                targetAccount.Id,
                utcNow,
                ct);

            var targetAssignment = effectiveAssignments.FirstOrDefault(a =>
                string.Equals(a.RoleId, role.Id, StringComparison.Ordinal));

            if (targetAssignment is null)
            {
                throw new ConflictAppException(
                    "ROLE_NOT_ASSIGNED",
                    $"Tài khoản '{targetAccount.Username}' hiện không giữ vai trò '{role.Code}'.");
            }

            if (string.Equals(role.Code, Role.AdminRoleCode, StringComparison.Ordinal) &&
                targetAccount.IsActive())
            {
                var activeAdminCount = await _adminAccountRepository.CountActiveAccountsWithRoleAsync(
                    Role.AdminRoleCode,
                    utcNow,
                    ct);

                if (activeAdminCount <= 1)
                {
                    throw new ConflictAppException(
                        "CANNOT_REVOKE_LAST_ADMIN_ROLE",
                        "Không thể thu hồi vai trò ADMIN của tài khoản quản trị đang hoạt động cuối cùng.");
                }
            }

            if (effectiveAssignments.Count <= 1)
            {
                throw new ConflictAppException(
                    "CANNOT_REVOKE_LAST_ROLE",
                    "Không thể thu hồi vai trò cuối cùng của tài khoản. Tài khoản phải giữ ít nhất một vai trò hiệu lực.");
            }

            await _roleManagementRepository.EndAssignmentAsync(targetAssignment.Id, utcNow, ct);

            var historyEntry = new RoleHistoryEntry(
                id: _roleManagementRepository.GenerateRoleHistoryId(),
                accountId: targetAccount.Id,
                roleId: role.Id,
                action: AdminAuditActions.RevokeRole,
                startedAtUtc: targetAssignment.AssignedAtUtc,
                endedAtUtc: utcNow,
                performedByAccountId: actorAccountId,
                reason: normalizedReason,
                createdAtUtc: utcNow);

            await _roleManagementRepository.CreateRoleHistoryAsync(historyEntry, ct);

            var newAuditData = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["tai_khoan_id"] = targetAccount.Id,
                ["ten_dang_nhap"] = targetAccount.Username,
                ["vai_tro"] = role.Code,
                ["ngay_ket_thuc"] = utcNow.ToString("O")
            };

            if (!string.IsNullOrWhiteSpace(normalizedReason))
            {
                newAuditData["ly_do"] = normalizedReason;
            }

            var auditLog = new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: actorAccountId,
                action: AdminAuditActions.RevokeRole,
                tableName: RoleAssignmentTableName,
                recordId: targetAssignment.Id,
                oldData: new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["vai_tro"] = role.Code,
                    ["ngay_gan"] = targetAssignment.AssignedAtUtc.ToString("O"),
                    ["ngay_ket_thuc"] = targetAssignment.EndedAtUtc?.ToString("O")
                },
                newData: newAuditData,
                ipAddress: string.IsNullOrWhiteSpace(command.IpAddress) ? null : command.IpAddress.Trim(),
                createdAtUtc: utcNow,
                resourceType: AccountResourceType,
                resourceId: targetAccount.Id,
                result: SystemAuditLog.ResultSuccess,
                correlationId: string.IsNullOrWhiteSpace(command.CorrelationId) ? null : command.CorrelationId.Trim());

            await _auditLogRepository.CreateAsync(auditLog, ct);

            var remainingRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(targetAccount.Id, utcNow, ct);

            return new RevokeAccountRoleResultDto(
                AccountId: targetAccount.Id,
                Username: targetAccount.Username,
                RevokedRoleCode: role.Code,
                RevokedRoleName: role.Name,
                RevokedAtUtc: utcNow,
                RoleHistoryId: historyEntry.Id,
                AuditLogId: auditLog.Id,
                RemainingActiveRoles: remainingRoles,
                Message: $"Đã thu hồi vai trò '{role.Code}' khỏi tài khoản '{targetAccount.Username}'.");
        }, cancellationToken);
    }
}
