namespace DPV.Application.Features.Users.DTOs;

public sealed record AdminSelfAccountDto(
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

public sealed record AdminStaffProfileDetailDto(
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

public sealed record InternalRoleCountDto(
    string RoleCode,
    string RoleName,
    long ActiveAccountCount);

public sealed record PrivilegedProvisioningPolicyDto(
    IReadOnlyList<string> PublicSignupAllowedRoles,
    string PrivilegedBootstrapMethod,
    bool WebPrivilegedCreationEnabled,
    string BootstrapCommandHint,
    long ActiveAdminCount,
    IReadOnlyList<InternalRoleCountDto> InternalRoleCounts);

public sealed record AdminSelfProfileDto(
    AdminSelfAccountDto Account,
    IReadOnlyList<AdminAccountRoleDto> ActiveRoles,
    AdminStaffProfileDetailDto? StaffProfile,
    PrivilegedProvisioningPolicyDto PrivilegedPolicy);

public sealed record UpdateAdminSelfProfileResultDto(
    AdminSelfProfileDto Profile,
    string AuditLogId,
    string Message);
