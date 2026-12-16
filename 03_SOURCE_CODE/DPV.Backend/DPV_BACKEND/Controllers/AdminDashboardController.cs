using DPV.Application.Features.Reports.Queries;
using DPV.Application.Features.Reports.Validators;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Reports.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// ADM-05 Real-data Admin Dashboard and Read-only Reference Catalog endpoints.
/// Strictly excludes financial/revenue/payment data (out of Mini Web scope).
/// </summary>
[ApiController]
[Route("api/v1/admin")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminDashboardController : ControllerBase
{
    private readonly GetAdminDashboardQueryHandler _getDashboardHandler;
    private readonly GetAdminCatalogQueryHandler _getCatalogHandler;

    public AdminDashboardController(
        GetAdminDashboardQueryHandler getDashboardHandler,
        GetAdminCatalogQueryHandler getCatalogHandler)
    {
        _getDashboardHandler = getDashboardHandler;
        _getCatalogHandler = getCatalogHandler;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(AdminDashboardSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AdminDashboardSummaryResponse>> GetDashboard(
        [FromQuery] int recentAuditLimit = AdminCatalogValidators.DefaultRecentAuditLimit,
        CancellationToken cancellationToken = default)
    {
        var summary = await _getDashboardHandler.HandleAsync(
            new GetAdminDashboardQuery(recentAuditLimit),
            cancellationToken);

        return Ok(new AdminDashboardSummaryResponse(
            GeneratedAtUtc: summary.GeneratedAtUtc,
            Accounts: new AdminDashboardAccountMetricsResponse(
                Total: summary.Accounts.Total,
                Active: summary.Accounts.Active,
                Locked: summary.Accounts.Locked,
                TemporarilyLocked: summary.Accounts.TemporarilyLocked,
                ByRole: summary.Accounts.ByRole
                    .Select(r => new AdminDashboardRoleBreakdownResponse(
                        RoleCode: r.RoleCode,
                        RoleName: r.RoleName,
                        ActiveAccountCount: r.ActiveAccountCount,
                        TotalAssignedCount: r.TotalAssignedCount))
                    .ToList()),
            OrganizationAndCatalogs: new AdminDashboardCatalogMetricsResponse(
                DepartmentsTotal: summary.OrganizationAndCatalogs.DepartmentsTotal,
                DepartmentsActive: summary.OrganizationAndCatalogs.DepartmentsActive,
                TourTypesTotal: summary.OrganizationAndCatalogs.TourTypesTotal,
                TourTypesActive: summary.OrganizationAndCatalogs.TourTypesActive,
                CountriesTotal: summary.OrganizationAndCatalogs.CountriesTotal,
                ProvincesTotal: summary.OrganizationAndCatalogs.ProvincesTotal,
                PlacesTotal: summary.OrganizationAndCatalogs.PlacesTotal,
                LanguagesTotal: summary.OrganizationAndCatalogs.LanguagesTotal),
            Operations: new AdminDashboardOperationMetricsResponse(
                ToursTotal: summary.Operations.ToursTotal,
                ToursByStatus: summary.Operations.ToursByStatus,
                DeparturesTotal: summary.Operations.DeparturesTotal,
                DeparturesByStatus: summary.Operations.DeparturesByStatus,
                BookingsTotal: summary.Operations.BookingsTotal,
                BookingsByStatus: summary.Operations.BookingsByStatus),
            TotalAuditLogs: summary.TotalAuditLogs,
            RecentAuditLogs: summary.RecentAuditLogs
                .Select(i => new AdminAuditLogSummaryResponse(
                    AuditLogId: i.AuditLogId,
                    ActorAccountId: i.ActorAccountId,
                    ActorUsername: i.ActorUsername,
                    ActorEmail: i.ActorEmail,
                    Action: i.Action,
                    TableName: i.TableName,
                    RecordId: i.RecordId,
                    ResourceType: i.ResourceType,
                    ResourceId: i.ResourceId,
                    Result: i.Result,
                    IpAddress: i.IpAddress,
                    CorrelationId: i.CorrelationId,
                    CreatedAtUtc: i.CreatedAtUtc,
                    HasChanges: i.HasChanges))
                .ToList()));
    }

    [HttpGet("catalogs/{catalogType}")]
    [ProducesResponseType(typeof(PagedAdminCatalogResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedAdminCatalogResponse>> GetCatalog(
        [FromRoute] string catalogType,
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int page = AdminCatalogValidators.DefaultPage,
        [FromQuery] int pageSize = AdminCatalogValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _getCatalogHandler.HandleAsync(
            new GetAdminCatalogQuery(
                CatalogType: catalogType,
                Search: search,
                Status: status,
                Page: page,
                PageSize: pageSize),
            cancellationToken);

        return Ok(new PagedAdminCatalogResponse(
            CatalogType: result.CatalogType,
            CollectionName: result.CollectionName,
            Items: result.Items
                .Select(i => new AdminCatalogItemResponse(
                    Id: i.Id,
                    Code: i.Code,
                    Name: i.Name,
                    Status: i.Status,
                    Description: i.Description,
                    Category: i.Category,
                    ParentId: i.ParentId,
                    ParentName: i.ParentName,
                    Address: i.Address,
                    CreatedAtUtc: i.CreatedAtUtc,
                    UpdatedAtUtc: i.UpdatedAtUtc))
                .ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }
}
