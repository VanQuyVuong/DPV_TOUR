using DPV_BACKEND.Contracts.Departures.Responses;
using DPV_BACKEND.Contracts.Tours.Responses;

namespace DPV_BACKEND.Contracts.Departments.Responses;

public sealed record ManagerDepartmentSummaryResponse(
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

public sealed record PagedManagerDepartmentsResponse(
    IReadOnlyList<ManagerDepartmentSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record ManagerDepartmentAssignmentResponse(
    string AssignmentId,
    string StaffProfileId,
    string StaffCode,
    string StaffName,
    string Position,
    DateTime StartDateUtc,
    DateTime? EndDateUtc,
    string Status,
    string? Note);

public sealed record ManagerDepartmentDetailResponse(
    string DepartmentId,
    string Code,
    string Name,
    string? Description,
    string? DomainArea,
    string Status,
    DateTime CreatedAtUtc,
    long TourCount,
    IReadOnlyList<ManagerDepartmentAssignmentResponse> Assignments);

public sealed record ManagerLookupOptionResponse(
    string Id,
    string Code,
    string Name,
    string? Extra);

public sealed record ManagerStaffLookupResponse(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    IReadOnlyList<string> Roles);

public sealed record ManagerPlaceLookupResponse(
    string PlaceId,
    string PlaceName,
    string? ProvinceName);

public sealed record ManagerLookupsResponse(
    IReadOnlyList<ManagerLookupOptionResponse> Departments,
    IReadOnlyList<ManagerLookupOptionResponse> TourTypes,
    IReadOnlyList<ManagerPlaceLookupResponse> Places,
    IReadOnlyList<ManagerStaffLookupResponse> DepartmentHeadCandidates,
    IReadOnlyList<ManagerStaffLookupResponse> GuideCandidates);

public sealed record ManagerDashboardResponse(
    long TotalDepartments,
    long ActiveDepartments,
    IReadOnlyDictionary<string, long> TourCountsByStatus,
    long TotalTours,
    long UpcomingDepartureCount,
    long SeatsBooked,
    long SeatsCapacity,
    IReadOnlyList<ManagerTourSummaryResponse> RecentTours,
    IReadOnlyList<ManagerDepartureSummaryResponse> UpcomingDepartures,
    string? StaffFullName,
    bool HasStaffProfile);
