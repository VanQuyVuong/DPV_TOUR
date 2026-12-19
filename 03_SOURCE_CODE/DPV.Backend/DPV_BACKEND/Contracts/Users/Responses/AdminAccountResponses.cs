namespace DPV_BACKEND.Contracts.Users.Responses;

public sealed record AdminAccountSummaryResponse(
    string AccountId,
    string Username,
    string Email,
    string Status,
    bool EmailVerified,
    string? PhoneNumber,
    IReadOnlyList<string> Roles,
    bool IsTemporarilyLocked,
    DateTime? LockedUntilUtc,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    string? StaffName = null,
    IReadOnlyList<AdminAccountDepartmentAssignmentResponse>? DepartmentAssignments = null);

public sealed record PagedAccountsResponse(
    IReadOnlyList<AdminAccountSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record AdminAccountRoleResponse(
    string RoleCode,
    string RoleName,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc);

public sealed record AdminAccountDepartmentAssignmentResponse(
    string DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    string DepartmentStatus,
    string Position,
    DateTime AssignedAtUtc);

public sealed record LinkedStaffProfileResponse(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string? PhoneNumber,
    string Status,
    DateTime? JoinedAtUtc,
    IReadOnlyList<AdminAccountDepartmentAssignmentResponse>? DepartmentAssignments = null);

public sealed record LinkedCustomerProfileResponse(
    string CustomerProfileId,
    string CustomerCode,
    string FullName,
    string? PhoneNumber,
    string? Nationality,
    DateTime CreatedAtUtc);

public sealed record AdminAccountDetailResponse(
    string AccountId,
    string Username,
    string Email,
    string Status,
    bool EmailVerified,
    string? PhoneNumber,
    int FailedLoginCount,
    bool IsTemporarilyLocked,
    DateTime? LockedUntilUtc,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    IReadOnlyList<AdminAccountRoleResponse> ActiveRoles,
    LinkedStaffProfileResponse? StaffProfile,
    LinkedCustomerProfileResponse? CustomerProfile);

public sealed record UpdateAccountStatusResponse(
    string AccountId,
    string Username,
    string PreviousStatus,
    string Status,
    int FailedLoginCount,
    DateTime? LockedUntilUtc,
    DateTime UpdatedAtUtc,
    string AuditLogId,
    string Message);
