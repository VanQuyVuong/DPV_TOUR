using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.Commands;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departments.Commands;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Manager;

public sealed class ManagerHandlersTests
{
    [Fact]
    public void ManagerRules_TourAndDepartureLifecycle_MatchSchemaV2()
    {
        Assert.True(ManagerRules.CanSubmitTourForReview("NHAP"));
        Assert.True(ManagerRules.CanSubmitTourForReview("TU_CHOI"));
        Assert.False(ManagerRules.CanSubmitTourForReview("CHO_DUYET"));
        Assert.False(ManagerRules.CanEditTourContent("CHO_DUYET"));
        Assert.True(ManagerRules.CanPublishTour("DA_DUYET"));
        Assert.False(ManagerRules.CanPublishTour("NHAP"));
        Assert.True(ManagerRules.CanDiscontinueTour("CONG_KHAI"));
        Assert.True(ManagerRules.CanReturnTourToDraft("TU_CHOI"));

        Assert.True(ManagerRules.CanTransitionDepartureStatus("MOI_TAO", "MO_DANG_KY"));
        Assert.True(ManagerRules.CanTransitionDepartureStatus("MO_DANG_KY", "DA_DAY"));
        Assert.False(ManagerRules.CanTransitionDepartureStatus("DA_HOAN_THANH", "MO_DANG_KY"));
        Assert.False(ManagerRules.CanTransitionDepartureStatus("DA_HUY", "MO_DANG_KY"));
    }

    [Fact]
    public async Task CreateTour_WithoutStaffProfile_ThrowsConflict()
    {
        var handler = new CreateManagerTourCommandHandler(
            new FakeTourRepo(),
            new FakeDepartmentRepo(),
            new FakeStaffResolver(null),
            new FakeAuditRepo(),
            new FakeCurrentUser("acc-1"),
            new FakeClock());

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new CreateManagerTourCommand(
                "TOUR-01", "Tour Da Nang", null, null, 3, 2,
                2500000m, 1500000m, null, 1, 20,
                "type-1", "dept-1", null, [], [], null, null)));

        Assert.Equal("STAFF_PROFILE_REQUIRED", ex.ErrorCode);
    }

    [Fact]
    public async Task CreateTour_WithValidInput_CreatesDraftUsingStaffProfileId()
    {
        var tourRepo = new FakeTourRepo();
        var auditRepo = new FakeAuditRepo();
        var handler = new CreateManagerTourCommandHandler(
            tourRepo,
            new FakeDepartmentRepo(),
            new FakeStaffResolver(new ManagerStaffContextDto("acc-1", "staff-99", "Manager A", "NS-01")),
            auditRepo,
            new FakeCurrentUser("acc-1"),
            new FakeClock());

        var created = await handler.HandleAsync(new CreateManagerTourCommand(
            "tour-da-nang", "Tour Đà Nẵng 3N2Đ", "Mô tả", null, 3, 2,
            2500000m, null, null, 1, 20,
            "type-1", "dept-1", null, [], [], null, null));

        Assert.Equal("TOUR-DA-NANG", created.Code);
        Assert.Equal("NHAP", created.Status);
        Assert.Equal("staff-99", tourRepo.LastCreatedByStaffId);
        Assert.Single(auditRepo.Logs);
        Assert.Equal(ManagerRules.ActionCreateTour, auditRepo.Logs[0].Action);
    }

    [Fact]
    public async Task UpdateDeparture_ReducingCapacityBelowBookedSeats_ThrowsConflict()
    {
        var depRepo = new FakeDepartureRepo(new ManagerDepartureSnapshotDto("dep-1", "DOT-01", "tour-1", "MO_DANG_KY", 20, 12));
        var handler = new UpdateManagerDepartureCommandHandler(
            depRepo, new FakeAuditRepo(), new FakeCurrentUser("acc-1"), new FakeClock());

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new UpdateManagerDepartureCommand(
                "dep-1",
                DateTime.UtcNow.AddDays(10),
                DateTime.UtcNow.AddDays(12),
                10,
                2500000m, null, null, null, null)));

        Assert.Equal("CAPACITY_BELOW_BOOKED_SEATS", ex.ErrorCode);
    }

    [Fact]
    public async Task TransitionTour_InvalidTransition_ThrowsConflict()
    {
        var tourRepo = new FakeTourRepo(new ManagerTourSnapshotDto("tour-1", "T1", "Tour", "dept-1", "NHAP"));
        var handler = new TransitionManagerTourStatusCommandHandler(
            tourRepo, new FakeAuditRepo(), new FakeCurrentUser("acc-1"), new FakeClock());

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new TransitionManagerTourStatusCommand(
                "tour-1", ManagerRules.ActionPublishTour, null, null)));

        Assert.Equal("INVALID_TOUR_STATE_TRANSITION", ex.ErrorCode);
    }

    [Fact]
    public async Task AssignDepartmentLeader_WhenLeaderAlreadyExists_ThrowsConflict()
    {
        var deptRepo = new FakeDepartmentRepo { AssignOutcome = ManagerAssignmentOutcome.LeaderAlreadyAssigned };
        var handler = new AssignDepartmentStaffCommandHandler(
            deptRepo,
            new FakeStaffResolver(new ManagerStaffContextDto("acc-1", "staff-1", "Mgr", "NS-01")),
            new FakeAuditRepo(),
            new FakeCurrentUser("acc-1"),
            new FakeClock());

        var ex = await Assert.ThrowsAsync<ConflictAppException>(() =>
            handler.HandleAsync(new AssignDepartmentStaffCommand(
                "dept-1", "staff-tb-2", "TRUONG_BAN", null, null, null)));

        Assert.Equal("DEPARTMENT_LEADER_EXISTS", ex.ErrorCode);
    }

    private sealed class FakeClock : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = new(2026, 12, 19, 4, 0, 0, DateTimeKind.Utc);
    }

    private sealed class FakeCurrentUser(string? accountId) : ICurrentUserService
    {
        public string? AccountId => accountId;
        public string? Email => accountId is not null ? "demo.quanly@dpv-tour.local" : null;
        public IReadOnlyList<string> Roles => [Role.ManagerRoleCode];
        public bool IsAuthenticated => accountId is not null;
    }

    private sealed class FakeStaffResolver(ManagerStaffContextDto? staff) : IManagerStaffResolver
    {
        public Task<ManagerStaffContextDto?> GetActiveStaffByAccountIdAsync(string accountId, CancellationToken cancellationToken = default) =>
            Task.FromResult(staff);
    }

    private sealed class FakeAuditRepo : ISystemAuditLogRepository
    {
        public List<SystemAuditLog> Logs { get; } = [];
        public string GenerateId() => $"audit-{Logs.Count + 1}";
        public Task CreateAsync(SystemAuditLog auditLog, CancellationToken cancellationToken = default)
        {
            Logs.Add(auditLog);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeDepartmentRepo : IManagerDepartmentRepository
    {
        public ManagerAssignmentOutcome AssignOutcome { get; set; } = ManagerAssignmentOutcome.Success;

        public Task<PagedResult<ManagerDepartmentSummaryDto>> GetPagedAsync(ManagerDepartmentQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<ManagerDepartmentSummaryDto>([], 0, criteria.Page, criteria.PageSize));
        public Task<ManagerDepartmentDetailDto?> GetDetailAsync(string departmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerDepartmentDetailDto?>(null);
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
        public Task<bool> ExistsActiveByIdAsync(string departmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<ManagerDepartmentSummaryDto> CreateAsync(CreateManagerDepartmentRecord record, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
        public Task<ManagerDepartmentSummaryDto?> UpdateAsync(string departmentId, UpdateManagerDepartmentRecord record, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
        public Task<ManagerDepartmentSummaryDto?> UpdateStatusAsync(string departmentId, string targetStatus, CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
        public Task<ManagerDepartmentAssignmentResult> AssignStaffAsync(AssignDepartmentStaffRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDepartmentAssignmentResult(AssignOutcome));
        public Task<ManagerDepartmentAssignmentDto?> EndAssignmentAsync(string departmentId, string assignmentId, DateTime endedAtUtc, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerDepartmentAssignmentDto?>(null);
    }

    private sealed class FakeTourRepo(ManagerTourSnapshotDto? snapshot = null) : IManagerTourRepository
    {
        public string? LastCreatedByStaffId { get; private set; }
        private ManagerTourDetailDto? _detail;

        public Task<PagedResult<ManagerTourSummaryDto>> GetPagedAsync(ManagerTourQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<ManagerTourSummaryDto>([], 0, criteria.Page, criteria.PageSize));
        public Task<ManagerTourDetailDto?> GetDetailAsync(string tourId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_detail);
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
        public Task<bool> TourTypeExistsAsync(string tourTypeId, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<bool> AllPlacesExistAsync(IReadOnlyList<string> placeIds, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<ManagerTourSnapshotDto?> GetSnapshotAsync(string tourId, CancellationToken cancellationToken = default) =>
            Task.FromResult(snapshot);
        public Task<string> CreateAsync(CreateManagerTourRecord record, CancellationToken cancellationToken = default)
        {
            LastCreatedByStaffId = record.CreatedByStaffProfileId;
            _detail = new ManagerTourDetailDto(
                "tour-new", record.Code, record.Name, record.ShortDescription, record.Description,
                record.Days, record.Nights, record.AdultPrice, record.ChildPrice, record.InfantPrice,
                record.MinGuests, record.MaxGuests, record.DepartmentId, "Ban Noi Dia",
                record.TourTypeId, "Tham quan", ManagerRules.TourStatusDraft,
                record.CreatedByStaffProfileId, "Manager A", record.CreatedAtUtc,
                null, null, null, [], [], [], ManagerRules.GetAllowedTourActions(ManagerRules.TourStatusDraft),
                record.CoverImageUrl, []);
            return Task.FromResult("tour-new");
        }
        public Task<bool> UpdateAsync(string tourId, UpdateManagerTourRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<bool> TryTransitionStatusAsync(
            string tourId,
            string expectedStatus,
            string targetStatus,
            bool clearRejectionReason,
            CancellationToken cancellationToken = default,
            string? rejectionReason = null,
            DateTime? reviewedAtUtc = null) =>
            Task.FromResult(true);
    }

    private sealed class FakeDepartureRepo(ManagerDepartureSnapshotDto? snapshot = null) : IManagerDepartureRepository
    {
        public Task<PagedResult<ManagerDepartureSummaryDto>> GetPagedAsync(ManagerDepartureQueryCriteria criteria, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<ManagerDepartureSummaryDto>([], 0, criteria.Page, criteria.PageSize));
        public Task<ManagerDepartureDetailDto?> GetDetailAsync(string departureId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerDepartureDetailDto?>(null);
        public Task<bool> ExistsByCodeAsync(string code, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
        public Task<ManagerDepartureSnapshotDto?> GetSnapshotAsync(string departureId, CancellationToken cancellationToken = default) =>
            Task.FromResult(snapshot);
        public Task<string> CreateAsync(CreateManagerDepartureRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult("dep-new");
        public Task<bool> UpdateAsync(string departureId, UpdateManagerDepartureRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<bool> TryTransitionStatusAsync(string departureId, string expectedStatus, string targetStatus, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<bool> ReplaceItineraryAsync(string departureId, IReadOnlyList<ManagerItineraryItemInput> items, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
        public Task<ManagerGuideAssignmentResult> AssignGuideAsync(AssignDepartureGuideRecord record, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerGuideAssignmentResult(ManagerGuideAssignmentOutcome.Success));
        public Task<ManagerDepartureGuideAssignmentDto?> CancelGuideAssignmentAsync(string departureId, string assignmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult<ManagerDepartureGuideAssignmentDto?>(null);
    }
}
