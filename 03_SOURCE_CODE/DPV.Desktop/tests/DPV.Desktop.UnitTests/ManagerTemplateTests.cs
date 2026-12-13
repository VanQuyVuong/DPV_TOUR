using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;
using DPV_DESKTOP.ViewModels.Manager;
using DPV_DESKTOP.Views.Manager;
using DPV_DESKTOP.Views.Manager.CustomTourRequests;
using DPV_DESKTOP.Views.Manager.Dashboard;
using DPV_DESKTOP.Views.Manager.Departures;
using DPV_DESKTOP.Views.Manager.GuideAssignment;
using DPV_DESKTOP.Views.Manager.Incidents;
using DPV_DESKTOP.Views.Manager.Tours;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace DPV.Desktop.UnitTests;

public sealed class ManagerTemplateTests
{
    [Fact]
    public void ManagerMainViewModel_Initializes_On_Dashboard_With_Three_Navigation_Groups()
    {
        var vm = new ManagerMainViewModel();

        Assert.Equal(ManagerRouteKey.Dashboard, vm.CurrentRoute);
        Assert.IsType<ManagerTongQuanViewModel>(vm.CurrentViewModel);
        Assert.Equal(3, vm.NavigationGroups.Count);
        Assert.False(vm.IsSidebarCollapsed);
        Assert.False(vm.CanGoBack);
    }

    [Fact]
    public void ManagerMainViewModel_Can_Navigate_All_11_Routes_And_GoBack_Cleanly()
    {
        var vm = new ManagerMainViewModel();

        vm.ToggleSidebarCommand.Execute(null);
        Assert.True(vm.IsSidebarCollapsed);

        vm.NavigateTo(ManagerRouteKey.TourManagement);
        Assert.IsType<ManagerQuanLyTourViewModel>(vm.CurrentViewModel);
        Assert.True(vm.CanGoBack);

        vm.NavigateTo(ManagerRouteKey.CreateTour);
        Assert.IsType<ManagerTaoTourViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.TourDetail, "TOUR-DN-3N4D");
        Assert.IsType<ManagerChiTietTourViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.DepartureManagement);
        Assert.IsType<ManagerQuanLyDotKhoiHanhViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.CreateDeparture, "DPV-TOUR-01");
        Assert.IsType<ManagerTaoDotKhoiHanhViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.DepartureDetail, "DPV-DEP-2026-HL01");
        Assert.IsType<ManagerChiTietDotKhoiHanhViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.GuideAssignment, "DPV-DEP-2026-SP04");
        Assert.IsType<ManagerPhanCongHDVViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.CustomTourRequests);
        Assert.IsType<ManagerQuanLyYeuCauTourRiengViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.CustomTourRequestDetail, "REQ-2026-089");
        Assert.IsType<ManagerChiTietYeuCauTourRiengViewModel>(vm.CurrentViewModel);

        vm.NavigateTo(ManagerRouteKey.IncidentManagement, "DPV-DEP-2026-HL01");
        Assert.IsType<ManagerXuLySuCoViewModel>(vm.CurrentViewModel);

        vm.GoBackCommand.Execute(null);
        Assert.Equal(ManagerRouteKey.CustomTourRequestDetail, vm.CurrentRoute);
    }

    [Fact]
    public void CreateTour_Validates_Saves_Draft_And_Submits_For_Admin_Approval()
    {
        var data = new ManagerDemoDataService();
        var notifications = new NotificationService();
        var dialogs = new DialogService();
        ManagerRouteKey? lastRoute = null;
        object? lastParam = null;

        var vm = new ManagerTaoTourViewModel(
            data,
            notifications,
            dialogs,
            (route, param) => { lastRoute = route; lastParam = param; },
            () => { });

        // Empty name triggers validation error
        vm.TourName = string.Empty;
        vm.SaveDraftCommand.Execute(null);
        Assert.False(string.IsNullOrWhiteSpace(vm.ValidationError));

        // Fill sample Da Nang & save draft
        vm.FillSampleDaNangCommand.Execute(null);
        vm.TourCode = "TOUR-TEST-01";
        vm.SaveDraftCommand.Execute(null);

        var saved = data.GetTourByCode("TOUR-TEST-01");
        Assert.NotNull(saved);
        Assert.Equal("NHAP", saved.StatusCode);
        Assert.Equal(ManagerRouteKey.TourDetail, lastRoute);
        Assert.Equal("TOUR-TEST-01", lastParam);

        // Create another tour and submit for ADMIN approval via confirmation dialog
        vm.TourCode = "TOUR-TEST-02";
        vm.SubmitForApprovalCommand.Execute(null);
        Assert.NotNull(dialogs.CurrentDialog?.OnPrimaryAction);
        dialogs.CurrentDialog!.OnPrimaryAction!.Invoke();

        var submitted = data.GetTourByCode("TOUR-TEST-02");
        Assert.NotNull(submitted);
        Assert.Equal("CHO_DUYET", submitted.StatusCode);
    }

    [Fact]
    public void CreateDeparture_Calculates_Financial_Projection_And_Adds_To_Service()
    {
        var data = new ManagerDemoDataService();
        var notifications = new NotificationService();
        var dialogs = new DialogService();
        ManagerRouteKey? lastRoute = null;
        object? lastParam = null;

        var vm = new ManagerTaoDotKhoiHanhViewModel(
            data,
            notifications,
            dialogs,
            (route, param) => { lastRoute = route; lastParam = param; },
            () => { },
            preselectedTourCode: "DPV-TOUR-01");

        vm.DepartureCode = "DPV-DEP-TEST-99";
        vm.MaxCapacityText = "20";
        vm.MinCapacityText = "10";
        vm.AdultPriceText = "5000000";
        vm.EstimatedCostText = "70000000";

        Assert.Equal(100_000_000m, vm.ProjectedMaxRevenue);
        Assert.Equal(30_000_000m, vm.ProjectedGrossProfit);
        Assert.Equal(30.0, vm.ProjectedMarginPercent);

        vm.PublishDepartureCommand.Execute(null);

        var created = data.GetDepartureByCode("DPV-DEP-TEST-99");
        Assert.NotNull(created);
        Assert.Equal("MO_DANG_KY", created.StatusCode);
        Assert.Equal(ManagerRouteKey.DepartureDetail, lastRoute);
        Assert.Equal("DPV-DEP-TEST-99", lastParam);
    }

    [Fact]
    public void GuideAssignment_Enforces_Conflict_Rule_And_Assigns_Primary_And_Assistant()
    {
        var data = new ManagerDemoDataService();
        var notifications = new NotificationService();
        var dialogs = new DialogService();

        var vm = new ManagerPhanCongHDVViewModel(
            data,
            notifications,
            dialogs,
            (_, _) => { },
            preselectedDepartureCode: "DPV-DEP-2026-SP04");

        Assert.Equal("DPV-DEP-2026-SP04", vm.SelectedDeparture?.Code);
        Assert.True(vm.SelectedDeparture!.NeedsPrimaryGuide);

        // Conflicted guide HDV-1102 cannot be assigned
        var conflictedGuide = data.GetGuideCandidates().Single(g => g.Code == "HDV-1102");
        Assert.False(conflictedGuide.CanAssign);
        Assert.False(vm.TryAssignGuide(conflictedGuide, asPrimary: true));
        Assert.True(vm.SelectedDeparture.NeedsPrimaryGuide);

        // Available guide HDV-5512 assigns cleanly as HDV_CHINH
        var primaryGuide = data.GetGuideCandidates().Single(g => g.Code == "HDV-5512");
        Assert.True(vm.TryAssignGuide(primaryGuide, asPrimary: true));
        Assert.Equal("HDV-5512", vm.SelectedDeparture.PrimaryGuideCode);
        Assert.False(vm.SelectedDeparture.NeedsPrimaryGuide);

        // Same guide cannot also be HDV_PHU on the same departure
        Assert.False(vm.TryAssignGuide(primaryGuide, asPrimary: false));

        // Another available guide assigns cleanly as HDV_PHU
        var assistantGuide = data.GetGuideCandidates().Single(g => g.Code == "HDV-4190");
        Assert.True(vm.TryAssignGuide(assistantGuide, asPrimary: false));
        Assert.Equal("HDV-4190", vm.SelectedDeparture.AssistantGuideCode);
    }

    [Fact]
    public void CustomTourRequest_Dispatches_Department_And_Recalculates_Quotation_Total()
    {
        var data = new ManagerDemoDataService();
        var notifications = new NotificationService();
        var dialogs = new DialogService();

        var listVm = new ManagerQuanLyYeuCauTourRiengViewModel(data, notifications, dialogs, (_, _) => { });
        listVm.SelectedRequest = data.GetCustomTourRequestByCode("REQ-2026-101");
        listVm.DispatchDepartment = "Ban Tour Nội Địa & Biển Đảo";
        listVm.DispatchGuide = "Đặng Quốc Bảo (HDV-5512)";

        Assert.True(listVm.DispatchSelectedToDepartment());
        Assert.Equal("DANG_XU_LY", listVm.SelectedRequest!.StatusCode);
        Assert.Equal("Ban Tour Nội Địa & Biển Đảo", listVm.SelectedRequest.AssignedDepartment);

        var detailVm = new ManagerChiTietYeuCauTourRiengViewModel(
            data,
            notifications,
            dialogs,
            (_, _) => { },
            () => { },
            requestCode: "REQ-2026-101");

        Assert.Equal(0m, detailVm.Request.QuotedTotal);
        Assert.True(detailVm.AddQuotationItem("Xe 35 chỗ khứ hồi + HDV", 1, 22_000_000m, "Trọn gói"));
        Assert.True(detailVm.AddQuotationItem("Khách sạn 4★ Hội An", 24, 2_500_000m, "2 đêm"));
        Assert.Equal(82_000_000m, detailVm.Request.QuotedTotal);
    }

    [Fact]
    public void IncidentManagement_Approves_Itinerary_Change_And_Resolves_Incident()
    {
        var data = new ManagerDemoDataService();
        var notifications = new NotificationService();
        var dialogs = new DialogService();

        var vm = new ManagerXuLySuCoViewModel(
            data,
            notifications,
            dialogs,
            (_, _) => { },
            preselectedDepartureCode: "DPV-DEP-2026-HL01");

        Assert.Equal("INC-2026-042", vm.SelectedIncident?.Code);
        Assert.False(vm.SelectedIncident!.ItineraryChangeApproved);

        Assert.True(vm.ApproveSelectedItineraryChange());
        Assert.True(vm.SelectedIncident.ItineraryChangeApproved);
        Assert.Equal("Đã duyệt đổi lịch", vm.SelectedIncident.StatusLabel);

        Assert.True(vm.ResolveSelectedIncident());
        Assert.Equal("DA_GIAI_QUYET", vm.SelectedIncident.StatusCode);
    }

    [Fact]
    public void WpfAppResources_ManagerMainWindow_And_All_11_Manager_Views_Instantiate_Without_Xaml_Errors()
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

                var window = new ManagerMainWindow();
                Assert.NotNull(window.DataContext);

                _ = new DPVDESKManagerTongQuanView();
                _ = new DPVDESKManagerQuanLyTourView();
                _ = new DPVDESKManagerTaoTourView();
                _ = new DPVDESKManagerChiTietTourView();
                _ = new DPVDESKManagerQuanLyDotKhoiHanhView();
                _ = new DPVDESKManagerTaoDotKhoiHanhView();
                _ = new DPVDESKManagerChiTietDotKhoiHanhView();
                _ = new DPVDESKManagerPhanCongHDVView();
                _ = new DPVDESKManagerQuanLyYeuCauTourRiengView();
                _ = new DPVDESKManagerChiTietYeuCauTourRiengView();
                _ = new DPVDESKManagerXuLySuCoView();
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
}
