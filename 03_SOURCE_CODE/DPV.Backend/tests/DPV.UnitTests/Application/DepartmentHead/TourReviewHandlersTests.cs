using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.DepartmentHead;

public sealed class TourReviewHandlersTests
{
    private const string DeptAId = "507f1f77bcf86cd799439011";
    private const string DeptBId = "507f1f77bcf86cd799439012";
    private const string StaffTbId = "507f1f77bcf86cd799439021";
    private const string StaffCreatorId = "507f1f77bcf86cd799439022";
    private const string AccountTbId = "507f1f77bcf86cd799439031";
    private const string TourAId = "507f1f77bcf86cd799439041";
    private const string TourBId = "507f1f77bcf86cd799439042";

    [Fact]
    public async Task ApproveTour_PendingReviewInScope_ApprovesAndWritesAuditLog()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Nguyen Van Truong Ban", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Da Nang", DeptAId, TourReviewRules.TourPendingReviewStatus, StaffCreatorId);

        var handler = CreateApproveHandler(store, AccountTbId, clock);
        var result = await handler.HandleAsync(new ApproveTourCommand(TourAId, "127.0.0.1", "corr-1"));

        Assert.Equal(TourAId, result.TourId);
        Assert.Equal(TourReviewRules.TourPendingReviewStatus, result.PreviousStatus);
        Assert.Equal(TourReviewRules.TourApprovedStatus, result.Status);
        Assert.Equal("Nguyen Van Truong Ban", result.ReviewerName);
        Assert.Null(result.Reason);

        var updatedTour = store.GetTour(TourAId)!;
        Assert.Equal(TourReviewRules.TourApprovedStatus, updatedTour.Status);
        Assert.Equal(StaffTbId, updatedTour.ReviewerStaffId);
        Assert.Null(updatedTour.RejectionReason);

        var audit = Assert.Single(store.AuditLogs);
        Assert.Equal(TourReviewRules.ActionApproveTour, audit.Action);
        Assert.Equal(TourReviewRules.TourTableName, audit.TableName);
        Assert.Equal(TourAId, audit.ResourceId);
        Assert.Equal(AccountTbId, audit.ActorAccountId);
    }

    [Fact]
    public async Task RequestChanges_ValidReason_RejectsWithTrimmedReasonAndWritesAuditLog()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Da Nang", DeptAId, TourReviewRules.TourPendingReviewStatus, StaffCreatorId);

        var handler = CreateRequestChangesHandler(store, AccountTbId, clock);
        var result = await handler.HandleAsync(new RequestTourChangesCommand(
            TourAId,
            "   Can bo sung lich trinh ngay 2 va gia tre em   ",
            "127.0.0.1",
            "corr-2"));

        Assert.Equal(TourReviewRules.TourRejectedStatus, result.Status);
        Assert.Equal("Can bo sung lich trinh ngay 2 va gia tre em", result.Reason);

        var updatedTour = store.GetTour(TourAId)!;
        Assert.Equal(TourReviewRules.TourRejectedStatus, updatedTour.Status);
        Assert.Equal("Can bo sung lich trinh ngay 2 va gia tre em", updatedTour.RejectionReason);

        var audit = Assert.Single(store.AuditLogs);
        Assert.Equal(TourReviewRules.ActionRequestTourChanges, audit.Action);
        Assert.Equal("Can bo sung lich trinh ngay 2 va gia tre em", audit.NewData!["ly_do_tu_choi"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("    ")]
    [InlineData("qua ngan")]
    public async Task RequestChanges_MissingOrTooShortReason_ThrowsValidationError(string? reason)
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Da Nang", DeptAId, TourReviewRules.TourPendingReviewStatus, StaffCreatorId);

        var handler = CreateRequestChangesHandler(store, AccountTbId, clock);
        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new RequestTourChangesCommand(TourAId, reason)));

        Assert.Equal(400, ex.StatusCode);
        Assert.True(ex.Errors!.ContainsKey("reason"));
        Assert.Empty(store.AuditLogs);
    }

    [Fact]
    public async Task RequestChanges_ReasonExceedsMaxLength_ThrowsValidationError()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        var handler = CreateRequestChangesHandler(store, AccountTbId, clock);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new RequestTourChangesCommand(TourAId, new string('a', 1001))));

        Assert.Equal(400, ex.StatusCode);
        Assert.True(ex.Errors!.ContainsKey("reason"));
    }

    [Theory]
    [InlineData("NHAP")]
    [InlineData("DA_DUYET")]
    [InlineData("TU_CHOI")]
    [InlineData("CONG_KHAI")]
    [InlineData("NGUNG_BAN")]
    public async Task ApproveAndRequestChanges_InvalidSourceStatus_ThrowsConflict(string initialStatus)
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Da Nang", DeptAId, initialStatus, StaffCreatorId);

        var approveHandler = CreateApproveHandler(store, AccountTbId, clock);
        var requestHandler = CreateRequestChangesHandler(store, AccountTbId, clock);

        var ex1 = await Assert.ThrowsAsync<ConflictAppException>(() =>
            approveHandler.HandleAsync(new ApproveTourCommand(TourAId)));
        Assert.Equal("INVALID_TOUR_STATUS_TRANSITION", ex1.ErrorCode);

        var ex2 = await Assert.ThrowsAsync<ConflictAppException>(() =>
            requestHandler.HandleAsync(new RequestTourChangesCommand(TourAId, "Ly do hop le du muoi ky tu")));
        Assert.Equal("INVALID_TOUR_STATUS_TRANSITION", ex2.ErrorCode);
        Assert.Empty(store.AuditLogs);
    }

    [Fact]
    public async Task ApproveTour_ConditionalUpdateReturnsFalse_ThrowsConflictWithoutAudit()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore { ForceConditionalUpdateFailure = true };
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Da Nang", DeptAId, TourReviewRules.TourPendingReviewStatus, StaffCreatorId);

        var handler = CreateApproveHandler(store, AccountTbId, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new ApproveTourCommand(TourAId)));

        Assert.Equal("INVALID_TOUR_STATUS_TRANSITION", ex.ErrorCode);
        Assert.Empty(store.AuditLogs);
    }

    [Fact]
    public async Task ApproveTour_SelfCreatedTour_ThrowsSelfApprovalConflict()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Da Nang", DeptAId, TourReviewRules.TourPendingReviewStatus, StaffTbId);

        var handler = CreateApproveHandler(store, AccountTbId, clock);

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new ApproveTourCommand(TourAId)));

        Assert.Equal("SELF_APPROVAL_NOT_ALLOWED", ex.ErrorCode);
        Assert.Empty(store.AuditLogs);
    }

    [Fact]
    public async Task CrossDepartmentTourAccess_ReturnsNotFound()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourBId, "TOUR-02", "Tour Nhat Ban", DeptBId, TourReviewRules.TourPendingReviewStatus, StaffCreatorId);

        var detailHandler = new GetTourReviewDetailQueryHandler(CreateScopeResolver(store, AccountTbId, clock), store);
        var approveHandler = CreateApproveHandler(store, AccountTbId, clock);

        var exDetail = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            detailHandler.HandleAsync(new GetTourReviewDetailQuery(TourBId)));
        Assert.Equal("TOUR_NOT_FOUND", exDetail.ErrorCode);

        var exApprove = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            approveHandler.HandleAsync(new ApproveTourCommand(TourBId)));
        Assert.Equal("TOUR_NOT_FOUND", exApprove.ErrorCode);
    }

    [Fact]
    public async Task NoDepartmentAssignment_ThrowsForbiddenDepartmentScopeNotAssigned()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        var dashboardHandler = new GetDepartmentHeadDashboardQueryHandler(
            CreateScopeResolver(store, AccountTbId, clock),
            store,
            clock);

        var ex = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            dashboardHandler.HandleAsync(new GetDepartmentHeadDashboardQuery()));

        Assert.Equal("DEPARTMENT_SCOPE_NOT_ASSIGNED", ex.ErrorCode);
    }

    [Fact]
    public async Task FilterByUnassignedDepartmentId_ThrowsDepartmentScopeForbidden()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);

        var queueHandler = new GetTourReviewQueueQueryHandler(CreateScopeResolver(store, AccountTbId, clock), store);

        var ex = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            queueHandler.HandleAsync(new GetTourReviewQueueQuery(DepartmentId: DeptBId)));

        Assert.Equal("DEPARTMENT_SCOPE_FORBIDDEN", ex.ErrorCode);
    }

    [Fact]
    public async Task DepartmentToursQuery_ExcludesDraftToursEvenWhenRequested()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourAId, "TOUR-01", "Tour Nhap", DeptAId, TourReviewRules.TourDraftStatus, StaffCreatorId);

        var handler = new GetDepartmentToursQueryHandler(CreateScopeResolver(store, AccountTbId, clock), store);
        var allResult = await handler.HandleAsync(new GetDepartmentToursQuery());
        var draftResult = await handler.HandleAsync(new GetDepartmentToursQuery(Status: TourReviewRules.TourDraftStatus));

        Assert.Empty(allResult.Items);
        Assert.Empty(draftResult.Items);
    }

    [Fact]
    public async Task DeparturesQuery_TourIdOutsideScope_ThrowsNotFound()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        store.SetScope(AccountTbId, StaffTbId, "Truong Ban A", [new AssignedDepartmentDto(DeptAId, "BAN_A", "Ban Noi Dia")]);
        store.AddTour(TourBId, "TOUR-02", "Tour Nhat Ban", DeptBId, TourReviewRules.TourPublishedStatus, StaffCreatorId);

        var handler = new GetDepartmentDeparturesQueryHandler(CreateScopeResolver(store, AccountTbId, clock), store);

        var ex = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler.HandleAsync(new GetDepartmentDeparturesQuery(TourId: TourBId)));

        Assert.Equal("TOUR_NOT_FOUND", ex.ErrorCode);
    }

    [Fact]
    public async Task InvalidTourId_ThrowsValidationError()
    {
        var clock = new FakeDateTimeProvider(new DateTime(2026, 12, 16, 12, 0, 0, DateTimeKind.Utc));
        var store = new InMemoryDepartmentHeadStore();
        var handler = CreateApproveHandler(store, AccountTbId, clock);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new ApproveTourCommand("not-an-objectid")));

        Assert.Equal(400, ex.StatusCode);
        Assert.True(ex.Errors!.ContainsKey("tourId"));
    }

    private static ResolveDepartmentHeadScopeService CreateScopeResolver(
        InMemoryDepartmentHeadStore store,
        string accountId,
        FakeDateTimeProvider clock) =>
        new(new FakeCurrentUserService(accountId), store, clock);

    private static ApproveTourCommandHandler CreateApproveHandler(
        InMemoryDepartmentHeadStore store,
        string accountId,
        FakeDateTimeProvider clock) =>
        new(CreateScopeResolver(store, accountId, clock), store, store, new FakeUnitOfWork(), clock);

    private static RequestTourChangesCommandHandler CreateRequestChangesHandler(
        InMemoryDepartmentHeadStore store,
        string accountId,
        FakeDateTimeProvider clock) =>
        new(CreateScopeResolver(store, accountId, clock), store, store, new FakeUnitOfWork(), clock);

    private sealed class FakeDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    private sealed class FakeCurrentUserService(string accountId) : ICurrentUserService
    {
        public bool IsAuthenticated => true;
        public string? AccountId => accountId;
        public string? Email => "tb@dpv.local";
        public IReadOnlyList<string> Roles => [Role.DepartmentHeadRoleCode];
    }

    private sealed class FakeUnitOfWork : ITransactionUnitOfWork
    {
        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> operation,
            CancellationToken cancellationToken = default) =>
            operation(cancellationToken);
    }

    private sealed class TourRecord
    {
        public string TourId { get; init; } = string.Empty;
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string DepartmentId { get; init; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CreatedByStaffId { get; init; } = string.Empty;
        public string? ReviewerStaffId { get; set; }
        public DateTime? ReviewedAtUtc { get; set; }
        public string? RejectionReason { get; set; }
    }

    private sealed class InMemoryDepartmentHeadStore :
        IDepartmentHeadScopeRepository,
        ITourReviewRepository,
        IDepartmentDepartureReadRepository,
        ISystemAuditLogRepository
    {
        private readonly Dictionary<string, DepartmentHeadScopeDto> _scopes = new(StringComparer.Ordinal);
        private readonly Dictionary<string, TourRecord> _tours = new(StringComparer.Ordinal);
        public List<SystemAuditLog> AuditLogs { get; } = [];
        public bool ForceConditionalUpdateFailure { get; set; }

        public void SetScope(string accountId, string staffId, string staffName, IReadOnlyList<AssignedDepartmentDto> depts) =>
            _scopes[accountId] = new DepartmentHeadScopeDto(accountId, staffId, staffName, depts);

        public void AddTour(string id, string code, string name, string deptId, string status, string creatorId) =>
            _tours[id] = new TourRecord
            {
                TourId = id,
                Code = code,
                Name = name,
                DepartmentId = deptId,
                Status = status,
                CreatedByStaffId = creatorId
            };

        public TourRecord? GetTour(string id) => _tours.GetValueOrDefault(id);

        public Task<DepartmentHeadScopeDto?> GetActiveScopeByAccountIdAsync(
            string accountId, DateTime utcNow, CancellationToken cancellationToken = default) =>
            Task.FromResult(_scopes.GetValueOrDefault(accountId));

        public Task<DepartmentHeadDashboardDataDto> GetDashboardDataAsync(
            IReadOnlyList<string> departmentIds, DateTime utcNow, CancellationToken cancellationToken = default)
        {
            var inScope = _tours.Values.Where(t => departmentIds.Contains(t.DepartmentId)).ToList();
            var counts = TourReviewRules.AllTourStatuses.ToDictionary(
                s => s,
                s => (long)inScope.Count(t => t.Status == s),
                StringComparer.Ordinal);
            return Task.FromResult(new DepartmentHeadDashboardDataDto(
                counts,
                counts[TourReviewRules.TourPendingReviewStatus],
                Array.Empty<TourReviewSummaryDto>(),
                Array.Empty<DepartmentDepartureSummaryDto>(),
                0,
                0));
        }

        public Task<PagedResult<TourReviewSummaryDto>> GetPagedToursAsync(
            DepartmentTourQueryCriteria criteria, CancellationToken cancellationToken = default)
        {
            var matched = _tours.Values
                .Where(t => criteria.DepartmentIds.Contains(t.DepartmentId) && criteria.AllowedStatuses.Contains(t.Status))
                .Select(t => new TourReviewSummaryDto(
                    t.TourId, t.Code, t.Name, t.DepartmentId, "Ban", "Tham quan", 3, 2, 1000m,
                    "Manager", DateTime.UtcNow, t.Status, 0))
                .ToList();
            return Task.FromResult(new PagedResult<TourReviewSummaryDto>(matched, matched.Count, criteria.Page, criteria.PageSize));
        }

        public Task<TourReviewDetailDto?> GetTourDetailInScopeAsync(
            string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            if (t is null || !departmentIds.Contains(t.DepartmentId))
                return Task.FromResult<TourReviewDetailDto?>(null);

            return Task.FromResult<TourReviewDetailDto?>(new TourReviewDetailDto(
                t.TourId, t.Code, t.Name, null, null, 3, 2, 1000m, null, null, 2, 20,
                t.DepartmentId, "Ban", "type-1", "Tham quan", t.Status, t.CreatedByStaffId, "Creator",
                DateTime.UtcNow, new TourLastReviewDto(null, t.ReviewedAtUtc, t.RejectionReason),
                Array.Empty<TourPlaceDetailDto>(), Array.Empty<TourDepartureBriefDto>(),
                Array.Empty<TourReviewHistoryItemDto>(), TourReviewRules.GetAllowedReviewActions(t.Status)));
        }

        public Task<TourReviewDetailDto?> GetAdminTourDetailAsync(
            string tourId, CancellationToken cancellationToken = default)
        {
            var tour = _tours.GetValueOrDefault(tourId);
            return tour is null
                ? Task.FromResult<TourReviewDetailDto?>(null)
                : GetTourDetailInScopeAsync(tourId, [tour.DepartmentId], cancellationToken);
        }

        public Task<bool> TryUpdateAdminTourReviewStatusAsync(
            string tourId, string expectedCurrentStatus, string targetStatus, string? reviewerStaffProfileId,
            DateTime reviewedAtUtc, string? rejectionReason, CancellationToken cancellationToken = default)
        {
            var tour = _tours.GetValueOrDefault(tourId);
            return tour is null
                ? Task.FromResult(false)
                : TryUpdateTourReviewStatusAsync(tourId, [tour.DepartmentId], expectedCurrentStatus,
                    targetStatus, reviewerStaffProfileId ?? "", reviewedAtUtc, rejectionReason, cancellationToken);
        }

        public Task<TourReviewActionTargetDto?> GetTourForReviewActionAsync(
            string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            if (t is null || !departmentIds.Contains(t.DepartmentId))
                return Task.FromResult<TourReviewActionTargetDto?>(null);
            return Task.FromResult<TourReviewActionTargetDto?>(
                new TourReviewActionTargetDto(t.TourId, t.Code, t.Name, t.DepartmentId, t.Status, t.CreatedByStaffId));
        }

        public Task<bool> TryUpdateTourReviewStatusAsync(
            string tourId, IReadOnlyList<string> departmentIds, string expectedCurrentStatus,
            string targetStatus, string reviewerStaffProfileId, DateTime reviewedAtUtc,
            string? rejectionReason, CancellationToken cancellationToken = default)
        {
            if (ForceConditionalUpdateFailure) return Task.FromResult(false);
            var t = _tours.GetValueOrDefault(tourId);
            if (t is null || !departmentIds.Contains(t.DepartmentId) || t.Status != expectedCurrentStatus)
                return Task.FromResult(false);

            t.Status = targetStatus;
            t.ReviewerStaffId = reviewerStaffProfileId;
            t.ReviewedAtUtc = reviewedAtUtc;
            t.RejectionReason = rejectionReason;
            return Task.FromResult(true);
        }

        public Task<bool> IsTourInScopeAsync(
            string tourId, IReadOnlyList<string> departmentIds, CancellationToken cancellationToken = default)
        {
            var t = _tours.GetValueOrDefault(tourId);
            return Task.FromResult(t is not null && departmentIds.Contains(t.DepartmentId));
        }

        public Task<PagedResult<DepartmentDepartureSummaryDto>> GetPagedDeparturesAsync(
            DepartmentDepartureQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<DepartmentDepartureSummaryDto>(
                Array.Empty<DepartmentDepartureSummaryDto>(), 0, criteria.Page, criteria.PageSize));

        public string GenerateId() => $"audit-{AuditLogs.Count + 1}";

        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken cancellationToken = default)
        {
            AuditLogs.Add(auditLog);
            return Task.CompletedTask;
        }
    }
}
