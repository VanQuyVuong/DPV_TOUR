using DPV_BACKEND.Contracts.Departures.Responses;
using DPV_BACKEND.Contracts.Tours.Responses;

namespace DPV_BACKEND.Contracts.Departments.Responses;

public sealed record AssignedDepartmentResponse(
    string DepartmentId,
    string Code,
    string Name);

public sealed record DepartmentHeadDashboardResponse(
    IReadOnlyList<AssignedDepartmentResponse> Departments,
    IReadOnlyDictionary<string, long> TourCountsByStatus,
    long PendingReviewCount,
    IReadOnlyList<TourReviewSummaryResponse> PendingReviews,
    IReadOnlyList<DepartmentDepartureSummaryResponse> UpcomingDepartures,
    long SeatsBooked,
    long SeatsCapacity);
