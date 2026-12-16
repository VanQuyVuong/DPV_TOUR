namespace DPV_BACKEND.Contracts.Users.Responses;

public sealed record AdminSelfAccountResponse(
    string AccountId,
    string Username,
    string Email,
    string Status,
    bool EmailVerified,
    string? PhoneNumber,
    int FailedLoginCount,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record AdminStaffProfileDetailResponse(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    DateTime? BirthDateUtc,
    string? Gender,
    string? PhoneNumber,
    string? Address,
    DateTime? JoinedAtUtc,
    string Status,
    string? Note);

public sealed record InternalRoleCountResponse(
    string RoleCode,
    string RoleName,
    long ActiveAccountCount);

public sealed record PrivilegedProvisioningPolicyResponse(
    IReadOnlyList<string> PublicSignupAllowedRoles,
    string PrivilegedBootstrapMethod,
    bool WebPrivilegedCreationEnabled,
    string BootstrapCommandHint,
    long ActiveAdminCount,
    IReadOnlyList<InternalRoleCountResponse> InternalRoleCounts);

public sealed record AdminSelfProfileResponse(
    AdminSelfAccountResponse Account,
    IReadOnlyList<AdminAccountRoleResponse> ActiveRoles,
    AdminStaffProfileDetailResponse? StaffProfile,
    PrivilegedProvisioningPolicyResponse PrivilegedPolicy);

public sealed record UpdateAdminSelfProfileResponse(
    AdminSelfProfileResponse Profile,
    string AuditLogId,
    string Message);
