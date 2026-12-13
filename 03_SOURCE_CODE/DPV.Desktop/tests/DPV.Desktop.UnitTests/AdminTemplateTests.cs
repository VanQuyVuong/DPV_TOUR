using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.ViewModels;
using DPV_DESKTOP.ViewModels.Admin;

namespace DPV.Desktop.UnitTests;

public sealed class AdminTemplateTests
{
    [Fact]
    public void MainViewModel_Initializes_On_Dashboard_With_Four_Navigation_Groups()
    {
        var vm = new MainViewModel();

        Assert.Equal(AdminRouteKey.Dashboard, vm.CurrentRoute);
        Assert.IsType<AdminTongQuanViewModel>(vm.CurrentViewModel);
        Assert.Equal(4, vm.NavigationGroups.Count);
        Assert.Equal("Tổng Quan Hệ Thống", vm.CurrentScreenTitle);
        Assert.False(vm.IsSidebarCollapsed);
    }

    [Fact]
    public void MainViewModel_Can_Navigate_To_All_Admin_Routes_And_Toggle_Sidebar()
    {
        var vm = new MainViewModel();

        vm.ToggleSidebarCommand.Execute(null);
        Assert.True(vm.IsSidebarCollapsed);

        vm.NavigateCommand.Execute(AdminRouteKey.Accounts);
        Assert.IsType<AdminQuanLyTaiKhoanViewModel>(vm.CurrentViewModel);

        vm.NavigateCommand.Execute(AdminRouteKey.Departments);
        Assert.IsType<AdminQuanLyPhongBanViewModel>(vm.CurrentViewModel);

        vm.NavigateCommand.Execute(AdminRouteKey.Categories);
        Assert.IsType<AdminQuanLyDanhMucViewModel>(vm.CurrentViewModel);

        vm.NavigateCommand.Execute(AdminRouteKey.Reports);
        Assert.IsType<AdminBaoCaoTongQuanViewModel>(vm.CurrentViewModel);

        vm.NavigateCommand.Execute(AdminRouteKey.Approvals);
        Assert.IsType<AdminModulePlaceholderViewModel>(vm.CurrentViewModel);
    }

    [Fact]
    public void AccountsViewModel_Filters_By_Role_Search_And_Resets_Cleanly()
    {
        var vm = new AdminQuanLyTaiKhoanViewModel(
            new AdminDemoDataService(),
            new NotificationService(),
            new DialogService());

        Assert.NotEmpty(vm.PagedAccounts);

        vm.SelectedRole = "HDV";
        Assert.All(vm.PagedAccounts, a => Assert.Equal("HDV", a.RoleCode));

        vm.SearchText = "khong-ton-tai-xyz";
        Assert.Empty(vm.PagedAccounts);

        vm.ResetFilterCommand.Execute(null);
        Assert.NotEmpty(vm.PagedAccounts);
        Assert.Equal("Tất cả vai trò", vm.SelectedRole);
    }

    [Fact]
    public void CategoriesViewModel_Switches_Across_All_Six_Master_Tabs()
    {
        var vm = new AdminQuanLyDanhMucViewModel(
            new AdminDemoDataService(),
            new NotificationService(),
            new DialogService());

        Assert.Equal(6, vm.CategoryTabs.Count);

        foreach (var tab in vm.CategoryTabs)
        {
            vm.SelectCategoryTabCommand.Execute(tab.CategoryKey);
            Assert.Equal(tab.CategoryKey, vm.SelectedCategoryKey);
            Assert.NotEmpty(vm.FilteredItems);
            Assert.All(vm.FilteredItems, item => Assert.Equal(tab.CategoryKey, item.CategoryKey));
        }
    }

    [Fact]
    public void ReportsViewModel_Updates_Kpis_When_Period_Changes()
    {
        var vm = new AdminBaoCaoTongQuanViewModel(
            new AdminDemoDataService(),
            new NotificationService(),
            new DialogService());

        Assert.Equal(5, vm.ReportKpis.Count);
        var monthRevenue = vm.ReportKpis[0].Value;

        vm.SelectPeriodCommand.Execute("Năm 2026");
        Assert.Equal("Năm 2026", vm.SelectedPeriod);
        Assert.NotEqual(monthRevenue, vm.ReportKpis[0].Value);
    }

    [Fact]
    public void DialogService_Opens_And_Closes_Cleanly_Via_MainViewModel()
    {
        var vm = new MainViewModel();
        Assert.False(vm.IsDialogOpen);

        vm.ShowNotificationsCommand.Execute(null);
        Assert.True(vm.IsDialogOpen);
        Assert.NotNull(vm.CurrentDialog);
        Assert.Equal(0, vm.UnreadNotifications);

        vm.CloseDialogCommand.Execute(null);
        Assert.False(vm.IsDialogOpen);
    }

    [Fact]
    public void WpfAppResources_MainWindow_And_All_Admin_Views_Instantiate_Without_Xaml_Errors()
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

                var window = new DPV_DESKTOP.MainWindow();
                Assert.NotNull(window.DataContext);

                _ = new DPV_DESKTOP.Views.Admin.DPVDESKAdminTongQuanView();
                _ = new DPV_DESKTOP.Views.Admin.DPVDESKAdminQuanLyTaiKhoanView();
                _ = new DPV_DESKTOP.Views.Admin.DPVDESKAdminQuanLyPhongBanView();
                _ = new DPV_DESKTOP.Views.Admin.DPVDESKAdminQuanLyDanhMucView();
                _ = new DPV_DESKTOP.Views.Admin.DPVDESKAdminBaoCaoTongQuanView();
                _ = new DPV_DESKTOP.Views.Admin.AdminModulePlaceholderView();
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
