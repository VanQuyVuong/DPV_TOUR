using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Features.Departments.DTOs;

public sealed record ManagerStaffContextDto(
    string AccountId,
    string StaffProfileId,
    string FullName,
    string StaffCode);

public sealed record ManagerDepartmentSummaryDto(
    string DepartmentId,
    string Code,
    string Name,
    string? Description,
    string? DomainArea,
    string Status,
    DateTime CreatedAtUtc,
    long TourCount,
    long ActiveStaffCount,
    string? LeaderName);

public sealed record ManagerDepartmentAssignmentDto(
    string AssignmentId,
    string StaffProfileId,
    string StaffCode,
    string StaffName,
    string Position,
    DateTime StartDateUtc,
    DateTime? EndDateUtc,
    string Status,
    string? Note);

public sealed record ManagerDepartmentDetailDto(
    string DepartmentId,
    string Code,
    string Name,
    string? Description,
    string? DomainArea,
    string Status,
    DateTime CreatedAtUtc,
    long TourCount,
    IReadOnlyList<ManagerDepartmentAssignmentDto> Assignments);

public sealed record ManagerDepartmentQueryCriteria(
    string? Search,
    string? Status,
    int Page,
    int PageSize);

public sealed record CreateManagerDepartmentRecord(
    string Code,
    string Name,
    string? Description,
    string? DomainArea,
    DateTime CreatedAtUtc);

public sealed record UpdateManagerDepartmentRecord(
    string Name,
    string? Description,
    string? DomainArea);

public sealed record AssignDepartmentStaffRecord(
    string DepartmentId,
    string StaffProfileId,
    string Position,
    DateTime StartDateUtc,
    string? AssignedByStaffProfileId,
    string? Note);

public enum ManagerAssignmentOutcome
{
    Success,
    DepartmentNotFound,
    StaffNotFound,
    LeaderAlreadyAssigned,
    StaffAlreadyAssigned,
    DuplicateConflict
}

public sealed record ManagerDepartmentAssignmentResult(
    ManagerAssignmentOutcome Outcome,
    ManagerDepartmentAssignmentDto? Assignment = null);

public sealed record ManagerLookupOptionDto(
    string Id,
    string Code,
    string Name,
    string? Extra = null);

public sealed record ManagerStaffLookupDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    IReadOnlyList<string> Roles);

public sealed record ManagerPlaceLookupDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName);

public sealed record ManagerLookupsDto(
    IReadOnlyList<ManagerLookupOptionDto> Departments,
    IReadOnlyList<ManagerLookupOptionDto> TourTypes,
    IReadOnlyList<ManagerPlaceLookupDto> Places,
    IReadOnlyList<ManagerStaffLookupDto> DepartmentHeadCandidates,
    IReadOnlyList<ManagerStaffLookupDto> GuideCandidates);

public sealed record ManagerDashboardDto(
    long TotalDepartments,
    long ActiveDepartments,
    IReadOnlyDictionary<string, long> TourCountsByStatus,
    long TotalTours,
    long UpcomingDepartureCount,
    long SeatsBooked,
    long SeatsCapacity,
    IReadOnlyList<ManagerTourSummaryDto> RecentTours,
    IReadOnlyList<ManagerDepartureSummaryDto> UpcomingDepartures,
    string? StaffFullName,
    bool HasStaffProfile);
