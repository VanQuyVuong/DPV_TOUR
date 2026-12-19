using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Users.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Admin;

public sealed class AdminTourDecisionCommandHandlerTests
{
    [Fact]
    public async Task AdminCanApprovePendingTour_AndDecisionIsAudited()
    {
        var now = DateTime.UtcNow;
        var tours = new FakeTours(Detail(TourReviewRules.TourPendingReviewStatus));
        var audit = new FakeAudit();
        var handler = new AdminTourDecisionCommandHandler(
            new FakeUser("admin-1"), tours, new FakeAccounts(), audit, new FakeUnitOfWork(), new FakeClock(now));

        var result = await handler.HandleAsync(new AdminTourDecisionCommand(
            "507f1f77bcf86cd799439011", TourReviewRules.TourApprovedStatus));

        Assert.Equal(TourReviewRules.TourApprovedStatus, result.Status);
        Assert.Equal(TourReviewRules.ActionApproveTour, Assert.Single(audit.Items).Action);
        Assert.Equal("admin-1", audit.Items[0].ActorAccountId);
        Assert.Equal(TourReviewRules.TourApprovedStatus, tours.CurrentStatus);
    }

    [Fact]
    public async Task AdminRejectRequiresReason()
    {
        var handler = new AdminTourDecisionCommandHandler(
            new FakeUser("admin-1"), new FakeTours(Detail(TourReviewRules.TourPendingReviewStatus)),
            new FakeAccounts(), new FakeAudit(), new FakeUnitOfWork(), new FakeClock(DateTime.UtcNow));

        await Assert.ThrowsAsync<DPV.Application.Common.Exceptions.ValidationAppException>(() =>
            handler.HandleAsync(new AdminTourDecisionCommand(
                "507f1f77bcf86cd799439011", TourReviewRules.TourRejectedStatus, "ngắn")));
    }

    [Fact]
    public async Task AdminCanPublishApprovedTour_AndDecisionIsAudited()
    {
        var now = DateTime.UtcNow;
        var tours = new FakeTours(Detail(TourReviewRules.TourApprovedStatus));
        var audit = new FakeAudit();
        var handler = new AdminTourDecisionCommandHandler(
            new FakeUser("admin-1"), tours, new FakeAccounts(), audit, new FakeUnitOfWork(), new FakeClock(now));

        var result = await handler.HandleAsync(new AdminTourDecisionCommand(
            "507f1f77bcf86cd799439011", TourReviewRules.TourPublishedStatus));

        Assert.Equal(TourReviewRules.TourPublishedStatus, result.Status);
        Assert.Equal(TourReviewRules.ActionPublishTour, Assert.Single(audit.Items).Action);
        Assert.Equal(TourReviewRules.TourPublishedStatus, tours.CurrentStatus);
    }

    [Fact]
    public async Task AdminCannotPublishPendingTour_ThrowsConflict()
    {
        var handler = new AdminTourDecisionCommandHandler(
            new FakeUser("admin-1"), new FakeTours(Detail(TourReviewRules.TourPendingReviewStatus)),
            new FakeAccounts(), new FakeAudit(), new FakeUnitOfWork(), new FakeClock(DateTime.UtcNow));

        await Assert.ThrowsAsync<DPV.Application.Common.Exceptions.ConflictAppException>(() =>
            handler.HandleAsync(new AdminTourDecisionCommand(
                "507f1f77bcf86cd799439011", TourReviewRules.TourPublishedStatus)));
    }

    [Fact]
    public async Task AdminCanDiscontinuePublishedTour_AndDecisionIsAudited()
    {
        var now = DateTime.UtcNow;
        var tours = new FakeTours(Detail(TourReviewRules.TourPublishedStatus));
        var audit = new FakeAudit();
        var handler = new AdminTourDecisionCommandHandler(
            new FakeUser("admin-1"), tours, new FakeAccounts(), audit, new FakeUnitOfWork(), new FakeClock(now));

        var result = await handler.HandleAsync(new AdminTourDecisionCommand(
            "507f1f77bcf86cd799439011", TourReviewRules.TourDiscontinuedStatus));

        Assert.Equal(TourReviewRules.TourDiscontinuedStatus, result.Status);
        Assert.Equal(TourReviewRules.ActionDiscontinueTour, Assert.Single(audit.Items).Action);
        Assert.Equal(TourReviewRules.TourDiscontinuedStatus, tours.CurrentStatus);
    }

    private static TourReviewDetailDto Detail(string status) => new(
        "507f1f77bcf86cd799439011", "TOUR-01", "Tour kiểm thử", null, null, 2, 1,
        1_000_000m, null, null, 1, 20, "507f1f77bcf86cd799439012", "Ban thử",
        "507f1f77bcf86cd799439013", "Tham quan", status, "507f1f77bcf86cd799439014",
        "Nhân sự tạo", DateTime.UtcNow, new TourLastReviewDto(null, null, null), [], [], [], []);

    private sealed class FakeUser(string accountId) : ICurrentUserService
    {
        public bool IsAuthenticated => true;
        public string? AccountId => accountId;
        public string? Email => null;
        public IReadOnlyList<string> Roles => [Role.AdminRoleCode];
    }

    private sealed class FakeClock(DateTime utcNow) : IDateTimeProvider { public DateTime UtcNow => utcNow; }
    private sealed class FakeUnitOfWork : ITransactionUnitOfWork
    {
        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, CancellationToken cancellationToken = default) => operation(cancellationToken);
    }
    private sealed class FakeAudit : ISystemAuditLogRepository
    {
        public List<SystemAuditLog> Items { get; } = [];
        public string GenerateId() => "audit-1";
        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken cancellationToken = default) { Items.Add(auditLog); return Task.CompletedTask; }
    }
    private sealed class FakeAccounts : IAdminAccountRepository
    {
        public Task<PagedResult<AdminAccountSummaryDto>> GetPagedAccountsAsync(AdminAccountQueryCriteria criteria, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<AdminAccountDetailDto?> GetAccountDetailByIdAsync(string accountId, DateTime utcNow, CancellationToken cancellationToken = default) => Task.FromResult<AdminAccountDetailDto?>(new(accountId, "admin", "admin@example.test", Account.ActiveStatus, true, null, 0, false, null, null, utcNow, utcNow, [], null, null));
        public Task<long> CountActiveAccountsWithRoleAsync(string roleCode, DateTime utcNow, CancellationToken cancellationToken = default) => Task.FromResult(0L);
        public Task UpdateAdministrativeStatusAsync(Account account, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
    private sealed class FakeTours(TourReviewDetailDto detail) : ITourReviewRepository
    {
        public string CurrentStatus { get; private set; } = detail.Status;
        public Task<DepartmentHeadDashboardDataDto> GetDashboardDataAsync(IReadOnlyList<string> departmentIds, DateTime utcNow, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<PagedResult<TourReviewSummaryDto>> GetPagedToursAsync(DepartmentTourQueryCriteria criteria, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<TourReviewDetailDto?> GetTourDetailInScopeAsync(string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default) => Task.FromResult<TourReviewDetailDto?>(detail);
        public Task<TourReviewDetailDto?> GetAdminTourDetailAsync(string tourId, CancellationToken cancellationToken = default) => Task.FromResult<TourReviewDetailDto?>(detail with { Status = CurrentStatus });
        public Task<bool> TryUpdateAdminTourReviewStatusAsync(string tourId, string expectedCurrentStatus, string targetStatus, string? reviewerStaffProfileId, DateTime reviewedAtUtc, string? rejectionReason, CancellationToken cancellationToken = default)
        {
            if (CurrentStatus != expectedCurrentStatus) return Task.FromResult(false);
            CurrentStatus = targetStatus;
            return Task.FromResult(true);
        }
        public Task<TourReviewActionTargetDto?> GetTourForReviewActionAsync(string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default) => throw new NotImplementedException();
        public Task<bool> TryUpdateTourReviewStatusAsync(string tourId, IReadOnlyList<string> departmentIds, string expectedCurrentStatus, string targetStatus, string reviewerStaffProfileId, DateTime reviewedAtUtc, string? rejectionReason, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    }
}
