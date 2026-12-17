using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Validators;

namespace DPV.Application.Features.Reports.Queries;

public sealed record GetAdminDashboardQuery(int RecentAuditLimit = AdminCatalogValidators.DefaultRecentAuditLimit);

public sealed class GetAdminDashboardQueryHandler
{
    private readonly IAdminDashboardRepository _dashboardRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetAdminDashboardQueryHandler(
        IAdminDashboardRepository dashboardRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _dashboardRepository = dashboardRepository ?? throw new ArgumentNullException(nameof(dashboardRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public Task<AdminDashboardSummaryDto> HandleAsync(
        GetAdminDashboardQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var limit = Math.Clamp(query.RecentAuditLimit, 1, 20);
        return _dashboardRepository.GetDashboardSummaryAsync(_dateTimeProvider.UtcNow, limit, cancellationToken);
    }
}
