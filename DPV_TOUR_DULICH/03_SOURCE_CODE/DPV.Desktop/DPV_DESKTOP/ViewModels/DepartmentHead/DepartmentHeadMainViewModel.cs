using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

/// <summary>
/// Shell ViewModel for the TRUONG_BAN (Department Head) desktop workspace.
/// Independent from Admin/Manager shells; reuses only shared controls and UI services.
/// </summary>
public sealed class DepartmentHeadMainViewModel : ObservableObject
{
    private readonly IDepartmentHeadDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<DepartmentHeadNavigationItem> _allNavItems;

    private ViewModelBase? _currentViewModel;
    private DepartmentHeadRouteKey _currentRoute = DepartmentHeadRouteKey.Dashboard;
    private bool _isSidebarCollapsed;
    private string _globalSearchText = string.Empty;

    public DepartmentHeadMainViewModel()
        : this(new DepartmentHeadDemoDataService(), new NotificationService(), new DialogService())
    {
    }

    public DepartmentHeadMainViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

        NavigationGroups = BuildNavigationGroups();
        _allNavItems = NavigationGroups.SelectMany(g => g.Items).ToList();

        _dialogService.DialogChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CurrentDialog));
            OnPropertyChanged(nameof(IsDialogOpen));
        };

        _notificationService.UnreadCountChanged += (_, _) => OnPropertyChanged(nameof(UnreadNotifications));

        NavigateCommand = new RelayCommand<DepartmentHeadRouteKey>(NavigateTo);
        ToggleSidebarCommand = new RelayCommand(() => IsSidebarCollapsed = !IsSidebarCollapsed);
        DismissToastCommand = new RelayCommand<Guid>(id => _notificationService.Dismiss(id));
        ShowNotificationsCommand = new RelayCommand(ShowNotificationsSummary);
        ConfirmDialogCommand = new RelayCommand(ConfirmCurrentDialog);
        CloseDialogCommand = new RelayCommand(() => _dialogService.Close());

        if (_allNavItems.Count > 0)
            NavigateTo(_allNavItems[0].RouteKey);
    }

    public IReadOnlyList<DepartmentHeadNavigationGroup> NavigationGroups { get; }
    public ObservableCollection<ToastNotificationItem> Toasts => _notificationService.Toasts;

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public DepartmentHeadRouteKey CurrentRoute => _currentRoute;
    public string CurrentScreenTitle => CurrentViewModel?.PageTitle ?? "DPV TRƯỞNG BAN";
    public IReadOnlyList<string> CurrentBreadcrumbs => CurrentViewModel?.Breadcrumbs ?? Array.Empty<string>();

    public DialogRequest? CurrentDialog => _dialogService.CurrentDialog;
    public bool IsDialogOpen => CurrentDialog is not null;
    public int UnreadNotifications => _notificationService.UnreadCount;

    public string HeadDisplayName => _dataService.HeadDisplayName;
    public string HeadRoleTitle => $"TRUONG_BAN • {_dataService.GetDepartment().Name}";
    public string HeadInitials => _dataService.HeadInitials;

    public bool IsSidebarCollapsed
    {
        get => _isSidebarCollapsed;
        set => SetProperty(ref _isSidebarCollapsed, value);
    }

    public string GlobalSearchText
    {
        get => _globalSearchText;
        set
        {
            if (SetProperty(ref _globalSearchText, value))
                TryQuickJump(value);
        }
    }

    public ICommand NavigateCommand { get; }
    public ICommand ToggleSidebarCommand { get; }
    public ICommand DismissToastCommand { get; }
    public ICommand ShowNotificationsCommand { get; }
    public ICommand ConfirmDialogCommand { get; }
    public ICommand CloseDialogCommand { get; }

    public void NavigateTo(DepartmentHeadRouteKey route)
    {
        var viewModel = CreateViewModel(route);
        if (viewModel is null)
            return;

        _currentRoute = route;
        CurrentViewModel = viewModel;
        viewModel.OnNavigatedTo();

        foreach (var item in _allNavItems)
            item.IsSelected = item.RouteKey == route;

        OnPropertyChanged(nameof(CurrentRoute));
        OnPropertyChanged(nameof(CurrentScreenTitle));
        OnPropertyChanged(nameof(CurrentBreadcrumbs));
    }

    private ViewModelBase? CreateViewModel(DepartmentHeadRouteKey route) => route switch
    {
        DepartmentHeadRouteKey.Dashboard => new DepartmentHeadTongQuanViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        DepartmentHeadRouteKey.Department => new DepartmentHeadPhongBanViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        DepartmentHeadRouteKey.Staff => new DepartmentHeadNhanSuViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        DepartmentHeadRouteKey.Guides => new DepartmentHeadHuongDanVienViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        DepartmentHeadRouteKey.Tours => new DepartmentHeadTourViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        DepartmentHeadRouteKey.Departures => new DepartmentHeadDotKhoiHanhViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        DepartmentHeadRouteKey.Reports => new DepartmentHeadBaoCaoViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        _ => null
    };

    private static DepartmentHeadNavigationItem Nav(DepartmentHeadRouteKey route, string title, string iconKey) =>
        new() { RouteKey = route, Title = title, IconKey = iconKey };

    private IReadOnlyList<DepartmentHeadNavigationGroup> BuildNavigationGroups() =>
    [
        new() { Header = "ĐIỀU HÀNH", Items = [Nav(DepartmentHeadRouteKey.Dashboard, "Tổng quan ban", "IconDashboard"), Nav(DepartmentHeadRouteKey.Department, "Phòng ban", "IconDepartments")] },
        new() { Header = "NHÂN SỰ", Items = [Nav(DepartmentHeadRouteKey.Staff, "Nhân sự ban", "IconAccounts"), Nav(DepartmentHeadRouteKey.Guides, "Hướng dẫn viên", "IconAssignment")] },
        new() { Header = "NGHIỆP VỤ", Items = [Nav(DepartmentHeadRouteKey.Tours, "Tour phụ trách", "IconTours"), Nav(DepartmentHeadRouteKey.Departures, "Đợt khởi hành", "IconApprovals")] },
        new() { Header = "BÁO CÁO", Items = [Nav(DepartmentHeadRouteKey.Reports, "Báo cáo ban", "IconReports")] }
    ];

    private void ShowNotificationsSummary()
    {
        _notificationService.MarkAllRead();
        _dialogService.ShowInfo(
            "Thông báo Trưởng ban (Demo)",
            "Dữ liệu mô phỏng — chưa kết nối thông báo thời gian thực",
            "• [08:10] Đợt DEP-LS-1218 khởi hành sau 6 ngày nhưng chưa có HDV.\n\n" +
            "• [Hôm qua] HDV Mai Phương Thảo gửi yêu cầu nghỉ phép 14–20/12.\n\n" +
            "• [08/12] Sự cố chậm tàu cao tốc Côn Đảo (DEP-CD-1208) chờ xác nhận phương án.",
            "INFO");
    }

    private void ConfirmCurrentDialog()
    {
        var action = _dialogService.CurrentDialog?.OnPrimaryAction;
        _dialogService.Close();
        action?.Invoke();
    }

    private void TryQuickJump(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword) || keyword.Trim().Length < 3)
            return;

        var term = keyword.Trim();
        var match = _allNavItems.FirstOrDefault(i => i.Title.Contains(term, StringComparison.OrdinalIgnoreCase));
        if (match is not null && match.RouteKey != CurrentRoute)
            NavigateTo(match.RouteKey);
    }
}
