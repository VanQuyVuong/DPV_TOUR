namespace DPV_BACKEND.Contracts.Departments.Requests;

public sealed record CreateManagerDepartmentRequest(
    string Code,
    string Name,
    string? Description,
    string? DomainArea);

public sealed record UpdateManagerDepartmentRequest(
    string Name,
    string? Description,
    string? DomainArea);

public sealed record UpdateManagerDepartmentStatusRequest(
    string Status);

public sealed record AssignDepartmentStaffRequest(
    string StaffProfileId,
    string Position,
    string? Note);
