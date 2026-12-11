using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerPendingScreenViewModel : ViewModelBase
{
    public ManagerPendingScreenViewModel(string title, string subtitle, IReadOnlyList<string> breadcrumbs)
    {
        PageTitle = title;
        PageSubtitle = subtitle;
        Breadcrumbs = breadcrumbs;
    }
}

public sealed class ManagerMainViewModel : ObservableObject
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly IManagerNavigationService _navigationService;
    private readonly List<ManagerNavigationItem> _allNavItems;

    private bool _isSidebarCollapsed;
    private string _globalSearchText = string.Empty;

    public ManagerMainViewModel()
        : this(new ManagerDemoDataService(), new NotificationService(), new DialogService())
    {
    }

    public ManagerMainViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _dataService = dataService ?? throw new ArgumentNullException(nameof(dataService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

        NavigationGroups = BuildNavigationGroups();
        _allNavItems = NavigationGroups.SelectMany(g => g.Items).ToList();

        _navigationService = new ManagerNavigationService(CreateViewModel);
        _navigationService.NavigationChanged += (_, _) =>
        {
            UpdateSelectedNavigationItem(_navigationService.CurrentRoute);
            OnPropertyChanged(nameof(CurrentViewModel));
            OnPropertyChanged(nameof(CurrentRoute));
            OnPropertyChanged(nameof(CurrentScreenTitle));
            OnPropertyChanged(nameof(CurrentBreadcrumbs));
            OnPropertyChanged(nameof(CanGoBack));
            GoBackCommand?.RaiseCanExecuteChanged();
        };

        _dialogService.DialogChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CurrentDialog));
            OnPropertyChanged(nameof(IsDialogOpen));
        };

        _notificationService.UnreadCountChanged += (_, _) =>
            OnPropertyChanged(nameof(UnreadNotifications));

        NavigateCommand = new RelayCommand<ManagerRouteKey>(route => NavigateTo(route));
        GoBackCommand = new RelayCommand(() => _navigationService.GoBack(), () => _navigationService.CanGoBack);
        ToggleSidebarCommand = new RelayCommand(() => IsSidebarCollapsed = !IsSidebarCollapsed);
        DismissToastCommand = new RelayCommand<Guid>(id => _notificationService.Dismiss(id));
        ShowNotificationsCommand = new RelayCommand(ShowNotificationsSummary);
        ConfirmDialogCommand = new RelayCommand(ConfirmCurrentDialog);
        CloseDialogCommand = new RelayCommand(() => _dialogService.Close());

        _navigationService.NavigateTo(ManagerRouteKey.Dashboard);
    }

    public IReadOnlyList<ManagerNavigationGroup> NavigationGroups { get; }
    public ObservableCollection<ToastNotificationItem> Toasts => _notificationService.Toasts;

    public ViewModelBase? CurrentViewModel => _navigationService.CurrentViewModel;
    public ManagerRouteKey CurrentRoute => _navigationService.CurrentRoute;
    public bool CanGoBack => _navigationService.CanGoBack;
    public string CurrentScreenTitle => CurrentViewModel?.PageTitle ?? "DPV QUẢN LÝ TỔNG";
    public IReadOnlyList<string> CurrentBreadcrumbs => CurrentViewModel?.Breadcrumbs ?? Array.Empty<string>();

    public DialogRequest? CurrentDialog => _dialogService.CurrentDialog;
    public bool IsDialogOpen => CurrentDialog is not null;
    public int UnreadNotifications => _notificationService.UnreadCount;

    public string ManagerDisplayName => "Lê Thị Lan Anh";
    public string ManagerRoleTitle => "QUAN_LY_TONG • Trưởng Khối Điều Hành";
    public string ManagerInitials => "LA";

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
    public RelayCommand GoBackCommand { get; }
    public ICommand ToggleSidebarCommand { get; }
    public ICommand DismissToastCommand { get; }
    public ICommand ShowNotificationsCommand { get; }
    public ICommand ConfirmDialogCommand { get; }
    public ICommand CloseDialogCommand { get; }

    public void NavigateTo(ManagerRouteKey routeKey, object? parameter = null)
        => _navigationService.NavigateTo(routeKey, parameter);

    public void GoBack() => _navigationService.GoBack();

    private ViewModelBase CreateViewModel(ManagerRouteKey route, object? parameter) => route switch
    {
        ManagerRouteKey.Dashboard => new ManagerTongQuanViewModel(_dataService, _notificationService, NavigateTo),
        ManagerRouteKey.TourManagement => new ManagerQuanLyTourViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        ManagerRouteKey.CreateTour => new ManagerTaoTourViewModel(_dataService, _notificationService, _dialogService, NavigateTo, GoBack),
        ManagerRouteKey.TourDetail => new ManagerChiTietTourViewModel(_dataService, _notificationService, _dialogService, NavigateTo, GoBack, parameter as string),
        ManagerRouteKey.DepartureManagement => new ManagerQuanLyDotKhoiHanhViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        ManagerRouteKey.CreateDeparture => new ManagerTaoDotKhoiHanhViewModel(_dataService, _notificationService, _dialogService, NavigateTo, GoBack, parameter as string),
        ManagerRouteKey.DepartureDetail => new ManagerChiTietDotKhoiHanhViewModel(_dataService, _notificationService, _dialogService, NavigateTo, GoBack, parameter as string),
        ManagerRouteKey.GuideAssignment => new ManagerPhanCongHDVViewModel(_dataService, _notificationService, _dialogService, NavigateTo, parameter as string),
        ManagerRouteKey.CustomTourRequests => new ManagerQuanLyYeuCauTourRiengViewModel(_dataService, _notificationService, _dialogService, NavigateTo),
        ManagerRouteKey.CustomTourRequestDetail => new ManagerChiTietYeuCauTourRiengViewModel(_dataService, _notificationService, _dialogService, NavigateTo, GoBack, parameter as string),
        _ => new ManagerPendingScreenViewModel(
            $"Màn hình {route}",
            "Đang xây dựng giao diện màn hình Quản lý tổng.",
            ["Điều hành Tour", route.ToString()])
    };

    private IReadOnlyList<ManagerNavigationGroup> BuildNavigationGroups()
    {
        var pendingTours = _dataService.GetTours().Count(t => t.StatusCode == "CHO_DUYET");
        var needGuideCount = _dataService.GetDepartures().Count(d => d.NeedsPrimaryGuide);
        var openCustomReqs = _dataService.GetCustomTourRequests().Count(r => r.StatusCode is "MOI_TAO" or "CHO_BAO_GIA");
        var activeIncidents = _dataService.GetIncidents().Count(i => i.StatusCode == "DANG_XU_LY");

        return
        [
            new ManagerNavigationGroup
            {
                Header = "TỔNG QUAN & SẢN PHẨM",
                Items =
                [
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.Dashboard, Title = "Tổng quan điều hành", IconKey = "IconDashboard", GroupTitle = "TỔNG QUAN & SẢN PHẨM" },
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.TourManagement, Title = "Quản lý TOUR", IconKey = "IconTours", GroupTitle = "TỔNG QUAN & SẢN PHẨM", BadgeCount = pendingTours },
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.CreateTour, Title = "Tạo TOUR mới", IconKey = "IconPlus", GroupTitle = "TỔNG QUAN & SẢN PHẨM" }
                ]
            },
            new ManagerNavigationGroup
            {
                Header = "ĐỢT KHỞI HÀNH & HDV",
                Items =
                [
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.DepartureManagement, Title = "Quản lý đợt khởi hành", IconKey = "IconCategories", GroupTitle = "ĐỢT KHỞI HÀNH & HDV" },
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.CreateDeparture, Title = "Tạo đợt khởi hành", IconKey = "IconPlus", GroupTitle = "ĐỢT KHỞI HÀNH & HDV" },
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.GuideAssignment, Title = "Phân công HDV", IconKey = "IconAssignment", GroupTitle = "ĐỢT KHỞI HÀNH & HDV", BadgeCount = needGuideCount }
                ]
            },
            new ManagerNavigationGroup
            {
                Header = "TOUR RIÊNG & SỰ CỐ",
                Items =
                [
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.CustomTourRequests, Title = "Yêu cầu Tour riêng", IconKey = "IconApprovals", GroupTitle = "TOUR RIÊNG & SỰ CỐ", BadgeCount = openCustomReqs },
                    new ManagerNavigationItem { RouteKey = ManagerRouteKey.IncidentManagement, Title = "Xử lý sự cố", IconKey = "IconInfo", GroupTitle = "TOUR RIÊNG & SỰ CỐ", BadgeCount = activeIncidents }
                ]
            }
        ];
    }

    private void UpdateSelectedNavigationItem(ManagerRouteKey activeRoute)
    {
        var effectiveRoute = activeRoute switch
        {
            ManagerRouteKey.TourDetail => ManagerRouteKey.TourManagement,
            ManagerRouteKey.DepartureDetail => ManagerRouteKey.DepartureManagement,
            ManagerRouteKey.CustomTourRequestDetail => ManagerRouteKey.CustomTourRequests,
            _ => activeRoute
        };

        foreach (var item in _allNavItems)
            item.IsSelected = item.RouteKey == effectiveRoute;
    }

    private void ShowNotificationsSummary()
    {
        _notificationService.MarkAllRead();
        _dialogService.ShowInfo(
            "Thông báo Điều Hành (QUAN_LY_TONG — Demo)",
            "Cập nhật vận hành thời gian thực mô phỏng",
            "• [14:20] Đã gửi duyệt TOUR-DN-3N4D & TOUR-QN-2N3D kèm Ban Đà Nẵng lên ADMIN.\n\n" +
            "• [11:30] Đợt DPV-DEP-2026-SP04 khởi hành trong < 72h đang thiếu HDV chính.\n\n" +
            "• [08:45] Sự cố #INC-2026-042 tại Vịnh Hạ Long (DPV-DEP-2026-HL01) cần duyệt phương án đổi lịch.",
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
