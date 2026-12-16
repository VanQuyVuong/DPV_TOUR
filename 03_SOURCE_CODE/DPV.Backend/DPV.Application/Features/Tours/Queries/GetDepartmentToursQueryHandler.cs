using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetDepartmentToursQuery(
    string? Status = null,
    string? Search = null,
    string? DepartmentId = null,
    int Page = TourReviewValidators.DefaultPage,
    int PageSize = TourReviewValidators.DefaultPageSize);

public sealed class GetDepartmentToursQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly ITourReviewRepository _tourReviewRepository;

    public GetDepartmentToursQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        ITourReviewRepository tourReviewRepository)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _tourReviewRepository = tourReviewRepository ?? throw new ArgumentNullException(nameof(tourReviewRepository));
    }

    public async Task<PagedResult<TourReviewSummaryDto>> HandleAsync(
        GetDepartmentToursQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (status, search, departmentId, page, pageSize) = TourReviewValidators.ValidateDepartmentToursQuery(
            query.Status,
            query.Search,
            query.DepartmentId,
            query.Page,
            query.PageSize);

        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);
        var targetDepartmentIds = ResolveDepartmentHeadScopeService.FilterDepartmentIds(scope, departmentId);

        IReadOnlyList<string> allowedStatuses = status is not null
            ? (string.Equals(status, TourReviewRules.TourDraftStatus, StringComparison.Ordinal)
                ? Array.Empty<string>()
                : [status])
            : TourReviewRules.DepartmentVisibleTourStatuses;

        var criteria = new DepartmentTourQueryCriteria(
            DepartmentIds: targetDepartmentIds,
            AllowedStatuses: allowedStatuses,
            Search: search,
            Page: page,
            PageSize: pageSize,
            SortOldestFirst: false);

        return await _tourReviewRepository.GetPagedToursAsync(criteria, cancellationToken);
    }
}
