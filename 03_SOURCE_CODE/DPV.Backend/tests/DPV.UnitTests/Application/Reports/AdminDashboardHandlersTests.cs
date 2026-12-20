using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Reports.DTOs;
using DPV.Application.Features.Reports.Queries;
using DPV.Application.Features.Reports.Validators;

namespace DPV.UnitTests.Application.Reports;

public sealed class AdminDashboardHandlersTests
{
    [Fact]
    public async Task GetAdminDashboard_ClampsAuditLimitAndReturnsRealAggregates()
    {
        var clock = new FakeClock(new DateTime(2026, 12, 17, 10, 0, 0, DateTimeKind.Utc));
        var repo = new FakeAdminDashboardRepository();
        var handler = new GetAdminDashboardQueryHandler(repo, clock);

        var summary = await handler.HandleAsync(new GetAdminDashboardQuery(RecentAuditLimit: 99));

        Assert.Equal(20, repo.LastAuditLimit);
        Assert.Equal(clock.UtcNow, summary.GeneratedAtUtc);
        Assert.Equal(5, summary.Accounts.Total);
        Assert.Equal(6, summary.OrganizationAndCatalogs.TourTypesTotal);
        Assert.Equal(3, summary.Operations.ToursTotal);
    }

    [Theory]
    [InlineData("tour-types", "LOAI_TOUR")]
    [InlineData("departments", "BAN")]
    [InlineData("countries", "QUOC_GIA")]
    [InlineData("provinces", "TINH_THANH")]
    [InlineData("places", "DIA_DIEM")]
    [InlineData("languages", "NGON_NGU")]
    public async Task GetAdminCatalog_AllSixOfficialTypes_MapToSchemaV2Collections(string catalogType, string expectedCollection)
    {
        var repo = new FakeAdminDashboardRepository();
        var handler = new GetAdminCatalogQueryHandler(repo);

        var page = await handler.HandleAsync(new GetAdminCatalogQuery(
            CatalogType: $" {catalogType.ToUpperInvariant()} ",
            Search: "  vn ",
            Status: " hoat_dong ",
            Page: 1,
            PageSize: 10));

        Assert.Equal(catalogType, page.CatalogType);
        Assert.Equal(expectedCollection, page.CollectionName);
        Assert.Equal(1, page.TotalCount);
        Assert.Single(page.Items);
    }

    [Theory]
    [InlineData("payments", 1, 20)]
    [InlineData("unknown", 1, 20)]
    [InlineData("tour-types", 0, 20)]
    [InlineData("tour-types", 1, 0)]
    [InlineData("tour-types", 1, 101)]
    public async Task GetAdminCatalog_InvalidCatalogOrPaging_Throws400ValidationError(
        string catalogType,
        int page,
        int pageSize)
    {
        var handler = new GetAdminCatalogQueryHandler(new FakeAdminDashboardRepository());

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new GetAdminCatalogQuery(catalogType, Page: page, PageSize: pageSize)));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    private sealed class FakeClock(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    private sealed class FakeAdminDashboardRepository : IAdminDashboardRepository
    {
        public int LastAuditLimit { get; private set; }

        public Task<AdminDashboardSummaryDto> GetDashboardSummaryAsync(
            DateTime utcNow,
            int recentAuditLimit,
            CancellationToken cancellationToken = default)
        {
            LastAuditLimit = recentAuditLimit;
            return Task.FromResult(new AdminDashboardSummaryDto(
                GeneratedAtUtc: utcNow,
                Accounts: new AdminDashboardAccountMetricsDto(
                    Total: 5,
                    Active: 4,
                    Locked: 1,
                    TemporarilyLocked: 0,
                    ByRole: [new AdminDashboardRoleBreakdownDto("ADMIN", "Quản trị viên", 1, 1)]),
                OrganizationAndCatalogs: new AdminDashboardCatalogMetricsDto(
                    DepartmentsTotal: 3,
                    DepartmentsActive: 3,
                    TourTypesTotal: 6,
                    TourTypesActive: 6,
                    CountriesTotal: 1,
                    ProvincesTotal: 5,
                    PlacesTotal: 5,
                    LanguagesTotal: 5),
                Operations: new AdminDashboardOperationMetricsDto(
                    ToursTotal: 3,
                    ToursByStatus: new Dictionary<string, long> { ["CONG_KHAI"] = 2, ["NHAP"] = 1 },
                    DeparturesTotal: 4,
                    DeparturesByStatus: new Dictionary<string, long> { ["MO_DANG_KY"] = 4 },
                    BookingsTotal: 2,
                    BookingsByStatus: new Dictionary<string, long> { ["DA_XAC_NHAN"] = 2 }),
                TotalAuditLogs: 12,
                RecentAuditLogs: Array.Empty<AdminAuditLogSummaryDto>()));
        }

        public Task<PagedResult<AdminCatalogItemDto>> GetCatalogAsync(
            AdminCatalogQueryCriteria criteria,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<AdminCatalogItemDto> items =
            [
                new AdminCatalogItemDto(
                    Id: "507f1f77bcf86cd799439011",
                    Code: "SAMPLE",
                    Name: $"Item for {criteria.CollectionName}",
                    Status: "HOAT_DONG",
                    Description: null,
                    Category: null,
                    ParentId: null,
                    ParentName: null,
                    Address: null,
                    CreatedAtUtc: null,
                    UpdatedAtUtc: null)
            ];

            return Task.FromResult(new PagedResult<AdminCatalogItemDto>(items, 1, criteria.Page, criteria.PageSize));
        }
    }
}
