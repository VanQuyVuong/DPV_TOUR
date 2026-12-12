using System.Windows;
using System.Windows.Controls;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;
using DPV_DESKTOP.ViewModels.DepartmentHead;
using DPV_DESKTOP.Views.DepartmentHead;

namespace DPV.Desktop.UnitTests;

public sealed class DepartmentHeadTemplateTests
{
    [Fact]
    public void MainViewModel_Starts_On_Dashboard_And_Navigates_All_Implemented_Routes()
    {
        var vm = new DepartmentHeadMainViewModel();

        Assert.Equal(DepartmentHeadRouteKey.Dashboard, vm.CurrentRoute);
        Assert.IsType<DepartmentHeadTongQuanViewModel>(vm.CurrentViewModel);

        var navItems = vm.NavigationGroups.SelectMany(g => g.Items).ToList();
        Assert.Equal(7, navItems.Count);

        foreach (var item in navItems)
        {
            vm.NavigateTo(item.RouteKey);
            Assert.NotNull(vm.CurrentViewModel);
            Assert.Equal(item.RouteKey, vm.CurrentRoute);
            Assert.True(item.IsSelected);
            Assert.False(string.IsNullOrWhiteSpace(vm.CurrentScreenTitle));
        }
    }

    [Fact]
    public void Dashboard_Request_Needing_Upper_Approval_Becomes_Pending_Approval_After_Confirm()
    {
        var data = new DepartmentHeadDemoDataService();
        var dialog = new DialogService();
        var vm = new DepartmentHeadTongQuanViewModel(data, new NotificationService(), dialog, _ => { });

        var request = data.GetRequests().First(r => r.RequiresUpperApproval && r.IsPending);
        vm.HandleRequestCommand.Execute(request);
        Assert.NotNull(dialog.CurrentDialog);

        dialog.CurrentDialog!.OnPrimaryAction!.Invoke();

        Assert.Equal("CHO_PHE_DUYET", request.StatusKey);
        Assert.False(request.IsPending);
    }

    [Fact]
    public void Dashboard_Guide_Request_Navigates_To_Departures_Instead_Of_Resolving()
    {
        var data = new DepartmentHeadDemoDataService();
        DepartmentHeadRouteKey? target = null;
        var vm = new DepartmentHeadTongQuanViewModel(data, new NotificationService(), new DialogService(), r => target = r);

        var request = data.GetRequests().First(r => r.TypeKey == "PHAN_CONG_HDV");
        vm.HandleRequestCommand.Execute(request);

        Assert.Equal(DepartmentHeadRouteKey.Departures, target);
        Assert.True(request.IsPending);
    }

    [Fact]
    public void Staff_Search_And_Status_Filter_Narrow_Results()
    {
        var vm = new DepartmentHeadNhanSuViewModel(new DepartmentHeadDemoDataService(), new NotificationService(), new DialogService(), _ => { });
        var total = vm.VisibleStaff.Count;

        vm.StatusFilter = "NGHI_PHEP";
        Assert.All(vm.VisibleStaff, s => Assert.Equal("NGHI_PHEP", s.StatusKey));
        Assert.True(vm.VisibleStaff.Count < total);

        vm.ResetFilterCommand.Execute(null);
        Assert.Equal(total, vm.VisibleStaff.Count);

        vm.SearchText = "zzz-no-match";
        Assert.True(vm.HasNoResults);
    }

    [Fact]
    public void Departure_Guide_Proposal_Transitions_To_Pending_Approval_And_Can_Be_Cancelled()
    {
        var data = new DepartmentHeadDemoDataService();
        var dialog = new DialogService();
        var vm = new DepartmentHeadDotKhoiHanhViewModel(data, new NotificationService(), dialog, _ => { });

        var missing = data.GetDepartures().First(d => d.AssignmentKey == "THIEU_HDV");
        var guide = vm.AvailableGuides.First();

        vm.SelectDepartureCommand.Execute(missing);
        vm.SelectedGuide = guide;
        Assert.True(vm.SubmitAssignmentCommand.CanExecute(null));

        vm.SubmitAssignmentCommand.Execute(null);
        Assert.NotNull(dialog.CurrentDialog);
        dialog.CurrentDialog!.OnPrimaryAction!.Invoke();

        Assert.Equal("CHO_PHE_DUYET", missing.AssignmentKey);
        Assert.Equal(guide.FullName, missing.GuideName);

        vm.CancelProposalCommand.Execute(missing);
        Assert.Equal("THIEU_HDV", missing.AssignmentKey);
        Assert.Equal(string.Empty, missing.GuideName);
    }

    [Fact]
    public void Reports_Period_Filter_Updates_Totals()
    {
        var vm = new DepartmentHeadBaoCaoViewModel(new DepartmentHeadDemoDataService(), new NotificationService(), new DialogService(), _ => { });
        var sixMonthTotal = vm.TotalDepartures;

        vm.SelectPeriodCommand.Execute("Quý IV/2026");
        Assert.Equal(3, vm.VisibleStats.Count);
        Assert.True(vm.TotalDepartures < sixMonthTotal);

        vm.SelectPeriodCommand.Execute("Tháng 12/2026");
        Assert.Single(vm.VisibleStats);
    }

    /// <summary>
    /// Loads every TRUONG_BAN screen through its DataTemplate on an STA thread, so missing
    /// resources / bad bindings types surface as failures instead of runtime crashes.
    /// </summary>
    [Fact]
    public void All_Department_Head_Views_Render_Through_DataTemplates()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var app = Application.Current ?? new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                foreach (var name in new[] { "Colors", "Typography", "Icons", "Controls", "DataTemplates", "DepartmentHeadDataTemplates" })
                {
                    app.Resources.MergedDictionaries.Add(new ResourceDictionary
                    {
                        Source = new Uri($"pack://application:,,,/DPV_DESKTOP;component/Resources/{name}.xaml", UriKind.Absolute)
                    });
                }

                var main = new DepartmentHeadMainViewModel();
                foreach (var item in main.NavigationGroups.SelectMany(g => g.Items))
                {
                    main.NavigateTo(item.RouteKey);
                    var host = new ContentControl { Content = main.CurrentViewModel, Width = 1200, Height = 800 };
                    host.Measure(new Size(1200, 800));
                    host.Arrange(new Rect(0, 0, 1200, 800));
                    host.UpdateLayout();

                    Assert.NotNull(host.Content);
                    Assert.True(VisualTreeHelperCount(host) > 0, $"View for {item.RouteKey} did not render.");
                }

                var window = new DepartmentHeadMainWindow();
                window.Measure(new Size(1300, 800));
                window.Arrange(new Rect(0, 0, 1300, 800));
                window.UpdateLayout();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        Assert.Null(failure);
    }

    private static int VisualTreeHelperCount(DependencyObject root) =>
        System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
}
