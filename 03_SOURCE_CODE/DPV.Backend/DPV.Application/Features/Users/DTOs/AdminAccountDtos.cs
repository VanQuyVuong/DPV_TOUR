namespace DPV.Application.Features.Users.DTOs;

public sealed record AdminAccountQueryCriteria(
    string? Search,
    string? RoleCode,
    string? Status,
    int Page,
    int PageSize,
    DateTime UtcNow);

public sealed record AdminAccountRoleDto(
    string RoleCode,
    string RoleName,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc);

public sealed record AdminAccountDepartmentAssignmentDto(
    string DepartmentId,
    string DepartmentCode,
    string DepartmentName,
    string DepartmentStatus,
    string Position,
    DateTime AssignedAtUtc);

public sealed record AdminAccountSummaryDto(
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
    IReadOnlyList<AdminAccountDepartmentAssignmentDto>? DepartmentAssignments = null);

public sealed record LinkedStaffProfileSummaryDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string? PhoneNumber,
    string Status,
    DateTime? JoinedAtUtc,
    IReadOnlyList<AdminAccountDepartmentAssignmentDto>? DepartmentAssignments = null);

public sealed record LinkedCustomerProfileSummaryDto(
    string CustomerProfileId,
    string CustomerCode,
    string FullName,
    string? PhoneNumber,
    string? Nationality,
    DateTime CreatedAtUtc);

public sealed record AdminAccountDetailDto(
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
    IReadOnlyList<AdminAccountRoleDto> ActiveRoles,
    LinkedStaffProfileSummaryDto? StaffProfile,
    LinkedCustomerProfileSummaryDto? CustomerProfile);

public sealed record UpdateAccountStatusResultDto(
    string AccountId,
    string Username,
    string PreviousStatus,
    string Status,
    int FailedLoginCount,
    DateTime? LockedUntilUtc,
    DateTime UpdatedAtUtc,
    string AuditLogId,
    string Message);
