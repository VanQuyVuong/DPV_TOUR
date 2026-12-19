namespace DPV_BACKEND.Contracts.RolesAndPermissions.Requests;

public sealed record CreateAdminRoleRequest(
    string RoleCode,
    string RoleName,
    string? Description);

public sealed record UpdateAdminRoleRequest(
    string RoleName,
    string? Description);
