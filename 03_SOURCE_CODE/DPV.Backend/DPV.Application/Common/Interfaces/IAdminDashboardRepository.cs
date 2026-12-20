using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;

namespace DPV.Application.Common.Interfaces;

/// <summary>
/// Read-only persistence abstraction for ADM-05 real-data dashboard metrics
/// and 6 Schema V2 reference catalogs (never exposes revenue/payment data).
/// </summary>
public interface IAdminDashboardRepository
{
    Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync(
        DateTime utcNow,
        int recentAuditLimit,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AdminCatalogItemDto>> GetCatalogAsync(
        AdminCatalogQueryCriteria criteria,
        CancellationToken cancellationToken = default);
}
