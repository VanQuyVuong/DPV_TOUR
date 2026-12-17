using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.RolesAndPermissions.DTOs;
using DPV.Application.Features.RolesAndPermissions.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.RolesAndPermissions.Commands;

public sealed record AssignAccountRoleCommand(
    string AccountId,
    string RoleCode,
    string? Reason = null,
    DateTime? EndsAtUtc = null,
    string? IpAddress = null,
    string? CorrelationId = null);

/// <summary>
/// Assigns an official Schema V2 role to an active account (or reactivates a previously ended
/// assignment to satisfy uq_tai_khoan_vai_tro), recording append-only LICH_SU_VAI_TRO and
/// NHAT_KY_HE_THONG entries atomically inside a MongoDB Replica Set transaction.
/// </summary>
public sealed class AssignAccountRoleCommandHandler
{
    private const string RoleAssignmentTableName = "TAI_KHOAN_VAI_TRO";
    private const string AccountResourceType = "TAI_KHOAN";

    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IAdminRoleManagementRepository _roleManagementRepository;
    private readonly ISystemAuditLogRepository _auditLogRepository;
    private readonly ITransactionUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AssignAccountRoleCommandHandler(
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IAdminRoleManagementRepository roleManagementRepository,
        ISystemAuditLogRepository auditLogRepository,
        ITransactionUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _roleManagementRepository = roleManagementRepository ?? throw new ArgumentNullException(nameof(roleManagementRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<AssignAccountRoleResultDto> HandleAsync(
        AssignAccountRoleCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Yêu cầu xác thực để thực hiện thao tác này.");
        }

        var validationNow = _dateTimeProvider.UtcNow;
        var (accountId, roleCode, normalizedReason, normalizedEndsAtUtc) = AdminRoleValidators.ValidateAssignRole(
            command.AccountId,
            command.RoleCode,
            command.Reason,
            command.EndsAtUtc,
            validationNow);

        var actorAccountId = _currentUserService.AccountId;

        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            var utcNow = _dateTimeProvider.UtcNow;
            var targetAccount = await _accountRepository.GetByIdAsync(accountId, ct);
            if (targetAccount is null)
            {
                throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");
            }

            if (!targetAccount.IsActive())
            {
                throw new ConflictAppException(
                    "ACCOUNT_NOT_ACTIVE",
                    $"Không thể gán vai trò mới cho tài khoản đang ở trạng thái '{targetAccount.Status}'. Vui lòng mở khóa tài khoản trước.");
            }

            var role = await _roleRepository.GetByCodeAsync(roleCode, ct);
            if (role is null)
            {
                throw new NotFoundAppException("ROLE_NOT_FOUND", $"Không tìm thấy vai trò '{roleCode}' trong danh mục VAI_TRO.");
            }

            var existing = await _roleManagementRepository.GetAssignmentAsync(targetAccount.Id, role.Id, ct);
            if (existing is not null && existing.IsEffective(utcNow))
            {
                throw new ConflictAppException(
                    "ROLE_ALREADY_ASSIGNED",
                    $"Tài khoản '{targetAccount.Username}' hiện đã có vai trò '{role.Code}'.");
            }

            bool reactivated;
            string assignmentId;
            IReadOnlyDictionary<string, string?>? oldAuditData;

            if (existing is not null)
            {
                reactivated = true;
                assignmentId = existing.Id;
                oldAuditData = new Dictionary<string, string?>(StringComparer.Ordinal)
                {
                    ["vai_tro"] = role.Code,
                    ["ngay_gan_cu"] = existing.AssignedAtUtc.ToString("O"),
                    ["ngay_ket_thuc_cu"] = existing.EndedAtUtc?.ToString("O")
                };

                var reactivatedAssignment = new AccountRoleAssignment(
                    id: existing.Id,
                    accountId: targetAccount.Id,
                    roleId: role.Id,
                    assignedAtUtc: utcNow,
                    endedAtUtc: normalizedEndsAtUtc,
                    assignedByAccountId: actorAccountId,
                    reason: normalizedReason);

                await _roleManagementRepository.ReactivateAssignmentAsync(reactivatedAssignment, ct);
            }
            else
            {
                reactivated = false;
                assignmentId = _roleManagementRepository.GenerateAssignmentId();
                oldAuditData = null;

                var newAssignment = new AccountRoleAssignment(
                    id: assignmentId,
                    accountId: targetAccount.Id,
                    roleId: role.Id,
                    assignedAtUtc: utcNow,
                    endedAtUtc: normalizedEndsAtUtc,
                    assignedByAccountId: actorAccountId,
                    reason: normalizedReason);

                await _roleManagementRepository.CreateAssignmentAsync(newAssignment, ct);
            }

            var historyEntry = new RoleHistoryEntry(
                id: _roleManagementRepository.GenerateRoleHistoryId(),
                accountId: targetAccount.Id,
                roleId: role.Id,
                action: AdminAuditActions.AssignRole,
                startedAtUtc: utcNow,
                endedAtUtc: normalizedEndsAtUtc,
                performedByAccountId: actorAccountId,
                reason: normalizedReason,
                createdAtUtc: utcNow);

            await _roleManagementRepository.CreateRoleHistoryAsync(historyEntry, ct);

            var newAuditData = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["tai_khoan_id"] = targetAccount.Id,
                ["ten_dang_nhap"] = targetAccount.Username,
                ["vai_tro"] = role.Code,
                ["kich_hoat_lai"] = reactivated ? "true" : "false"
            };

            if (normalizedEndsAtUtc.HasValue)
            {
                newAuditData["ngay_ket_thuc"] = normalizedEndsAtUtc.Value.ToString("O");
            }

            if (!string.IsNullOrWhiteSpace(normalizedReason))
            {
                newAuditData["ly_do"] = normalizedReason;
            }

            var auditLog = new SystemAuditLog(
                id: _auditLogRepository.GenerateId(),
                actorAccountId: actorAccountId,
                action: AdminAuditActions.AssignRole,
                tableName: RoleAssignmentTableName,
                recordId: assignmentId,
                oldData: oldAuditData,
                newData: newAuditData,
                ipAddress: string.IsNullOrWhiteSpace(command.IpAddress) ? null : command.IpAddress.Trim(),
                createdAtUtc: utcNow,
                resourceType: AccountResourceType,
                resourceId: targetAccount.Id,
                result: SystemAuditLog.ResultSuccess,
                correlationId: string.IsNullOrWhiteSpace(command.CorrelationId) ? null : command.CorrelationId.Trim());

            await _auditLogRepository.CreateAsync(auditLog, ct);

            var activeRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(targetAccount.Id, utcNow, ct);
            var message = reactivated
                ? $"Đã kích hoạt lại vai trò '{role.Code}' cho tài khoản '{targetAccount.Username}'."
                : $"Đã gán vai trò '{role.Code}' cho tài khoản '{targetAccount.Username}'.";

            return new AssignAccountRoleResultDto(
                AssignmentId: assignmentId,
                AccountId: targetAccount.Id,
                Username: targetAccount.Username,
                RoleCode: role.Code,
                RoleName: role.Name,
                Reactivated: reactivated,
                AssignedAtUtc: utcNow,
                EndsAtUtc: normalizedEndsAtUtc,
                RoleHistoryId: historyEntry.Id,
                AuditLogId: auditLog.Id,
                ActiveRoles: activeRoles,
                Message: message);
        }, cancellationToken);
    }
}
