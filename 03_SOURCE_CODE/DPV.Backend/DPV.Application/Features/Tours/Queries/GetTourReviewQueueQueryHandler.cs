using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetTourReviewQueueQuery(
    string? Search = null,
    string? DepartmentId = null,
    int Page = TourReviewValidators.DefaultPage,
    int PageSize = TourReviewValidators.DefaultPageSize);

public sealed class GetTourReviewQueueQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly ITourReviewRepository _tourReviewRepository;

    public GetTourReviewQueueQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        ITourReviewRepository tourReviewRepository)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _tourReviewRepository = tourReviewRepository ?? throw new ArgumentNullException(nameof(tourReviewRepository));
    }

    public async Task<PagedResult<TourReviewSummaryDto>> HandleAsync(
        GetTourReviewQueueQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (search, departmentId, page, pageSize) = TourReviewValidators.ValidateReviewQueueQuery(
            query.Search,
            query.DepartmentId,
            query.Page,
            query.PageSize);

        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        var targetDepartmentIds = ResolveDepartmentHeadScopeService.FilterDepartmentIds(scope, departmentId);

        var criteria = new DepartmentTourQueryCriteria(
            DepartmentIds: targetDepartmentIds,
            AllowedStatuses: [TourReviewRules.TourPendingReviewStatus],
            Search: search,
            Page: page,
            PageSize: pageSize,
            SortOldestFirst: true);

        return await _tourReviewRepository.GetPagedToursAsync(criteria, cancellationToken);
    }
}
