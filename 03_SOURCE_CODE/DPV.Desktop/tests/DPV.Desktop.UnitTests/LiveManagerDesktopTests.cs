using System.Net;
using System.Net.Http;
using System.Text;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.Auth;
using DPV_DESKTOP.ViewModels.Manager;
using DPV_DESKTOP.Views.Manager;

namespace DPV.Desktop.UnitTests;

public sealed class LiveManagerDesktopTests
{
    private static DesktopSessionState CreateManagerSession(params string[] roles) =>
        new(
            AccessToken: "manager-jwt",
            ExpiresAtUtc: DateTime.UtcNow.AddMinutes(30),
            User: new AuthenticatedUserApiDto(
                AccountId: "67a222222222222222222222",
                Username: "demo_quanly",
                Email: "manager@dpv.local",
                Roles: roles.Length == 0 ? ["QUAN_LY_TONG"] : roles,
                Status: "HOAT_DONG",
                EmailVerified: true),
            SelectedRoleCode: "QUAN_LY_TONG",
            ApiBaseUrl: "http://localhost:5078");

    [Fact]
    public async Task LiveLoginViewModel_SingleManagerRole_IsSupportedAndOpensWorkspace()
    {
        var fakeAuth = new FakeManagerAuthApiService(["QUAN_LY_TONG"]);
        var vm = new LiveLoginViewModel(fakeAuth)
        {
            Username = "demo_quanly",
            Password = "sample-password"
        };

        DesktopSessionState? opened = null;
        vm.WorkspaceReady += (_, s) => opened = s;

        await vm.LoginAsync();

        Assert.True(LiveLoginViewModel.IsDesktopWorkspaceSupported("QUAN_LY_TONG"));
        Assert.NotNull(opened);
        Assert.Equal("QUAN_LY_TONG", opened!.SelectedRoleCode);
        Assert.Equal("QUAN_LY_TONG", fakeAuth.LastVerifiedRole);
        Assert.Equal(string.Empty, vm.Password);
    }

    [Fact]
    public async Task ManagerApiService_UsesPutForUpdateDepartmentTourAndItinerary()
    {
        var methods = new List<(HttpMethod Method, string Path)>();
        var handler = new StubHttpMessageHandler(req =>
        {
            methods.Add((req.Method, req.RequestUri!.AbsolutePath));
            var path = req.RequestUri.AbsolutePath;

            if (path.EndsWith("/departments/ban-1", StringComparison.Ordinal))
            {
                return JsonResponse(HttpStatusCode.OK, """
                {
                  "departmentId": "ban-1",
                  "code": "BAN_ND",
                  "name": "Ban Nội Địa Cập Nhật",
                  "description": null,
                  "domainArea": "Miền Trung",
                  "status": "HOAT_DONG",
                  "createdAtUtc": "2026-12-01T00:00:00Z",
                  "tourCount": 2,
                  "activeStaffCount": 1,
                  "leaderName": "Trưởng ban A"
                }
                """);
            }

            if (path.EndsWith("/tours/tour-1", StringComparison.Ordinal))
            {
                return JsonResponse(HttpStatusCode.OK, """
                {
                  "tourId": "tour-1",
                  "code": "TOUR-DN1",
                  "name": "Đà Nẵng Mới",
                  "shortDescription": null,
                  "description": null,
                  "days": 3,
                  "nights": 2,
                  "adultPrice": 3200000,
                  "childPrice": null,
                  "infantPrice": null,
                  "minGuests": 1,
                  "maxGuests": 20,
                  "departmentId": "ban-1",
                  "departmentName": "Ban Nội Địa",
                  "tourTypeId": "lt-1",
                  "tourTypeName": "Tham quan",
                  "status": "NHAP",
                  "createdByStaffId": "st-1",
                  "createdByName": "Quản lý",
                  "createdAtUtc": "2026-12-01T00:00:00Z",
                  "reviewerName": null,
                  "reviewedAtUtc": null,
                  "rejectionReason": null,
                  "places": [],
                  "departures": [],
                  "history": [],
                  "allowedActions": ["EDIT", "SUBMIT_FOR_REVIEW"],
                  "coverImageUrl": "/uploads/tours/sample.jpg",
                  "images": []
                }
                """);
            }

            if (path.EndsWith("/departures/dep-1/itinerary", StringComparison.Ordinal))
            {
                return JsonResponse(HttpStatusCode.OK, """
                {
                  "departureId": "dep-1",
                  "code": "DEP-01",
                  "tourId": "tour-1",
                  "tourCode": "TOUR-DN1",
                  "tourName": "Đà Nẵng Mới",
                  "departmentId": "ban-1",
                  "departmentName": "Ban Nội Địa",
                  "startDateUtc": "2026-12-20T00:00:00Z",
                  "endDateUtc": "2026-12-22T00:00:00Z",
                  "maxCapacity": 20,
                  "bookedSeats": 0,
                  "availableSeats": 20,
                  "adultPrice": 3200000,
                  "childPrice": null,
                  "infantPrice": null,
                  "status": "MO_DANG_KY",
                  "createdAtUtc": "2026-12-01T00:00:00Z",
                  "itinerary": [],
                  "guideAssignments": [],
                  "allowedTransitions": ["DA_DAY", "DONG_DANG_KY"],
                  "canEdit": true
                }
                """);
            }

            return JsonResponse(HttpStatusCode.NotFound, "{}");
        });

        using var httpClient = new HttpClient(handler);
        using var apiClient = new DesktopApiClient(httpClient, "http://localhost:5078");
        apiClient.SetAccessToken("manager-jwt");
        var service = new ManagerApiService(apiClient);

        await service.UpdateDepartmentAsync("ban-1", new UpdateManagerDepartmentApiRequest("Ban Nội Địa Cập Nhật", null, "Miền Trung"));
        await service.UpdateTourAsync("tour-1", new UpdateManagerTourApiRequest("Đà Nẵng Mới", null, null, 3, 2, 3200000m, null, null, 1, 20, "lt-1", "ban-1", "/uploads/tours/sample.jpg", [], []));
        await service.SaveDepartureItineraryAsync("dep-1", new SaveDepartureItineraryApiRequest([new ManagerItineraryItemApiRequest(1, "Đón khách", null, null, "08:00", "09:00", 1)]));

        Assert.Equal(3, methods.Count);
        Assert.All(methods, m => Assert.Equal(HttpMethod.Put, m.Method));
        Assert.Equal("/api/v1/manager/departments/ban-1", methods[0].Path);
        Assert.Equal("/api/v1/manager/tours/tour-1", methods[1].Path);
        Assert.Equal("/api/v1/manager/departures/dep-1/itinerary", methods[2].Path);
    }

    [Fact]
    public async Task LiveManagerWorkspaceViewModel_CoversDashboardDepartmentsToursUploadAndDepartures()
    {
        var fakeApi = new FakeManagerApiService();
        var vm = new LiveManagerWorkspaceViewModel(fakeApi, CreateManagerSession());

        await vm.InitializeAsync();
        Assert.NotNull(vm.Dashboard);
        Assert.Equal(1, vm.Dashboard!.TotalDepartments);
        Assert.Single(vm.LookupDepartments);

        // MGR-01: Departments
        await vm.SelectSectionAsync("DEPARTMENTS");
        Assert.Single(vm.Departments);
        vm.NewDeptCode = "BAN_MT";
        vm.NewDeptName = "Ban Miền Trung";
        await vm.CreateDepartmentAsync();
        Assert.Equal("BAN_MT", fakeApi.LastCreatedDeptCode);
        Assert.Equal("SUCCESS", vm.BannerTone);

        // MGR-02: Tours + upload cover image
        await vm.SelectSectionAsync("TOURS");
        Assert.Single(vm.Tours);
        await vm.UploadTourCoverImageAsync("C:\\temp\\cover.png");
        Assert.Equal("/uploads/tours/tour-uploaded.png", vm.TourCoverImageUrlInput);

        vm.TourCodeInput = "TOUR-NEW-01";
        vm.TourNameInput = "Hội An 2N1Đ";
        await vm.SaveTourFormAsync();
        Assert.Equal("TOUR-NEW-01", fakeApi.LastCreatedTourCode);
        Assert.Equal("/uploads/tours/tour-uploaded.png", fakeApi.LastCreatedTourCoverUrl);

        await vm.RunTourTransitionAsync("submit");
        Assert.Equal("submit", fakeApi.LastTourAction);

        // MGR-03: Departures
        await vm.SelectSectionAsync("DEPARTURES");
        Assert.Single(vm.Departures);
        vm.AddItineraryRowCommand.Execute(null);
        await vm.SaveItineraryAsync();
        Assert.Equal(1, fakeApi.LastSavedItineraryCount);

        await vm.AssignGuideAsync();
        Assert.Equal("st-hdv-1", fakeApi.LastAssignedGuideStaffId);
    }

    [Fact]
    public async Task LiveManagerWorkspaceViewModel_Handles401And403Properly()
    {
        var unauthorizedApi = new FakeManagerApiService { SimulatedStatusCode = 401 };
        var vm401 = new LiveManagerWorkspaceViewModel(unauthorizedApi, CreateManagerSession());
        string? expiredMessage = null;
        vm401.SessionExpired += (_, msg) => expiredMessage = msg;

        await vm401.LoadDashboardAsync();
        Assert.NotNull(expiredMessage);

        var forbiddenApi = new FakeManagerApiService { SimulatedStatusCode = 403 };
        var vm403 = new LiveManagerWorkspaceViewModel(forbiddenApi, CreateManagerSession());
        await vm403.LoadDashboardAsync();
        Assert.Equal("WARNING", vm403.BannerTone);
    }

    [Fact]
    public void LiveManagerWindow_InstantiatesWithoutXamlErrors()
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

                var win = new LiveManagerWindow(new FakeManagerApiService(), CreateManagerSession());
                Assert.NotNull(win.DataContext);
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

    private static HttpResponseMessage JsonResponse(HttpStatusCode code, string json) =>
        new(code) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) => _responder = responder;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_responder(request));
    }

    private sealed class FakeManagerAuthApiService : IDesktopAuthApiService
    {
        private readonly IReadOnlyList<string> _roles;
        public string ApiBaseUrl { get; private set; } = "http://localhost:5078";
        public DesktopSessionState? CurrentSession { get; private set; }
        public string? LastVerifiedRole { get; private set; }

        public FakeManagerAuthApiService(IReadOnlyList<string> roles) => _roles = roles;
        public void ConfigureApiBaseUrl(string baseUrl) => ApiBaseUrl = baseUrl;

        public Task<LoginApiResponse> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            var user = new AuthenticatedUserApiDto("acc-mgr", username, "manager@dpv.local", _roles, "HOAT_DONG", true);
            CurrentSession = new DesktopSessionState("jwt-mgr", DateTime.UtcNow.AddMinutes(30), user, _roles[0], ApiBaseUrl);
            return Task.FromResult(new LoginApiResponse("jwt-mgr", "Bearer", 1800, user));
        }

        public Task<CurrentUserApiResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new CurrentUserApiResponse("acc-mgr", "demo_quanly", "manager@dpv.local", _roles, "HOAT_DONG", true, DateTime.UtcNow));

        public Task<RoleWorkspaceAccessApiResponse> VerifyWorkspaceAccessAsync(string roleCode, CancellationToken cancellationToken = default)
        {
            LastVerifiedRole = roleCode;
            return Task.FromResult(new RoleWorkspaceAccessApiResponse(roleCode, roleCode, "acc-mgr", "demo_quanly", _roles));
        }

        public void SetSelectedRole(string roleCode)
        {
            if (CurrentSession is not null) CurrentSession = CurrentSession with { SelectedRoleCode = roleCode };
        }

        public void SignOut() => CurrentSession = null;
    }

    private sealed class FakeManagerApiService : IManagerApiService
    {
        public int? SimulatedStatusCode { get; set; }
        public string? LastCreatedDeptCode { get; private set; }
        public string? LastCreatedTourCode { get; private set; }
        public string? LastCreatedTourCoverUrl { get; private set; }
        public string? LastTourAction { get; private set; }
        public int LastSavedItineraryCount { get; private set; }
        public string? LastAssignedGuideStaffId { get; private set; }

        private void ThrowIfSimulated()
        {
            if (SimulatedStatusCode.HasValue)
            {
                throw new DesktopApiException(SimulatedStatusCode.Value, $"HTTP_{SimulatedStatusCode.Value}", "Simulated error");
            }
        }

        private static readonly ManagerDepartmentSummaryApiDto SampleDept =
            new("ban-1", "BAN_ND", "Ban Nội Địa", "Mô tả", "Miền Bắc", "HOAT_DONG", DateTime.UtcNow, 1, 2, "Trưởng ban A");

        private static readonly ManagerTourSummaryApiDto SampleTour =
            new("tour-1", "TOUR-HL01", "Hạ Long 3N2Đ", "ban-1", "Ban Nội Địa", "lt-1", "Tham quan", 3, 2, 3500000m, "NHAP", "QL Tổng", DateTime.UtcNow, 1, null);

        private static readonly ManagerDepartureSummaryApiDto SampleDeparture =
            new("dep-1", "DEP-HL01", "tour-1", "TOUR-HL01", "Hạ Long 3N2Đ", "ban-1", "Ban Nội Địa", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(7), 20, 4, 16, 3500000m, 2500000m, null, "MO_DANG_KY", DateTime.UtcNow, 0);

        public Task<ManagerDashboardApiResponse> GetDashboardAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfSimulated();
            return Task.FromResult(new ManagerDashboardApiResponse(1, 1, new Dictionary<string, long> { ["NHAP"] = 1 }, 1, 1, 4, 20, [SampleTour], [SampleDeparture], "QL Tổng", true));
        }

        public Task<ManagerLookupsApiResponse> GetLookupsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerLookupsApiResponse(
                [new ManagerLookupOptionApiDto("ban-1", "BAN_ND", "Ban Nội Địa", null)],
                [new ManagerLookupOptionApiDto("lt-1", "TQ", "Tham quan", null)],
                [new ManagerPlaceLookupApiDto("pl-1", "Vịnh Hạ Long", "Quảng Ninh")],
                [new ManagerStaffLookupApiDto("st-tb-1", "TB-01", "Trưởng ban A", ["TRUONG_BAN"])],
                [new ManagerStaffLookupApiDto("st-hdv-1", "HDV-01", "Nguyễn HDV", ["HDV"])]));

        public Task<PagedManagerDepartmentsApiResponse> GetDepartmentsAsync(string? search = null, string? status = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedManagerDepartmentsApiResponse([SampleDept], 1, 1, 20, 1));

        public Task<ManagerDepartmentDetailApiResponse> GetDepartmentDetailAsync(string departmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDepartmentDetailApiResponse(departmentId, "BAN_ND", "Ban Nội Địa", "Mô tả", "Miền Bắc", "HOAT_DONG", DateTime.UtcNow, 1, []));

        public Task<ManagerDepartmentSummaryApiDto> CreateDepartmentAsync(CreateManagerDepartmentApiRequest request, CancellationToken cancellationToken = default)
        {
            LastCreatedDeptCode = request.Code;
            return Task.FromResult(SampleDept with { DepartmentId = "ban-new", Code = request.Code, Name = request.Name });
        }

        public Task<ManagerDepartmentSummaryApiDto> UpdateDepartmentAsync(string departmentId, UpdateManagerDepartmentApiRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleDept with { Name = request.Name });

        public Task<ManagerDepartmentSummaryApiDto> UpdateDepartmentStatusAsync(string departmentId, string status, CancellationToken cancellationToken = default) =>
            Task.FromResult(SampleDept with { Status = status });

        public Task<ManagerDepartmentAssignmentApiDto> AssignDepartmentStaffAsync(string departmentId, AssignDepartmentStaffApiRequest request, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDepartmentAssignmentApiDto("asg-1", request.StaffProfileId, "TB-01", "Trưởng ban A", request.Position, DateTime.UtcNow, null, "DANG_PHAN_CONG", request.Note));

        public Task<ManagerDepartmentAssignmentApiDto> EndDepartmentAssignmentAsync(string departmentId, string assignmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDepartmentAssignmentApiDto(assignmentId, "st-tb-1", "TB-01", "Trưởng ban A", "TRUONG_BAN", DateTime.UtcNow.AddDays(-10), DateTime.UtcNow, "DA_KET_THUC", null));

        public Task<PagedManagerToursApiResponse> GetToursAsync(string? status = null, string? departmentId = null, string? tourTypeId = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedManagerToursApiResponse([SampleTour], 1, 1, 20, 1));

        public Task<ManagerTourDetailApiResponse> GetTourDetailAsync(string tourId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerTourDetailApiResponse(
                tourId, "TOUR-HL01", "Hạ Long 3N2Đ", null, null, 3, 2, 3500000m, null, null, 1, 20,
                "ban-1", "Ban Nội Địa", "lt-1", "Tham quan", "NHAP", "st-1", "QL Tổng", DateTime.UtcNow,
                null, null, null, [], [], [], ["EDIT", "SUBMIT_FOR_REVIEW"], null, []));

        public Task<ManagerTourDetailApiResponse> CreateTourAsync(CreateManagerTourApiRequest request, CancellationToken cancellationToken = default)
        {
            LastCreatedTourCode = request.Code;
            LastCreatedTourCoverUrl = request.CoverImageUrl;
            return GetTourDetailAsync("tour-new");
        }

        public Task<ManagerTourDetailApiResponse> UpdateTourAsync(string tourId, UpdateManagerTourApiRequest request, CancellationToken cancellationToken = default) =>
            GetTourDetailAsync(tourId);

        public Task<ManagerTourActionApiResponse> TriggerTourActionAsync(string tourId, string action, CancellationToken cancellationToken = default)
        {
            LastTourAction = action;
            return Task.FromResult(new ManagerTourActionApiResponse(tourId, "TOUR-HL01", "NHAP", "CHO_DUYET", DateTime.UtcNow, "Đã gửi Trưởng ban duyệt."));
        }

        public Task<UploadedTourMediaApiResponse> UploadTourImageAsync(string filePath, CancellationToken cancellationToken = default) =>
            Task.FromResult(new UploadedTourMediaApiResponse("/uploads/tours/tour-uploaded.png", "tour-uploaded.png", "image/png", 1024));

        public Task<PagedManagerDeparturesApiResponse> GetDeparturesAsync(string? tourId = null, string? status = null, DateTime? fromDate = null, DateTime? toDate = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedManagerDeparturesApiResponse([SampleDeparture], 1, 1, 20, 1));

        public Task<ManagerDepartureDetailApiResponse> GetDepartureDetailAsync(string departureId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDepartureDetailApiResponse(
                departureId, "DEP-HL01", "tour-1", "TOUR-HL01", "Hạ Long 3N2Đ", "ban-1", "Ban Nội Địa",
                DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(7), 20, 4, 16, 3500000m, 2500000m, null,
                "MO_DANG_KY", DateTime.UtcNow, [], [], ["DA_DAY", "DONG_DANG_KY"], true));

        public Task<ManagerDepartureDetailApiResponse> CreateDepartureAsync(CreateManagerDepartureApiRequest request, CancellationToken cancellationToken = default) =>
            GetDepartureDetailAsync("dep-new");

        public Task<ManagerDepartureDetailApiResponse> UpdateDepartureAsync(string departureId, UpdateManagerDepartureApiRequest request, CancellationToken cancellationToken = default) =>
            GetDepartureDetailAsync(departureId);

        public Task<ManagerDepartureDetailApiResponse> UpdateDepartureStatusAsync(string departureId, string status, CancellationToken cancellationToken = default) =>
            GetDepartureDetailAsync(departureId);

        public Task<ManagerDepartureDetailApiResponse> SaveDepartureItineraryAsync(string departureId, SaveDepartureItineraryApiRequest request, CancellationToken cancellationToken = default)
        {
            LastSavedItineraryCount = request.Items.Count;
            return GetDepartureDetailAsync(departureId);
        }

        public Task<ManagerDepartureGuideAssignmentApiDto> AssignDepartureGuideAsync(string departureId, AssignDepartureGuideApiRequest request, CancellationToken cancellationToken = default)
        {
            LastAssignedGuideStaffId = request.StaffProfileId;
            return Task.FromResult(new ManagerDepartureGuideAssignmentApiDto("gasg-1", request.StaffProfileId, "HDV-01", "Nguyễn HDV", request.Role, DateTime.UtcNow, "DA_PHAN_CONG", request.Note));
        }

        public Task<ManagerDepartureGuideAssignmentApiDto> CancelDepartureGuideAsync(string departureId, string assignmentId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ManagerDepartureGuideAssignmentApiDto(assignmentId, "st-hdv-1", "HDV-01", "Nguyễn HDV", "HDV_CHINH", DateTime.UtcNow, "DA_HUY", null));
    }
}
