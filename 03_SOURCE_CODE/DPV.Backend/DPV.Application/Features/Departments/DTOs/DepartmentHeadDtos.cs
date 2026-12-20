using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Features.Departments.DTOs;

public sealed record AssignedDepartmentDto(
    string DepartmentId,
    string Code,
    string Name);

public sealed record DepartmentHeadScopeDto(
    string AccountId,
    string StaffProfileId,
    string StaffFullName,
    IReadOnlyList<AssignedDepartmentDto> Departments)
{
    public IReadOnlyList<string> DepartmentIds =>
        Departments.Select(d => d.DepartmentId).ToList();

    public bool ContainsDepartment(string departmentId) =>
        Departments.Any(d => string.Equals(d.DepartmentId, departmentId, StringComparison.Ordinal));
}

public sealed record DepartmentHeadDashboardDataDto(
    IReadOnlyDictionary<string, long> TourCountsByStatus,
    long PendingReviewCount,
    IReadOnlyList<TourReviewSummaryDto> PendingReviews,
    IReadOnlyList<DepartmentDepartureSummaryDto> UpcomingDepartures,
    long SeatsBooked,
    long SeatsCapacity);

public sealed record DepartmentHeadDashboardDto(
    IReadOnlyList<AssignedDepartmentDto> Departments,
    IReadOnlyDictionary<string, long> TourCountsByStatus,
    long PendingReviewCount,
    IReadOnlyList<TourReviewSummaryDto> PendingReviews,
    IReadOnlyList<DepartmentDepartureSummaryDto> UpcomingDepartures,
    long SeatsBooked,
    long SeatsCapacity);
