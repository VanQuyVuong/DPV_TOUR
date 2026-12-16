using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Validators;

namespace DPV.Application.Features.Departures.Queries;

public sealed record GetDepartmentDeparturesQuery(
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    string? Status = null,
    string? TourId = null,
    int Page = TourReviewValidators.DefaultPage,
    int PageSize = TourReviewValidators.DefaultPageSize);

public sealed class GetDepartmentDeparturesQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly IDepartmentDepartureReadRepository _departureRepository;

    public GetDepartmentDeparturesQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        IDepartmentDepartureReadRepository departureRepository)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
    }

    public async Task<PagedResult<DepartmentDepartureSummaryDto>> HandleAsync(
        GetDepartmentDeparturesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (fromUtc, toUtc, status, tourId, page, pageSize) = TourReviewValidators.ValidateDeparturesQuery(
            query.FromDate,
            query.ToDate,
            query.Status,
            query.TourId,
            query.Page,
            query.PageSize);

        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);

        if (tourId is not null)
        {
            var inScope = await _departureRepository.IsTourInScopeAsync(
                tourId,
                scope.DepartmentIds,
                cancellationToken);

            if (!inScope)
            {
                throw new NotFoundAppException(
                    "TOUR_NOT_FOUND",
                    "Không tìm thấy tour trong phạm vi phòng ban được phân công.");
            }
        }

        var criteria = new DepartmentDepartureQueryCriteria(
            DepartmentIds: scope.DepartmentIds,
            FromDateUtc: fromUtc,
            ToDateUtc: toUtc,
            Status: status,
            TourId: tourId,
            Page: page,
            PageSize: pageSize);

        return await _departureRepository.GetPagedDeparturesAsync(criteria, cancellationToken);
    }
}
