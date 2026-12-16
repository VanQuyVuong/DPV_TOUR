using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Validators;

namespace DPV.Application.Features.Reports.Queries;

public sealed record GetAdminCatalogQuery(
    string CatalogType,
    string? Search = null,
    string? Status = null,
    int Page = AdminCatalogValidators.DefaultPage,
    int PageSize = AdminCatalogValidators.DefaultPageSize);

public sealed class GetAdminCatalogQueryHandler
{
    private readonly IAdminDashboardRepository _dashboardRepository;

    public GetAdminCatalogQueryHandler(IAdminDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository ?? throw new ArgumentNullException(nameof(dashboardRepository));
    }

    public async Task<AdminCatalogPageDto> HandleAsync(
        GetAdminCatalogQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var criteria = AdminCatalogValidators.ValidateCatalogQuery(
            catalogType: query.CatalogType,
            search: query.Search,
            status: query.Status,
            page: query.Page,
            pageSize: query.PageSize);

        var paged = await _dashboardRepository.GetCatalogAsync(criteria, cancellationToken);

        return new AdminCatalogPageDto(
            CatalogType: criteria.CatalogType,
            CollectionName: criteria.CollectionName,
            Items: paged.Items,
            TotalCount: paged.TotalCount,
            Page: paged.Page,
            PageSize: paged.PageSize,
            TotalPages: paged.TotalPages);
    }
}
