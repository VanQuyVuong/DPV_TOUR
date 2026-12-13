using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.ViewModels.Admin;

namespace DPV_DESKTOP.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<NavigationItem> _allNavItems;

    private bool _isSidebarCollapsed;
    private string _globalSearchText = string.Empty;

    public MainViewModel()
        : this(new AdminDemoDataService(), new NotificationService(), new DialogService())
    {
    }

    public MainViewModel(
        IAdminDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

        NavigationGroups = BuildNavigationGroups();
        _allNavItems = NavigationGroups.SelectMany(g => g.Items).ToList();

        _navigationService = new NavigationService(route => CreateViewModel(route, dataService));
        _navigationService.NavigationChanged += (_, _) =>
        {
            UpdateSelectedNavigationItem(_navigationService.CurrentRoute);
            OnPropertyChanged(nameof(CurrentViewModel));
            OnPropertyChanged(nameof(CurrentScreenTitle));
            OnPropertyChanged(nameof(CurrentBreadcrumbs));
        };

        _dialogService.DialogChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CurrentDialog));
            OnPropertyChanged(nameof(IsDialogOpen));
        };

        _notificationService.UnreadCountChanged += (_, _) =>
            OnPropertyChanged(nameof(UnreadNotifications));

        NavigateCommand = new RelayCommand<AdminRouteKey>(NavigateTo);
        ToggleSidebarCommand = new RelayCommand(() => IsSidebarCollapsed = !IsSidebarCollapsed);
        DismissToastCommand = new RelayCommand<Guid>(id => _notificationService.Dismiss(id));
        ShowNotificationsCommand = new RelayCommand(ShowNotificationsSummary);
        ConfirmDialogCommand = new RelayCommand(ConfirmCurrentDialog);
        CloseDialogCommand = new RelayCommand(() => _dialogService.Close());

        _navigationService.NavigateTo(AdminRouteKey.Dashboard);
    }

    public IReadOnlyList<NavigationGroup> NavigationGroups { get; }
    public ObservableCollection<ToastNotificationItem> Toasts => _notificationService.Toasts;

    public ViewModelBase? CurrentViewModel => _navigationService.CurrentViewModel;
    public AdminRouteKey CurrentRoute => _navigationService.CurrentRoute;
    public string CurrentScreenTitle => CurrentViewModel?.PageTitle ?? "DPV ADMIN";
    public IReadOnlyList<string> CurrentBreadcrumbs => CurrentViewModel?.Breadcrumbs ?? Array.Empty<string>();

    public DialogRequest? CurrentDialog => _dialogService.CurrentDialog;
    public bool IsDialogOpen => CurrentDialog is not null;
    public int UnreadNotifications => _notificationService.UnreadCount;

    public string AdminDisplayName => "Trần Đăng Khoa";
    public string AdminRoleTitle => "ADMIN • Quản trị toàn hệ thống";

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
                TryQuickJumpByKeyword(value);
        }
    }

    public ICommand NavigateCommand { get; }
    public ICommand ToggleSidebarCommand { get; }
    public ICommand DismissToastCommand { get; }
    public ICommand ShowNotificationsCommand { get; }
    public ICommand ConfirmDialogCommand { get; }
    public ICommand CloseDialogCommand { get; }

    public void NavigateTo(AdminRouteKey routeKey) => _navigationService.NavigateTo(routeKey);

    private ViewModelBase CreateViewModel(AdminRouteKey route, IAdminDemoDataService dataService) => route switch
    {
        AdminRouteKey.Dashboard => new AdminTongQuanViewModel(dataService, _notificationService, _dialogService, NavigateTo),
        AdminRouteKey.Accounts => new AdminQuanLyTaiKhoanViewModel(dataService, _notificationService, _dialogService),
        AdminRouteKey.Departments => new AdminQuanLyPhongBanViewModel(dataService, _notificationService, _dialogService),
        AdminRouteKey.Categories => new AdminQuanLyDanhMucViewModel(dataService, _notificationService, _dialogService),
        AdminRouteKey.Reports => new AdminBaoCaoTongQuanViewModel(dataService, _notificationService, _dialogService),
        AdminRouteKey.RolesAndPermissions => new AdminModulePlaceholderViewModel(
            "Quản Lý Vai Trò & Quyền Hạn",
            "Template Placeholder — sẵn sàng triển khai ma trận phân quyền RBAC theo tài liệu nghiệp vụ.",
            ["Quản trị hệ thống", "Vai trò & Quyền hạn"],
            "IconRoles",
            "ADMIN có quyền quản lý vai trò hệ thống (ADMIN, QUAN_LY_TONG, TRUONG_BAN, HDV, NHAN_VIEN, KHACH_HANG) và ma trận quyền. Kiểm soát quyền thực tế sẽ được xác thực ở Backend API.",
            NavigateTo,
            _dialogService),
        AdminRouteKey.Tours => new AdminModulePlaceholderViewModel(
            "Quản Lý TOUR",
            "Template Placeholder — phân tách riêng TOUR sản phẩm với ĐỢT KHỞI HÀNH.",
            ["Quản lý nghiệp vụ", "Quản lý TOUR"],
            "IconTours",
            "Hỗ trợ vòng đời NHAP → CHO_DUYET → DA_DUYET → CONG_KHAI → NGUNG_BAN (và TU_CHOI). Cả ADMIN và QUAN_LY_TONG đều có thể tạo TOUR; ADMIN có quyền phê duyệt và quản trị toàn hệ thống.",
            NavigateTo,
            _dialogService),
        AdminRouteKey.Approvals => new AdminModulePlaceholderViewModel(
            "Trung Tâm Phê Duyệt",
            "Template Placeholder — tiếp nhận đề xuất phòng ban và TOUR từ QUAN_LY_TONG.",
            ["Quản lý nghiệp vụ", "Phê duyệt"],
            "IconApprovals",
            "Ví dụ nghiệp vụ: QUAN_LY_TONG đề xuất thành lập Ban Đà Nẵng, tạo TOUR Đà Nẵng 3N4Đ và Quảng Nam 2N3Đ → gửi ADMIN kiểm tra, phê duyệt hoặc từ chối kèm lý do.",
            NavigateTo,
            _dialogService),
        AdminRouteKey.StaffAssignments => new AdminModulePlaceholderViewModel(
            "Quản Lý Phân Công Nhân Sự",
            "Template Placeholder — điều phối TRUONG_BAN và HDV toàn hệ thống.",
            ["Quản lý nghiệp vụ", "Phân công nhân sự"],
            "IconAssignment",
            "ADMIN và QUAN_LY_TONG có thể phân công TRUONG_BAN và trực tiếp phân công HDV phù hợp vào TOUR/Đợt khởi hành; TRUONG_BAN quản lý nhân sự trong phạm vi phòng ban được giao.",
            NavigateTo,
            _dialogService),
        AdminRouteKey.AuditLogs => new AdminModulePlaceholderViewModel(
            "Nhật Ký Hệ Thống (Audit Log)",
            "Template Placeholder — giám sát thao tác quản trị, phân quyền và phê duyệt.",
            ["Báo cáo & Kiểm soát", "Nhật ký hệ thống"],
            "IconAuditLog",
            "Theo dõi đăng nhập, đổi vai trò, khóa/mở tài khoản, tạo/duyệt phòng ban & TOUR, phân công nhân sự. Tuyệt đối không hiển thị password, hash hoặc token.",
            NavigateTo,
            _dialogService),
        _ => new AdminTongQuanViewModel(dataService, _notificationService, _dialogService, NavigateTo)
    };

    private static IReadOnlyList<NavigationGroup> BuildNavigationGroups() =>
    [
        new NavigationGroup
        {
            Header = "TỔNG QUAN",
            Items =
            [
                new NavigationItem { RouteKey = AdminRouteKey.Dashboard, Title = "Tổng quan hệ thống", IconKey = "IconDashboard", GroupTitle = "TỔNG QUAN" }
            ]
        },
        new NavigationGroup
        {
            Header = "QUẢN TRỊ HỆ THỐNG",
            Items =
            [
                new NavigationItem { RouteKey = AdminRouteKey.Accounts, Title = "Quản lý tài khoản", IconKey = "IconAccounts", GroupTitle = "QUẢN TRỊ HỆ THỐNG" },
                new NavigationItem { RouteKey = AdminRouteKey.Departments, Title = "Quản lý phòng ban", IconKey = "IconDepartments", GroupTitle = "QUẢN TRỊ HỆ THỐNG", BadgeCount = 1 },
                new NavigationItem { RouteKey = AdminRouteKey.RolesAndPermissions, Title = "Vai trò & Quyền hạn", IconKey = "IconRoles", GroupTitle = "QUẢN TRỊ HỆ THỐNG", IsTemplatePlaceholder = true },
                new NavigationItem { RouteKey = AdminRouteKey.Categories, Title = "Quản lý danh mục", IconKey = "IconCategories", GroupTitle = "QUẢN TRỊ HỆ THỐNG" }
            ]
        },
        new NavigationGroup
        {
            Header = "QUẢN LÝ NGHIỆP VỤ",
            Items =
            [
                new NavigationItem { RouteKey = AdminRouteKey.Tours, Title = "Quản lý TOUR", IconKey = "IconTours", GroupTitle = "QUẢN LÝ NGHIỆP VỤ", IsTemplatePlaceholder = true },
                new NavigationItem { RouteKey = AdminRouteKey.Approvals, Title = "Phê duyệt", IconKey = "IconApprovals", GroupTitle = "QUẢN LÝ NGHIỆP VỤ", BadgeCount = 4, IsTemplatePlaceholder = true },
                new NavigationItem { RouteKey = AdminRouteKey.StaffAssignments, Title = "Quản lý phân công", IconKey = "IconAssignment", GroupTitle = "QUẢN LÝ NGHIỆP VỤ", IsTemplatePlaceholder = true }
            ]
        },
        new NavigationGroup
        {
            Header = "BÁO CÁO VÀ KIỂM SOÁT",
            Items =
            [
                new NavigationItem { RouteKey = AdminRouteKey.Reports, Title = "Báo cáo tổng quan", IconKey = "IconReports", GroupTitle = "BÁO CÁO VÀ KIỂM SOÁT" },
                new NavigationItem { RouteKey = AdminRouteKey.AuditLogs, Title = "Nhật ký hệ thống", IconKey = "IconAuditLog", GroupTitle = "BÁO CÁO VÀ KIỂM SOÁT", IsTemplatePlaceholder = true }
            ]
        }
    ];

    private void UpdateSelectedNavigationItem(AdminRouteKey activeRoute)
    {
        foreach (var item in _allNavItems)
            item.IsSelected = item.RouteKey == activeRoute;
    }

    private void ShowNotificationsSummary()
    {
        _notificationService.MarkAllRead();
        var lines = _notificationService.HeaderNotifications
            .Select(n => $"• [{n.Timestamp}] ({n.CategoryLabel}) {n.Summary}\n  {n.Detail}");

        _dialogService.ShowInfo(
            "Trung tâm thông báo quản trị (Demo)",
            "Dữ liệu minh họa — chưa kết nối thông báo thời gian thực từ Backend",
            string.Join("\n\n", lines),
            "INFO");
    }

    private void ConfirmCurrentDialog()
    {
        var action = _dialogService.CurrentDialog?.OnPrimaryAction;
        _dialogService.Close();
        action?.Invoke();
    }

    private void TryQuickJumpByKeyword(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword) || keyword.Trim().Length < 3)
            return;

        var normalized = keyword.Trim();
        var match = _allNavItems.FirstOrDefault(i =>
            i.Title.Contains(normalized, StringComparison.OrdinalIgnoreCase));

        if (match is not null && match.RouteKey != CurrentRoute)
            NavigateTo(match.RouteKey);
    }
}
