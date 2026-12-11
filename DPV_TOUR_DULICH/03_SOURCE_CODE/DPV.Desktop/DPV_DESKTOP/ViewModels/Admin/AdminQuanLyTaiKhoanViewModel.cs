using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Services;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed class AdminQuanLyTaiKhoanViewModel : ViewModelBase
{
    private const int PageSize = 5;

    private readonly IAdminDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<AccountDemoItem> _allAccounts;

    private string _searchText = string.Empty;
    private string _selectedRole = "Tất cả vai trò";
    private string _selectedStatus = "Tất cả trạng thái";
    private int _currentPage = 1;
    private int _totalPages = 1;
    private string _paginationSummary = string.Empty;

    public AdminQuanLyTaiKhoanViewModel(
        IAdminDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;

        PageTitle = "Quản Lý Tài Khoản";
        PageSubtitle = "Quản trị tài khoản theo vai trò (ADMIN, QUAN_LY_TONG, TRUONG_BAN, HDV, KHACH_HANG) — dữ liệu mẫu Template.";
        Breadcrumbs = ["Quản trị hệ thống", "Quản lý tài khoản"];

        _allAccounts = _dataService.GetAccounts().ToList();

        RoleOptions = ["Tất cả vai trò", "ADMIN", "QUAN_LY_TONG", "TRUONG_BAN", "HDV", "KHACH_HANG"];
        StatusOptions = ["Tất cả trạng thái", "HOAT_DONG", "DA_KHOA"];

        ResetFilterCommand = new RelayCommand(ResetFilters);
        PreviousPageCommand = new RelayCommand(() => GoToPage(CurrentPage - 1), () => CurrentPage > 1);
        NextPageCommand = new RelayCommand(() => GoToPage(CurrentPage + 1), () => CurrentPage < TotalPages);
        CreateAccountDemoCommand = new RelayCommand(() =>
            _dialogService.ShowInfo(
                "Tạo tài khoản mới (Template Placeholder)",
                "Form nhập liệu sẽ triển khai chi tiết ở giai đoạn nghiệp vụ",
                "Chức năng tạo tài khoản nhân sự/quản trị sẽ gọi POST /api/admin/accounts ở Backend, đảm bảo hash mật khẩu phía máy chủ và ghi nhận lịch sử phân quyền.",
                "INFO"));
        ViewDetailCommand = new RelayCommand<AccountDemoItem>(ViewAccountDetail);
        ToggleLockDemoCommand = new RelayCommand<AccountDemoItem>(ToggleAccountLockDemo);

        ApplyFilter();
    }

    public IReadOnlyList<string> RoleOptions { get; }
    public IReadOnlyList<string> StatusOptions { get; }
    public ObservableCollection<AccountDemoItem> PagedAccounts { get; } = new();

    public int TotalAccountCount => _allAccounts.Count;
    public int InternalStaffCount => _allAccounts.Count(a => a.RoleCode != "KHACH_HANG");
    public int CustomerCount => _allAccounts.Count(a => a.RoleCode == "KHACH_HANG");
    public int LockedCount => _allAccounts.Count(a => a.StatusCode == "DA_KHOA");

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                _currentPage = 1;
                ApplyFilter();
            }
        }
    }

    public string SelectedRole
    {
        get => _selectedRole;
        set
        {
            if (SetProperty(ref _selectedRole, value))
            {
                _currentPage = 1;
                ApplyFilter();
            }
        }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            if (SetProperty(ref _selectedStatus, value))
            {
                _currentPage = 1;
                ApplyFilter();
            }
        }
    }

    public int CurrentPage
    {
        get => _currentPage;
        private set => SetProperty(ref _currentPage, value);
    }

    public int TotalPages
    {
        get => _totalPages;
        private set => SetProperty(ref _totalPages, value);
    }

    public string PaginationSummary
    {
        get => _paginationSummary;
        private set => SetProperty(ref _paginationSummary, value);
    }

    public RelayCommand PreviousPageCommand { get; }
    public RelayCommand NextPageCommand { get; }
    public ICommand ResetFilterCommand { get; }
    public ICommand CreateAccountDemoCommand { get; }
    public ICommand ViewDetailCommand { get; }
    public ICommand ToggleLockDemoCommand { get; }

    private void ApplyFilter()
    {
        IEnumerable<AccountDemoItem> query = _allAccounts;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(a =>
                a.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                a.Username.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                a.Email.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedRole != "Tất cả vai trò")
            query = query.Where(a => a.RoleCode.Equals(SelectedRole, StringComparison.OrdinalIgnoreCase));

        if (SelectedStatus != "Tất cả trạng thái")
            query = query.Where(a => a.StatusCode.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));

        var filtered = query.ToList();
        TotalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
        if (CurrentPage > TotalPages) CurrentPage = TotalPages;

        var slice = filtered.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();

        PagedAccounts.Clear();
        foreach (var item in slice)
            PagedAccounts.Add(item);

        var start = filtered.Count == 0 ? 0 : ((CurrentPage - 1) * PageSize) + 1;
        var end = Math.Min(CurrentPage * PageSize, filtered.Count);
        PaginationSummary = $"Hiển thị {start} – {end} trong tổng số {filtered.Count} tài khoản (dữ liệu mẫu)";

        PreviousPageCommand.RaiseCanExecuteChanged();
        NextPageCommand.RaiseCanExecuteChanged();
        OnPropertyChanged(nameof(LockedCount));
    }

    private void GoToPage(int page)
    {
        if (page < 1 || page > TotalPages) return;
        CurrentPage = page;
        ApplyFilter();
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedRole = "Tất cả vai trò";
        _selectedStatus = "Tất cả trạng thái";
        _currentPage = 1;
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedRole));
        OnPropertyChanged(nameof(SelectedStatus));
        ApplyFilter();
    }

    private void ViewAccountDetail(AccountDemoItem? account)
    {
        if (account is null) return;
        _dialogService.ShowInfo(
            $"Chi tiết tài khoản — {account.FullName}",
            $"ID: {account.Id} • @{account.Username} (Template Preview)",
            $"Email: {account.Email}\n" +
            $"Số điện thoại: {account.Phone}\n" +
            $"Vai trò hệ thống: {account.RoleCode}\n" +
            $"Phòng / Ban trực thuộc: {account.DepartmentName}\n" +
            $"Trạng thái: {account.StatusLabel} ({account.StatusCode})\n" +
            $"Ngày tạo: {account.CreatedDate}\n\n" +
            "Bảo mật: Không hiển thị mật khẩu, password hash hay refresh token theo quy chuẩn DPV.",
            "INFO");
    }

    private void ToggleAccountLockDemo(AccountDemoItem? account)
    {
        if (account is null) return;
        var willLock = account.StatusCode == "HOAT_DONG";
        var actionLabel = willLock ? "Khóa tài khoản (Demo)" : "Mở khóa tài khoản (Demo)";

        _dialogService.ShowConfirm(
            actionLabel,
            $"Tài khoản: {account.FullName} (@{account.Username})",
            willLock
                ? "Hệ thống DPV áp dụng Soft-Lock (không xóa cứng) để giữ toàn vẹn dữ liệu. Bạn muốn mô phỏng khóa tài khoản này trên giao diện Template?"
                : "Bạn muốn mô phỏng mở khóa tài khoản này trên giao diện Template?",
            willLock ? "Xác nhận khóa (Demo)" : "Xác nhận mở (Demo)",
            () =>
            {
                account.StatusCode = willLock ? "DA_KHOA" : "HOAT_DONG";
                account.StatusLabel = willLock ? "Đã khóa" : "Hoạt động";
                ApplyFilter();
                _notificationService.Show(
                    "Cập nhật trạng thái mẫu",
                    $"Tài khoản @{account.Username} đã chuyển sang '{account.StatusLabel}' (chỉ trên dữ liệu mẫu).",
                    willLock ? "WARNING" : "SUCCESS");
            },
            willLock ? "ERROR" : "SUCCESS");
    }
}
