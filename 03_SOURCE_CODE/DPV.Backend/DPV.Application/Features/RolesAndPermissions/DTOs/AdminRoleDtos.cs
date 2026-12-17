namespace DPV.Application.Features.RolesAndPermissions.DTOs;

public sealed record AdminPermissionItemDto(
    string PermissionId,
    string Code,
    string Name,
    string? Group,
    string? Description);

public sealed record AdminRoleCatalogItemDto(
    string RoleId,
    string RoleCode,
    string RoleName,
    string? Description,
    long ActiveAccountCount,
    long TotalAssignedCount,
    IReadOnlyList<AdminPermissionItemDto> Permissions);

public sealed record AccountActiveRoleItemDto(
    string AssignmentId,
    string RoleId,
    string RoleCode,
    string RoleName,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc,
    string? AssignedByAccountId,
    string? AssignedByUsername,
    string? Reason);

public sealed record AccountRoleHistoryItemDto(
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

public sealed record AccountRoleAssignmentsDto(
    string AccountId,
    string Username,
    string Email,
    string Status,
    IReadOnlyList<AccountActiveRoleItemDto> ActiveRoles,
    IReadOnlyList<AccountRoleHistoryItemDto> RoleHistory);

public sealed record AssignAccountRoleResultDto(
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

public sealed record RevokeAccountRoleResultDto(
    string AccountId,
    string Username,
    string RevokedRoleCode,
    string RevokedRoleName,
    DateTime RevokedAtUtc,
    string RoleHistoryId,
    string AuditLogId,
    IReadOnlyList<string> RemainingActiveRoles,
    string Message);
