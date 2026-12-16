namespace DPV_BACKEND.Contracts.RolesAndPermissions.Responses;

public sealed record AdminPermissionItemResponse(
    string PermissionId,
    string Code,
    string Name,
    string? Group,
    string? Description);

public sealed record AdminRoleCatalogItemResponse(
    string RoleId,
    string RoleCode,
    string RoleName,
    string? Description,
    long ActiveAccountCount,
    long TotalAssignedCount,
    IReadOnlyList<AdminPermissionItemResponse> Permissions);

public sealed record AdminRoleCatalogResponse(
    IReadOnlyList<AdminRoleCatalogItemResponse> Items);

public sealed record AccountActiveRoleItemResponse(
    string AssignmentId,
    string RoleId,
    string RoleCode,
    string RoleName,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc,
    string? AssignedByAccountId,
    string? AssignedByUsername,
    string? Reason);

public sealed record AccountRoleHistoryItemResponse(
    string HistoryId,
    string RoleId,
    string RoleCode,
    string RoleName,
    string Action,
    DateTime? StartedAtUtc,
    DateTime? EndedAtUtc,
    string? PerformedByAccountId,
    string? PerformedByUsername,
    string? Reason,
    DateTime CreatedAtUtc);

public sealed record AccountRoleAssignmentsResponse(
    string AccountId,
    string Username,
    string Email,
    string Status,
    IReadOnlyList<AccountActiveRoleItemResponse> ActiveRoles,
    IReadOnlyList<AccountRoleHistoryItemResponse> RoleHistory);

public sealed record AssignAccountRoleResponse(
    string AssignmentId,
    string AccountId,
    string Username,
    string RoleCode,
    string RoleName,
    bool Reactivated,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc,
    string RoleHistoryId,
    string AuditLogId,
    IReadOnlyList<string> ActiveRoles,
    string Message);

public sealed record RevokeAccountRoleResponse(
    string AccountId,
    string Username,
    string RevokedRoleCode,
    string RevokedRoleName,
    DateTime RevokedAtUtc,
    string RoleHistoryId,
    string AuditLogId,
    IReadOnlyList<string> RemainingActiveRoles,
    string Message);
