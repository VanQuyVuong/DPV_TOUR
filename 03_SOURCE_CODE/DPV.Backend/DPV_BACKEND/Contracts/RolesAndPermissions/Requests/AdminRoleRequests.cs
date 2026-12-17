namespace DPV_BACKEND.Contracts.RolesAndPermissions.Requests;

public sealed record AssignAccountRoleRequest(
    string RoleCode,
    string? Reason = null,
    DateTime? EndsAtUtc = null);

public sealed record RevokeAccountRoleRequest(
    string? Reason = null);
