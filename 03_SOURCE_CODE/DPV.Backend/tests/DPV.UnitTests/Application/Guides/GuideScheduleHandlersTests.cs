using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Guides.DTOs;
using DPV.Application.Features.Guides.Queries;
using DPV.Domain.Common;
using DPV.Domain.Entities;

namespace DPV.UnitTests.Application.Guides;

public sealed class GuideScheduleHandlersTests
{
    private const string DepIdAssignedActive = "676000000000000000000101";
    private const string DepIdAssignedCompleted = "676000000000000000000102";
    private const string DepIdOtherGuide = "676000000000000000000103";
    private const string DepIdMissing = "676000000000000000000199";

    [Theory]
    [InlineData(null, null)]
    [InlineData("   ", null)]
    [InlineData("079095001234", "****1234")]
    [InlineData("C9876543", "****6543")]
    [InlineData("1234", "****")]
    [InlineData("12", "****")]
    public void GuideScheduleRules_MaskDocumentNumber_NeverExposesPlaintext(string? input, string? expected)
    {
        var masked = GuideScheduleRules.MaskDocumentNumber(input);
        Assert.Equal(expected, masked);
    }

    [Fact]
    public void GuideScheduleRules_ResolveAllowedDepartureStatuses_ExcludesHiddenStates()
    {
        var upcoming = GuideScheduleRules.ResolveAllowedDepartureStatuses(GuideScheduleRules.ScopeActiveUpcoming);
        Assert.DoesNotContain(GuideScheduleRules.DepartureStatusCreated, upcoming);
        Assert.DoesNotContain(GuideScheduleRules.DepartureStatusCancelled, upcoming);
        Assert.DoesNotContain(GuideScheduleRules.DepartureStatusCompleted, upcoming);
        Assert.Contains(GuideScheduleRules.DepartureStatusInProgress, upcoming);

        var completed = GuideScheduleRules.ResolveAllowedDepartureStatuses(GuideScheduleRules.ScopeCompleted);
        Assert.Equal([GuideScheduleRules.DepartureStatusCompleted], completed);

        var all = GuideScheduleRules.ResolveAllowedDepartureStatuses(GuideScheduleRules.ScopeAll);
        Assert.DoesNotContain(GuideScheduleRules.DepartureStatusCreated, all);
        Assert.DoesNotContain(GuideScheduleRules.DepartureStatusCancelled, all);
        Assert.Contains(GuideScheduleRules.DepartureStatusCompleted, all);

        var cancelledFiltered = GuideScheduleRules.ResolveAllowedDepartureStatuses(
            GuideScheduleRules.ScopeAll,
            GuideScheduleRules.DepartureStatusCancelled);
        Assert.Empty(cancelledFiltered);
    }

    [Fact]
    public async Task GetMyAssignedDepartures_Unauthenticated_Throws401()
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var currentUser = new FakeCurrentUser(false, null, null, []);

        var handler = new GetMyAssignedDeparturesQueryHandler(currentUser, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            handler.HandleAsync(new GetMyAssignedDeparturesQuery()));

        Assert.Equal(401, ex.StatusCode);
        Assert.Equal("UNAUTHORIZED", ex.ErrorCode);
    }

    [Fact]
    public async Task GetMyAssignedDepartures_NonGuideOrLockedAccount_Throws403()
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));

        store.SeedAccount("acc-mgr", "mgr_01", Account.ActiveStatus, [Role.ManagerRoleCode], clock.UtcNow);
        var mgrUser = new FakeCurrentUser(true, "acc-mgr", "mgr@dpv.local", [Role.ManagerRoleCode]);
        var handler1 = new GetMyAssignedDeparturesQueryHandler(mgrUser, store, store, store, clock);

        var ex1 = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            handler1.HandleAsync(new GetMyAssignedDeparturesQuery()));
        Assert.Equal(403, ex1.StatusCode);
        Assert.Equal("GUIDE_ROLE_REQUIRED", ex1.ErrorCode);

        store.SeedAccount("acc-locked", "hdv_locked", Account.LockedStatus, [Role.GuideRoleCode], clock.UtcNow);
        var lockedUser = new FakeCurrentUser(true, "acc-locked", "locked@dpv.local", [Role.GuideRoleCode]);
        var handler2 = new GetMyAssignedDeparturesQueryHandler(lockedUser, store, store, store, clock);

        var ex2 = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            handler2.HandleAsync(new GetMyAssignedDeparturesQuery()));
        Assert.Equal(403, ex2.StatusCode);
        Assert.Equal("ACCOUNT_NOT_ACTIVE", ex2.ErrorCode);
    }

    [Fact]
    public async Task GetMyAssignedDepartures_WithoutStaffProfile_ReturnsEmptyResultWithHasStaffProfileFalse()
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        store.SeedAccount("acc-hdv-noprofile", "demo_hdv", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow);

        var user = new FakeCurrentUser(true, "acc-hdv-noprofile", "hdv@dpv.local", [Role.GuideRoleCode]);
        var handler = new GetMyAssignedDeparturesQueryHandler(user, store, store, store, clock);

        var result = await handler.HandleAsync(new GetMyAssignedDeparturesQuery());

        Assert.False(result.HasStaffProfile);
        Assert.Null(result.GuideProfile);
        Assert.Equal(0, result.Departures.TotalCount);
        Assert.Empty(result.Departures.Items);
    }

    [Fact]
    public async Task GetMyAssignedDepartures_WithStaffProfile_ScopesStrictlyToAssignedGuideAndRequestedScope()
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        store.SeedGuide("acc-hdv-1", "hdv_01", "staff-hdv-1", "HDV-001", "Nguyen Tuan Anh", clock.UtcNow);
        store.SeedGuide("acc-hdv-2", "hdv_02", "staff-hdv-2", "HDV-002", "Le Thu Thao", clock.UtcNow);

        store.AddDepartureAssignment("staff-hdv-1", DepIdAssignedActive, "DOT-01", GuideScheduleRules.DepartureStatusInProgress, GuideScheduleRules.GuideRoleMain, clock.UtcNow);
        store.AddDepartureAssignment("staff-hdv-1", DepIdAssignedCompleted, "DOT-02", GuideScheduleRules.DepartureStatusCompleted, GuideScheduleRules.GuideRoleAssistant, clock.UtcNow.AddDays(-10));
        store.AddDepartureAssignment("staff-hdv-2", DepIdOtherGuide, "DOT-03", GuideScheduleRules.DepartureStatusInProgress, GuideScheduleRules.GuideRoleMain, clock.UtcNow);

        var user1 = new FakeCurrentUser(true, "acc-hdv-1", "hdv1@dpv.local", [Role.GuideRoleCode]);
        var handler = new GetMyAssignedDeparturesQueryHandler(user1, store, store, store, clock);

        var upcoming = await handler.HandleAsync(new GetMyAssignedDeparturesQuery(Scope: GuideScheduleRules.ScopeActiveUpcoming));
        Assert.True(upcoming.HasStaffProfile);
        Assert.Equal("HDV-001", upcoming.GuideProfile?.StaffCode);
        Assert.Single(upcoming.Departures.Items);
        Assert.Equal(DepIdAssignedActive, upcoming.Departures.Items[0].DepartureId);

        var completed = await handler.HandleAsync(new GetMyAssignedDeparturesQuery(Scope: GuideScheduleRules.ScopeCompleted));
        Assert.Single(completed.Departures.Items);
        Assert.Equal(DepIdAssignedCompleted, completed.Departures.Items[0].DepartureId);

        var all = await handler.HandleAsync(new GetMyAssignedDeparturesQuery(Scope: GuideScheduleRules.ScopeAll));
        Assert.Equal(2, all.Departures.TotalCount);
        Assert.DoesNotContain(all.Departures.Items, d => d.DepartureId == DepIdOtherGuide);
    }

    [Theory]
    [InlineData("INVALID_SCOPE", null, null, 1, 20)]
    [InlineData("ACTIVE_UPCOMING", "BAD_STATUS", null, 1, 20)]
    [InlineData("ACTIVE_UPCOMING", null, "ADMIN", 1, 20)]
    [InlineData("ACTIVE_UPCOMING", null, null, 0, 20)]
    [InlineData("ACTIVE_UPCOMING", null, null, 1, 101)]
    public async Task GetMyAssignedDepartures_InvalidQuery_Throws400ValidationError(
        string scope,
        string? status,
        string? guideRole,
        int page,
        int pageSize)
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        var user = new FakeCurrentUser(true, "acc-1", "hdv@dpv.local", [Role.GuideRoleCode]);
        var handler = new GetMyAssignedDeparturesQueryHandler(user, store, store, store, clock);

        var ex = await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler.HandleAsync(new GetMyAssignedDeparturesQuery(scope, status, guideRole, null, null, null, page, pageSize)));

        Assert.Equal(400, ex.StatusCode);
        Assert.Equal("VALIDATION_ERROR", ex.ErrorCode);
    }

    [Fact]
    public async Task GetGuideDepartureDetail_Distinguishes400_403_And404()
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        store.SeedGuide("acc-hdv-1", "hdv_01", "staff-hdv-1", "HDV-001", "Nguyen Tuan Anh", clock.UtcNow);
        store.SeedGuide("acc-hdv-2", "hdv_02", "staff-hdv-2", "HDV-002", "Le Thu Thao", clock.UtcNow);
        store.SeedAccount("acc-hdv-noprofile", "hdv_np", Account.ActiveStatus, [Role.GuideRoleCode], clock.UtcNow);

        store.AddDepartureAssignment("staff-hdv-1", DepIdAssignedActive, "DOT-01", GuideScheduleRules.DepartureStatusInProgress, GuideScheduleRules.GuideRoleMain, clock.UtcNow);
        store.AddDepartureAssignment("staff-hdv-2", DepIdOtherGuide, "DOT-03", GuideScheduleRules.DepartureStatusInProgress, GuideScheduleRules.GuideRoleMain, clock.UtcNow);

        var handler1 = new GetGuideDepartureDetailQueryHandler(
            new FakeCurrentUser(true, "acc-hdv-1", "hdv1@dpv.local", [Role.GuideRoleCode]),
            store, store, store, clock);

        // 400 invalid ObjectId
        await Assert.ThrowsAsync<ValidationAppException>(() =>
            handler1.HandleAsync(new GetGuideDepartureDetailQuery("not-an-id")));

        // 404 missing departure
        var notFound = await Assert.ThrowsAsync<NotFoundAppException>(() =>
            handler1.HandleAsync(new GetGuideDepartureDetailQuery(DepIdMissing)));
        Assert.Equal("DEPARTURE_NOT_FOUND", notFound.ErrorCode);

        // 403 cross-guide access
        var crossGuide = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            handler1.HandleAsync(new GetGuideDepartureDetailQuery(DepIdOtherGuide)));
        Assert.Equal("GUIDE_DEPARTURE_ACCESS_DENIED", crossGuide.ErrorCode);

        // 403 no staff profile
        var handlerNoProfile = new GetGuideDepartureDetailQueryHandler(
            new FakeCurrentUser(true, "acc-hdv-noprofile", "np@dpv.local", [Role.GuideRoleCode]),
            store, store, store, clock);
        var noProfileEx = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            handlerNoProfile.HandleAsync(new GetGuideDepartureDetailQuery(DepIdAssignedActive)));
        Assert.Equal("GUIDE_DEPARTURE_ACCESS_DENIED", noProfileEx.ErrorCode);

        // 200 assigned departure
        var detail = await handler1.HandleAsync(new GetGuideDepartureDetailQuery(DepIdAssignedActive));
        Assert.Equal(DepIdAssignedActive, detail.DepartureId);
        Assert.Equal("DOT-01", detail.DepartureCode);
    }

    [Fact]
    public async Task GetGuideDeparturePassengers_EnforcesCrossGuideDenialAndPrivacyFiltering()
    {
        var store = new InMemoryGuideStore();
        var clock = new FakeClock(new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc));
        store.SeedGuide("acc-hdv-1", "hdv_01", "staff-hdv-1", "HDV-001", "Nguyen Tuan Anh", clock.UtcNow);
        store.SeedGuide("acc-hdv-2", "hdv_02", "staff-hdv-2", "HDV-002", "Le Thu Thao", clock.UtcNow);

        store.AddDepartureAssignment("staff-hdv-1", DepIdAssignedActive, "DOT-01", GuideScheduleRules.DepartureStatusInProgress, GuideScheduleRules.GuideRoleMain, clock.UtcNow);
        store.AddDepartureAssignment("staff-hdv-2", DepIdOtherGuide, "DOT-03", GuideScheduleRules.DepartureStatusInProgress, GuideScheduleRules.GuideRoleMain, clock.UtcNow);

        store.AddPassenger(DepIdAssignedActive, new GuidePassengerItemDto(
            PassengerId: "pax-1",
            BookingCode: "BK-001",
            FullName: "Tran Anh Tuan",
            PassengerType: "NGUOI_LON",
            Gender: "NAM",
            Nationality: "VN",
            IsContactPerson: true,
            ContactPhone: "0912456789",
            MaskedDocumentNumber: "079095001928", // intentionally unmasked to prove defense-in-depth in handler
            SpecialNote: "An chay"));

        store.AddPassenger(DepIdAssignedActive, new GuidePassengerItemDto(
            PassengerId: "pax-2",
            BookingCode: "BK-001",
            FullName: "Pham Thu Trang",
            PassengerType: "NGUOI_LON",
            Gender: "NU",
            Nationality: "VN",
            IsContactPerson: false,
            ContactPhone: "0988777666", // intentionally leaked by repo to prove handler strips non-contact phone
            MaskedDocumentNumber: "079096004319",
            SpecialNote: null));

        var handler = new GetGuideDeparturePassengersQueryHandler(
            new FakeCurrentUser(true, "acc-hdv-1", "hdv1@dpv.local", [Role.GuideRoleCode]),
            store, store, store, clock);

        // Cross-guide rejected
        var crossEx = await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            handler.HandleAsync(new GetGuideDeparturePassengersQuery(DepIdOtherGuide)));
        Assert.Equal("GUIDE_DEPARTURE_ACCESS_DENIED", crossEx.ErrorCode);

        // Assigned manifest filtered cleanly
        var manifest = await handler.HandleAsync(new GetGuideDeparturePassengersQuery(DepIdAssignedActive));
        Assert.Equal(2, manifest.Passengers.TotalCount);

        var contactPax = Assert.Single(manifest.Passengers.Items, p => p.PassengerId == "pax-1");
        Assert.Equal("0912456789", contactPax.ContactPhone);
        Assert.Equal("****1928", contactPax.MaskedDocumentNumber);

        var companionPax = Assert.Single(manifest.Passengers.Items, p => p.PassengerId == "pax-2");
        Assert.Null(companionPax.ContactPhone);
        Assert.Equal("****4319", companionPax.MaskedDocumentNumber);
    }

    private sealed class FakeClock(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    private sealed class FakeCurrentUser(
        bool isAuthenticated,
        string? accountId,
        string? email,
        IReadOnlyList<string> roles) : ICurrentUserService
    {
        public bool IsAuthenticated { get; } = isAuthenticated;
        public string? AccountId { get; } = accountId;
        public string? Email { get; } = email;
        public IReadOnlyList<string> Roles { get; } = roles;
    }

    private sealed class InMemoryGuideStore : IAccountRepository, IRoleRepository, IGuideScheduleRepository
    {
        private readonly Dictionary<string, Account> _accounts = new(StringComparer.Ordinal);
        private readonly Dictionary<string, List<string>> _rolesByAccount = new(StringComparer.Ordinal);
        private readonly Dictionary<string, GuideStaffProfileSummaryDto> _profilesByAccount = new(StringComparer.Ordinal);
        private readonly List<(string StaffId, GuideAssignedDepartureItemDto Item)> _assignments = [];
        private readonly Dictionary<string, List<GuidePassengerItemDto>> _passengersByDeparture = new(StringComparer.Ordinal);

        public void SeedAccount(string accountId, string username, string status, IReadOnlyList<string> roles, DateTime utcNow)
        {
            _accounts[accountId] = new Account(
                accountId, username, $"{username}@dpv.local", "HASH", status, true, null, 0, null, null, utcNow, utcNow);
            _rolesByAccount[accountId] = roles.ToList();
        }

        public void SeedGuide(string accountId, string username, string staffId, string staffCode, string fullName, DateTime utcNow)
        {
            SeedAccount(accountId, username, Account.ActiveStatus, [Role.GuideRoleCode], utcNow);
            _profilesByAccount[accountId] = new GuideStaffProfileSummaryDto(staffId, staffCode, fullName, "DANG_LAM_VIEC");
        }

        public void AddDepartureAssignment(
            string staffId,
            string departureId,
            string departureCode,
            string departureStatus,
            string guideRole,
            DateTime startDateUtc)
        {
            _assignments.Add((staffId, new GuideAssignedDepartureItemDto(
                DepartureId: departureId,
                DepartureCode: departureCode,
                TourId: "676000000000000000000201",
                TourCode: "TOUR-01",
                TourName: "Tour Ha Long 3N2D",
                TourTypeName: "Tham quan",
                DepartmentName: "Ban Noi Dia",
                DurationDays: 3,
                DurationNights: 2,
                StartDateUtc: startDateUtc,
                EndDateUtc: startDateUtc.AddDays(2),
                DepartureStatus: departureStatus,
                MaxCapacity: 24,
                BookedCount: 10,
                AssignmentId: $"assign-{departureCode}",
                GuideRole: guideRole,
                AssignmentStatus: GuideScheduleRules.AssignmentStatusConfirmed,
                AssignedAtUtc: startDateUtc.AddDays(-5),
                AssignmentNote: "Mang theo the HDV")));
        }

        public void AddPassenger(string departureId, GuidePassengerItemDto passenger)
        {
            if (!_passengersByDeparture.TryGetValue(departureId, out var list))
            {
                list = [];
                _passengersByDeparture[departureId] = list;
            }
            list.Add(passenger);
        }

        public string GenerateId() => Guid.NewGuid().ToString("N");
        public Task<Account?> GetByIdAsync(string accountId, CancellationToken ct = default) =>
            Task.FromResult(_accounts.TryGetValue(accountId, out var acc) ? acc : null);
        public Task<Account?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default) => Task.FromResult<Account?>(null);
        public Task<Account?> GetByUsernameAsync(string username, CancellationToken ct = default) => Task.FromResult<Account?>(null);
        public Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct = default) => Task.FromResult(false);
        public Task<bool> ExistsByUsernameAsync(string username, CancellationToken ct = default) => Task.FromResult(false);
        public Task CreateAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;
        public Task UpdateLoginStateAsync(Account account, CancellationToken ct = default) => Task.CompletedTask;

        public string GenerateAssignmentId() => Guid.NewGuid().ToString("N");
        public Task<Role?> GetByCodeAsync(string roleCode, CancellationToken ct = default) => Task.FromResult<Role?>(null);
        public Task AssignRoleAsync(AccountRoleAssignment assignment, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<string>> GetActiveRoleCodesByAccountIdAsync(string accountId, DateTime utcNow, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<string>>(_rolesByAccount.TryGetValue(accountId, out var roles) ? roles : Array.Empty<string>());

        public Task<GuideStaffProfileSummaryDto?> GetGuideProfileByAccountIdAsync(string accountId, CancellationToken ct = default) =>
            Task.FromResult(_profilesByAccount.TryGetValue(accountId, out var profile) ? profile : null);

        public Task<PagedResult<GuideAssignedDepartureItemDto>> GetAssignedDeparturesAsync(
            GuideScheduleQueryCriteria criteria,
            CancellationToken ct = default)
        {
            var matched = _assignments
                .Where(a => a.StaffId == criteria.StaffProfileId)
                .Select(a => a.Item)
                .Where(d => criteria.AllowedDepartureStatuses.Contains(d.DepartureStatus, StringComparer.Ordinal))
                .Where(d => criteria.GuideRole is null || d.GuideRole == criteria.GuideRole)
                .Where(d => criteria.Search is null ||
                    d.TourName.Contains(criteria.Search, StringComparison.OrdinalIgnoreCase) ||
                    d.DepartureCode.Contains(criteria.Search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(d => d.StartDateUtc)
                .ToList();

            var paged = matched.Skip((criteria.Page - 1) * criteria.PageSize).Take(criteria.PageSize).ToList();
            return Task.FromResult(new PagedResult<GuideAssignedDepartureItemDto>(paged, matched.Count, criteria.Page, criteria.PageSize));
        }

        public Task<GuideDepartureDetailLookupResult> GetAssignedDepartureDetailAsync(
            string departureId,
            string staffProfileId,
            CancellationToken ct = default)
        {
            var exists = _assignments.Any(a => a.Item.DepartureId == departureId);
            if (!exists)
            {
                return Task.FromResult(new GuideDepartureDetailLookupResult(false, false, null));
            }

            var mine = _assignments.FirstOrDefault(a => a.Item.DepartureId == departureId && a.StaffId == staffProfileId).Item;
            if (mine is null)
            {
                return Task.FromResult(new GuideDepartureDetailLookupResult(true, false, null));
            }

            var detail = new GuideDepartureDetailDto(
                DepartureId: mine.DepartureId,
                DepartureCode: mine.DepartureCode,
                DepartureStatus: mine.DepartureStatus,
                StartDateUtc: mine.StartDateUtc,
                EndDateUtc: mine.EndDateUtc,
                MaxCapacity: mine.MaxCapacity,
                BookedCount: mine.BookedCount,
                TourId: mine.TourId,
                TourCode: mine.TourCode,
                TourName: mine.TourName,
                TourTypeName: mine.TourTypeName,
                ShortDescription: "Mo ta ngan",
                Description: "Mo ta chi tiet",
                DurationDays: mine.DurationDays,
                DurationNights: mine.DurationNights,
                DepartmentName: mine.DepartmentName,
                MyAssignment: new GuideMyAssignmentDto(
                    mine.AssignmentId, mine.GuideRole, mine.AssignmentStatus, mine.AssignedAtUtc, mine.AssignmentNote),
                CoGuides: [],
                DepartmentContacts: [],
                Itinerary: [],
                TourPlaces: [],
                OperationalNotes: []);

            return Task.FromResult(new GuideDepartureDetailLookupResult(true, true, detail));
        }

        public Task<GuideDeparturePassengersLookupResult> GetAssignedDeparturePassengersAsync(
            GuidePassengerQueryCriteria criteria,
            CancellationToken ct = default)
        {
            var exists = _assignments.Any(a => a.Item.DepartureId == criteria.DepartureId);
            if (!exists)
            {
                return Task.FromResult(new GuideDeparturePassengersLookupResult(false, false, null));
            }

            var mine = _assignments.FirstOrDefault(a => a.Item.DepartureId == criteria.DepartureId && a.StaffId == criteria.StaffProfileId).Item;
            if (mine is null)
            {
                return Task.FromResult(new GuideDeparturePassengersLookupResult(true, false, null));
            }

            var all = _passengersByDeparture.TryGetValue(criteria.DepartureId, out var list) ? list : [];
            var header = new GuideDeparturePassengersHeaderDto(
                mine.DepartureId, mine.DepartureCode, mine.TourName, mine.StartDateUtc, mine.EndDateUtc,
                all.Select(x => x.BookingCode).Distinct().Count(), all.Count);
            var paged = new PagedResult<GuidePassengerItemDto>(all, all.Count, criteria.Page, criteria.PageSize);

            return Task.FromResult(new GuideDeparturePassengersLookupResult(true, true, new GuideDeparturePassengersDto(header, paged)));
        }
    }
}
