using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.DTOs;

namespace DPV.Application.Features.Departments.Queries;

public sealed record GetDepartmentHeadDashboardQuery;

public sealed class GetDepartmentHeadDashboardQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly ITourReviewRepository _tourReviewRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetDepartmentHeadDashboardQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        ITourReviewRepository tourReviewRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _tourReviewRepository = tourReviewRepository ?? throw new ArgumentNullException(nameof(tourReviewRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<DepartmentHeadDashboardDto> HandleAsync(
        GetDepartmentHeadDashboardQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        var data = await _tourReviewRepository.GetDashboardDataAsync(
            scope.DepartmentIds,
            _dateTimeProvider.UtcNow,
            cancellationToken);

        return new DepartmentHeadDashboardDto(
            Departments: scope.Departments,
            TourCountsByStatus: data.TourCountsByStatus,
            PendingReviewCount: data.PendingReviewCount,
            PendingReviews: data.PendingReviews,
            UpcomingDepartures: data.UpcomingDepartures,
            SeatsBooked: data.SeatsBooked,
            SeatsCapacity: data.SeatsCapacity);
    }
}
