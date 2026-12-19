using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.Admin;
using DPV_DESKTOP.ViewModels.Auth;
using DPV_DESKTOP.ViewModels.DepartmentHead;
using DPV_DESKTOP.ViewModels.Guide;

namespace DPV.Desktop.UnitTests;

public sealed class LiveDesktopViewModelsTests
{
    private static DesktopSessionState CreateSession(params string[] roles) =>
        new(
            AccessToken: "live-jwt",
            ExpiresAtUtc: DateTime.UtcNow.AddMinutes(15),
            User: new AuthenticatedUserApiDto(
                AccountId: "67a111111111111111111111",
                Username: "demo_user",
                Email: "demo@dpv.local",
                Roles: roles,
                Status: "HOAT_DONG",
                EmailVerified: true),
            SelectedRoleCode: roles.FirstOrDefault() ?? string.Empty,
            ApiBaseUrl: "http://localhost:5078");

    [Fact]
    public async Task LiveLoginViewModel_SingleSupportedRole_VerifiesWorkspaceClearsPasswordAndRaisesEvent()
    {
        var fakeAuth = new FakeAuthApiService(["TRUONG_BAN"]);
        var vm = new LiveLoginViewModel(fakeAuth)
        {
            Username = "demo_truongban",
            Password = "sample-password"
        };

        DesktopSessionState? openedSession = null;
        vm.WorkspaceReady += (_, s) => openedSession = s;

        await vm.LoginAsync();

        Assert.NotNull(openedSession);
        Assert.Equal("TRUONG_BAN", openedSession!.SelectedRoleCode);
        Assert.Equal(string.Empty, vm.Password);
        Assert.Equal("TRUONG_BAN", fakeAuth.LastVerifiedRole);
    }

    [Fact]
    public async Task LiveLoginViewModel_MultiRoleAccount_ShowsRoleSelectionAndOpensChosenRole()
    {
        var fakeAuth = new FakeAuthApiService(["ADMIN", "TRUONG_BAN", "HDV"]);
        var vm = new LiveLoginViewModel(fakeAuth)
        {
            Username = "multi_user",
            Password = "sample-password"
        };

        DesktopSessionState? openedSession = null;
        vm.WorkspaceReady += (_, s) => openedSession = s;

        await vm.LoginAsync();

        Assert.True(vm.IsRoleSelectionMode);
        Assert.Equal(3, vm.RoleOptions.Count);
        Assert.Null(openedSession);

        await vm.EnterRoleAsync("HDV");

        Assert.NotNull(openedSession);
        Assert.Equal("HDV", openedSession!.SelectedRoleCode);
    }

    [Fact]
    public async Task LiveAdminWorkspaceViewModel_LoadsDashboardAccountsAndUpdatesAccountStatus()
    {
        var fakeAdmin = new FakeAdminApiService();
        var vm = new LiveAdminWorkspaceViewModel(fakeAdmin, CreateSession("ADMIN"));

        await vm.InitializeAsync();
        Assert.NotNull(vm.Dashboard);
        Assert.Equal(6, vm.Dashboard!.Accounts.Total);

        await vm.SelectSectionAsync("ACCOUNTS");
        Assert.Single(vm.Accounts);
        await vm.LoadAccountDetailAsync(vm.Accounts[0].AccountId);
        Assert.NotNull(vm.SelectedAccountDetail);

        vm.StatusChangeReason = "Kiểm thử khóa tài khoản";
        await vm.ToggleSelectedAccountLockAsync();

        Assert.Equal("DA_KHOA", fakeAdmin.LastUpdatedStatus);
        Assert.Equal("SUCCESS", vm.BannerTone);
    }

    [Fact]
    public async Task LiveDepartmentHeadWorkspaceViewModel_ApprovesAndValidatesRejectionReason()
    {
        var fakeTb = new FakeDepartmentHeadApiService();
        var vm = new LiveDepartmentHeadWorkspaceViewModel(fakeTb, CreateSession("TRUONG_BAN"));

        await vm.InitializeAsync();
        Assert.Single(vm.AssignedDepartments);
        Assert.Equal(1, vm.Dashboard!.PendingReviewCount);

        await vm.OpenTourReviewAsync("tour-1");
        Assert.NotNull(vm.SelectedTourDetail);
        Assert.True(vm.CanApproveSelectedTour);

        // Short rejection reason must be blocked client-side before sending.
        vm.RequestChangesReason = "ngắn";
        await vm.RequestChangesSelectedTourAsync();
        Assert.Equal("WARNING", vm.BannerTone);
        Assert.Null(fakeTb.LastRejectReason);

        await vm.ApproveSelectedTourAsync();
        Assert.Equal("tour-1", fakeTb.LastApprovedTourId);
        Assert.Equal("SUCCESS", vm.BannerTone);
    }

    [Fact]
    public async Task LiveDepartmentHeadWorkspaceViewModel_HandlesUnassignedDepartmentScopeGracefully()
    {
        var fakeTb = new FakeDepartmentHeadApiService { SimulateScopeNotAssigned = true };
        var vm = new LiveDepartmentHeadWorkspaceViewModel(fakeTb, CreateSession("TRUONG_BAN"));

        await vm.InitializeAsync();

        Assert.True(vm.IsScopeNotAssigned);
        Assert.Equal("WARNING", vm.BannerTone);
        Assert.Contains("PHAN_CONG_BAN", vm.BannerMessage);
    }

    [Fact]
    public async Task LiveGuideWorkspaceViewModel_LoadsScheduleDetailAndMinimizedPassengers()
    {
        var fakeGuide = new FakeGuideApiService();
        var vm = new LiveGuideWorkspaceViewModel(fakeGuide, CreateSession("HDV"));

        await vm.InitializeAsync();
        Assert.True(vm.HasStaffProfile);
        Assert.Single(vm.Departures);

        await vm.LoadSelectedDepartureDataAsync(vm.Departures[0].DepartureId);
        Assert.NotNull(vm.DepartureDetail);
        Assert.Single(vm.Itinerary);
        Assert.Single(vm.Passengers);
        Assert.Equal("****5678", vm.Passengers[0].MaskedDocumentNumber);
    }

    [Fact]
    public void LiveWpfWindows_AllFourLiveWindows_InstantiateWithoutXamlErrors()
    {
        Exception? captured = null;
        var thread = new Thread(() =>
        {
            try
            {
                if (System.Windows.Application.Current is null)
                {
                    var app = new DPV_DESKTOP.App();
                    app.InitializeComponent();
                }

                var authWin = new DPV_DESKTOP.Views.Auth.LiveAuthWindow(new FakeAuthApiService(["ADMIN", "TRUONG_BAN", "HDV"]));
                Assert.NotNull(authWin.DataContext);

                var adminWin = new DPV_DESKTOP.Views.Admin.LiveAdminWindow(new FakeAdminApiService(), CreateSession("ADMIN"));
                Assert.NotNull(adminWin.DataContext);

                var tbWin = new DPV_DESKTOP.Views.DepartmentHead.LiveDepartmentHeadWindow(new FakeDepartmentHeadApiService(), CreateSession("TRUONG_BAN"));
                Assert.NotNull(tbWin.DataContext);

                var guideWin = new DPV_DESKTOP.Views.Guide.LiveGuideWindow(new FakeGuideApiService(), CreateSession("HDV"));
                Assert.NotNull(guideWin.DataContext);
            }
            catch (Exception ex)
            {
                captured = ex;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        Assert.Null(captured);
    }

    // ========================================================================
    // IN-MEMORY FAKE API SERVICES FOR UNIT TESTS
    // ========================================================================

    private sealed class FakeAuthApiService : IDesktopAuthApiService
    {
        private readonly IReadOnlyList<string> _roles;
        public string ApiBaseUrl { get; private set; } = "http://localhost:5078";
        public DesktopSessionState? CurrentSession { get; private set; }
        public string? LastVerifiedRole { get; private set; }

        public FakeAuthApiService(IReadOnlyList<string> roles) => _roles = roles;

        public void ConfigureApiBaseUrl(string baseUrl) => ApiBaseUrl = baseUrl;

        public Task<LoginApiResponse> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            var user = new AuthenticatedUserApiDto("acc-1", username, $"{username}@dpv.local", _roles, "HOAT_DONG", true);
            CurrentSession = new DesktopSessionState("jwt-1", DateTime.UtcNow.AddMinutes(15), user, _roles[0], ApiBaseUrl);
            return Task.FromResult(new LoginApiResponse("jwt-1", "Bearer", 900, user));
        }

        public Task<CurrentUserApiResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new CurrentUserApiResponse("acc-1", "demo", "demo@dpv.local", _roles, "HOAT_DONG", true, DateTime.UtcNow));

        public Task<RoleWorkspaceAccessApiResponse> VerifyWorkspaceAccessAsync(string roleCode, CancellationToken cancellationToken = default)
        {
            LastVerifiedRole = roleCode;
            return Task.FromResult(new RoleWorkspaceAccessApiResponse(roleCode, roleCode, "acc-1", "demo", _roles));
        }

        public void SetSelectedRole(string roleCode)
        {
            if (CurrentSession is not null) CurrentSession = CurrentSession with { SelectedRoleCode = roleCode };
        }

        public void SignOut() => CurrentSession = null;
    }

    private sealed class FakeAdminApiService : IAdminApiService
    {
        public string? LastUpdatedStatus { get; private set; }

        public Task<AdminDashboardSummaryApiResponse> GetDashboardAsync(int recentAuditLimit = 10, CancellationToken cancellationToken = default) =>
            Task.FromResult(new AdminDashboardSummaryApiResponse(
                DateTime.UtcNow,
                new AdminDashboardAccountMetricsApiDto(6, 5, 1, 0, [new AdminDashboardRoleBreakdownApiDto("ADMIN", "Quản trị viên", 1, 1)]),
                new AdminDashboardCatalogMetricsApiDto(2, 2, 6, 6, 1, 3, 5, 2),
                new AdminDashboardOperationMetricsApiDto(3, new() { ["CHO_DUYET"] = 1 }, 2, new(), 1, new()),
                4,
                Array.Empty<AdminAuditLogSummaryApiDto>()));

        public Task<PagedAccountsApiResponse> GetAccountsAsync(string? search, string? role, string? status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedAccountsApiResponse(
                [new AdminAccountSummaryApiDto("acc-2", "demo_hdv", "hdv@dpv.local", "HOAT_DONG", true, null, ["HDV"], false, null, null, DateTime.UtcNow, DateTime.UtcNow)],
                1, 1, 20, 1));

        public Task<AdminAccountDetailApiResponse> GetAccountDetailAsync(string accountId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new AdminAccountDetailApiResponse(
                accountId, "demo_hdv", "hdv@dpv.local", LastUpdatedStatus ?? "HOAT_DONG", true, null, 0, false, null, null, DateTime.UtcNow, DateTime.UtcNow,
                [new AdminAccountRoleApiDto("HDV", "Hướng dẫn viên", DateTime.UtcNow, null)], null, null));

        public Task<UpdateAccountStatusApiResponse> UpdateAccountStatusAsync(string accountId, string status, string? reason, CancellationToken cancellationToken = default)
        {
            LastUpdatedStatus = status;
            return Task.FromResult(new UpdateAccountStatusApiResponse(accountId, "demo_hdv", "HOAT_DONG", status, 0, null, DateTime.UtcNow, "aud-1", "Đã cập nhật trạng thái tài khoản."));
        }

        public Task<AdminRoleCatalogApiResponse> GetRolesAsync(bool includePermissions = true, CancellationToken cancellationToken = default) =>
            Task.FromResult(new AdminRoleCatalogApiResponse(Array.Empty<AdminRoleCatalogItemApiDto>()));

        public Task<AccountRoleAssignmentsApiResponse> GetAccountRolesAsync(string accountId, int historyLimit = 30, CancellationToken cancellationToken = default) =>
            Task.FromResult(new AccountRoleAssignmentsApiResponse(accountId, "demo_hdv", "hdv@dpv.local", "HOAT_DONG", Array.Empty<AccountActiveRoleItemApiDto>(), Array.Empty<AccountRoleHistoryItemApiDto>()));

        public Task<AssignAccountRoleApiResponse> AssignAccountRoleAsync(string accountId, string roleCode, string? reason = null, DateTime? endsAtUtc = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(new AssignAccountRoleApiResponse("asg-1", accountId, "demo_hdv", roleCode, roleCode, false, DateTime.UtcNow, null, "his-1", "aud-2", [roleCode], "OK"));

        public Task<RevokeAccountRoleApiResponse> RevokeAccountRoleAsync(string accountId, string roleCode, string? reason = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(new RevokeAccountRoleApiResponse(accountId, "demo_hdv", roleCode, roleCode, DateTime.UtcNow, "his-2", "aud-3", Array.Empty<string>(), "OK"));

        public Task<PagedAuditLogsApiResponse> GetAuditLogsAsync(string? action, string? resourceType, string? result, string? search, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedAuditLogsApiResponse(Array.Empty<AdminAuditLogSummaryApiDto>(), 0, 1, 20, 1));

        public Task<AdminAuditLogDetailApiResponse> GetAuditLogDetailAsync(string auditLogId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new AdminAuditLogDetailApiResponse(auditLogId, "acc-1", "demo_admin", "admin@dpv.local", "LOCK_ACCOUNT", "TAI_KHOAN", "acc-2", "TAI_KHOAN", "acc-2", "THANH_CONG", null, null, DateTime.UtcNow, null, null));

        public Task<AdminSelfProfileApiResponse> GetMyProfileAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new AdminSelfProfileApiResponse(
                new AdminSelfAccountApiDto("acc-1", "demo_admin", "admin@dpv.local", "HOAT_DONG", true, "0901234567", 0, DateTime.UtcNow, DateTime.UtcNow, DateTime.UtcNow),
                Array.Empty<AdminAccountRoleApiDto>(),
                null,
                new PrivilegedProvisioningPolicyApiDto(["KHACH_HANG"], "CLI", false, "dotnet run -- --seed-admin", 1, Array.Empty<InternalRoleCountApiDto>())));

        public Task<UpdateAdminSelfProfileApiResponse> UpdateMyProfileAsync(UpdateAdminSelfProfileApiRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new UpdateAdminSelfProfileApiResponse(GetMyProfileAsync().Result, "aud-4", "OK"));

        public Task<PagedAdminCatalogApiResponse> GetCatalogAsync(string catalogType, string? search = null, string? status = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedAdminCatalogApiResponse(catalogType, "BAN", Array.Empty<AdminCatalogItemApiDto>(), 0, 1, 20, 1));
    }

    private sealed class FakeDepartmentHeadApiService : IDepartmentHeadApiService
    {
        public bool SimulateScopeNotAssigned { get; set; }
        public string? LastApprovedTourId { get; private set; }
        public string? LastRejectReason { get; private set; }

        public Task<DepartmentHeadDashboardApiResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
        {
            if (SimulateScopeNotAssigned)
            {
                throw new DesktopApiException(403, "DEPARTMENT_SCOPE_NOT_ASSIGNED", "Chưa được phân công phòng ban.");
            }

            return Task.FromResult(new DepartmentHeadDashboardApiResponse(
                [new AssignedDepartmentApiDto("ban-1", "BAN_ND", "Ban Nội Địa")],
                new Dictionary<string, long> { ["CHO_DUYET"] = 1 },
                1,
                [new TourReviewSummaryApiDto("tour-1", "TOUR-HL01", "Vịnh Hạ Long 3N2Đ", "ban-1", "Ban Nội Địa", "Tham quan", 3, 2, 3500000m, "QL Tổng", DateTime.UtcNow, "CHO_DUYET", 1)],
                Array.Empty<DepartmentDepartureSummaryApiDto>(),
                10,
                25));
        }

        public Task<PagedDepartmentToursApiResponse> GetReviewQueueAsync(string? search = null, string? departmentId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedDepartmentToursApiResponse(Array.Empty<TourReviewSummaryApiDto>(), 0, 1, 20, 1));

        public Task<TourReviewDetailApiResponse> GetTourDetailAsync(string tourId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new TourReviewDetailApiResponse(
                tourId, "TOUR-HL01", "Vịnh Hạ Long 3N2Đ", "Mô tả ngắn", "Mô tả chi tiết", 3, 2, 3500000m, null, null, 2, 25,
                "ban-1", "Ban Nội Địa", "lt-1", "Tham quan", "CHO_DUYET", "st-1", "QL Tổng", DateTime.UtcNow,
                new TourLastReviewApiDto(null, null, null),
                Array.Empty<TourPlaceDetailApiDto>(),
                Array.Empty<TourDepartureBriefApiDto>(),
                Array.Empty<TourReviewHistoryItemApiDto>(),
                ["APPROVE", "REQUEST_CHANGES"]));

        public Task<TourReviewActionApiResponse> ApproveTourAsync(string tourId, CancellationToken cancellationToken = default)
        {
            LastApprovedTourId = tourId;
            return Task.FromResult(new TourReviewActionApiResponse(tourId, "TOUR-HL01", "CHO_DUYET", "DA_DUYET", "Trưởng ban", DateTime.UtcNow, null, "aud-tb-1", "Đã duyệt tour."));
        }

        public Task<TourReviewActionApiResponse> RequestTourChangesAsync(string tourId, string reason, CancellationToken cancellationToken = default)
        {
            LastRejectReason = reason;
            return Task.FromResult(new TourReviewActionApiResponse(tourId, "TOUR-HL01", "CHO_DUYET", "TU_CHOI", "Trưởng ban", DateTime.UtcNow, reason, "aud-tb-2", "Đã gửi yêu cầu chỉnh sửa."));
        }

        public Task<PagedDepartmentToursApiResponse> GetDepartmentToursAsync(string? status = null, string? search = null, string? departmentId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedDepartmentToursApiResponse(Array.Empty<TourReviewSummaryApiDto>(), 0, 1, 20, 1));

        public Task<PagedDepartmentDeparturesApiResponse> GetDeparturesAsync(string? status = null, string? tourId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedDepartmentDeparturesApiResponse(Array.Empty<DepartmentDepartureSummaryApiDto>(), 0, 1, 20, 1));
    }

    private sealed class FakeGuideApiService : IGuideApiService
    {
        public Task<PagedGuideDeparturesApiResponse> GetMyDeparturesAsync(string? scope = "ACTIVE_UPCOMING", string? departureStatus = null, string? guideRole = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedGuideDeparturesApiResponse(
                true,
                new GuideStaffProfileApiDto("st-hdv-1", "NS-HDV01", "Nguyễn Tuấn Anh", "DANG_LAM_VIEC"),
                [new GuideAssignedDepartureItemApiDto("dep-1", "DEP-HL01", "tour-1", "TOUR-HL01", "Hạ Long 3N2Đ", "Tham quan", "Ban Nội Địa", 3, 2, DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(5), "MO_DANG_KY", 25, 12, "asg-1", "HDV_CHINH", "DA_XAC_NHAN", DateTime.UtcNow, null)],
                1, 1, 20, 1));

        public Task<GuideDepartureDetailApiResponse> GetDepartureDetailAsync(string departureId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new GuideDepartureDetailApiResponse(
                departureId, "DEP-HL01", "MO_DANG_KY", DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(5), 25, 12,
                "tour-1", "TOUR-HL01", "Hạ Long 3N2Đ", "Tham quan", "Ngắn", "Chi tiết", 3, 2, "Ban Nội Địa",
                new GuideMyAssignmentApiDto("asg-1", "HDV_CHINH", "DA_XAC_NHAN", DateTime.UtcNow, null),
                Array.Empty<GuideCoGuideApiDto>(),
                Array.Empty<GuideDepartmentContactApiDto>(),
                [new GuideItineraryItemApiDto("it-1", 1, 1, "Đón khách tại cảng", null, "08:00", "10:00", "Cảng Tuần Châu", null, "Quảng Ninh")],
                Array.Empty<GuideTourPlaceApiDto>(),
                Array.Empty<GuideOperationalNoteApiDto>()));

        public Task<PagedGuidePassengersApiResponse> GetDeparturePassengersAsync(string departureId, string? search = null, string? passengerType = null, int page = 1, int pageSize = 25, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedGuidePassengersApiResponse(
                new GuideDeparturePassengersHeaderApiDto(departureId, "DEP-HL01", "Hạ Long 3N2Đ", DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(5), 1, 1),
                [new GuidePassengerItemApiDto("pax-1", "BK-001", "Nguyễn Văn A", "NGUOI_LON", "NAM", "Việt Nam", true, "0912345678", "****5678", "Ăn chay")],
                1, 1, 25, 1));
    }
}
