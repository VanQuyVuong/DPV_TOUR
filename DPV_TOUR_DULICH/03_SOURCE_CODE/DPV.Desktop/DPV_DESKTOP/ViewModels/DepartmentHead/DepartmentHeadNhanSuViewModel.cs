using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadNhanSuViewModel : ViewModelBase
{
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<DepartmentStaffModel> _allStaff;

    private string _searchText = string.Empty;
    private string _statusFilter = "ALL"; // ALL | HOAT_DONG | NGHI_PHEP | DA_KHOA
    private DepartmentStaffModel? _selectedStaff;

    public DepartmentHeadNhanSuViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _notificationService = notificationService;
        _dialogService = dialogService;
        _allStaff = dataService.GetStaff().ToList();

        PageTitle = "Nhân Sự Thuộc Ban";
        PageSubtitle = "Theo dõi nhân sự, khối lượng công việc và giao việc trong phạm vi ban của bạn (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Nhân sự"];

        SetStatusFilterCommand = new RelayCommand<string>(s =>
        {
            if (!string.IsNullOrWhiteSpace(s))
                StatusFilter = s;
        });
        ViewProfileCommand = new RelayCommand<DepartmentStaffModel>(ViewProfile);
        AssignTaskCommand = new RelayCommand<DepartmentStaffModel>(AssignTask);
        RequestChangeCommand = new RelayCommand<DepartmentStaffModel>(RequestChange);
        ResetFilterCommand = new RelayCommand(() =>
        {
            SearchText = string.Empty;
            StatusFilter = "ALL";
        });

        ApplyFilter();
    }

    public ObservableCollection<DepartmentStaffModel> VisibleStaff { get; } = new();

    public int TotalCount => _allStaff.Count;
    public int ActiveCount => _allStaff.Count(s => s.StatusKey == "HOAT_DONG");
    public int OnLeaveCount => _allStaff.Count(s => s.StatusKey == "NGHI_PHEP");
    public int LockedCount => _allStaff.Count(s => s.StatusKey == "DA_KHOA");
    public string SummaryText => $"Hiển thị {VisibleStaff.Count}/{TotalCount} nhân sự";
    public bool HasNoResults => VisibleStaff.Count == 0;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (SetProperty(ref _statusFilter, value))
                ApplyFilter();
        }
    }

    public DepartmentStaffModel? SelectedStaff
    {
        get => _selectedStaff;
        set => SetProperty(ref _selectedStaff, value);
    }

    public ICommand SetStatusFilterCommand { get; }
    public ICommand ViewProfileCommand { get; }
    public ICommand AssignTaskCommand { get; }
    public ICommand RequestChangeCommand { get; }
    public ICommand ResetFilterCommand { get; }

    private void ApplyFilter()
    {
        var keyword = SearchText.Trim();
        var query = _allStaff.Where(s =>
            (StatusFilter == "ALL" || s.StatusKey == StatusFilter) &&
            (keyword.Length == 0 ||
             s.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             s.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             s.Position.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

        VisibleStaff.Clear();
        foreach (var s in query)
            VisibleStaff.Add(s);

        OnPropertyChanged(nameof(SummaryText));
        OnPropertyChanged(nameof(HasNoResults));
    }

    private void ViewProfile(DepartmentStaffModel? staff)
    {
        if (staff is null)
            return;

        _dialogService.ShowInfo(
            $"Hồ sơ nhân sự — {staff.FullName}",
            $"{staff.Code} • {staff.Position}",
            $"Email: {staff.Email}\nĐiện thoại: {staff.Phone}\nNgày vào làm: {staff.JoinDate}\nTrạng thái: {staff.StatusLabel}\nKhối lượng công việc: {staff.WorkloadPercent}%\nĐang phụ trách: {staff.CurrentFocus}",
            "INFO");
    }

    private void AssignTask(DepartmentStaffModel? staff)
    {
        if (staff is null)
            return;

        if (staff.StatusKey != "HOAT_DONG")
        {
            _notificationService.Show("Không thể giao việc", $"{staff.FullName} hiện không ở trạng thái làm việc ({staff.StatusLabel}).", "WARNING");
            return;
        }

        _notificationService.Show("Đã giao việc (mô phỏng)", $"Công việc mới đã được gửi tới {staff.FullName}.", "SUCCESS");
    }

    private void RequestChange(DepartmentStaffModel? staff)
    {
        if (staff is null)
            return;

        _dialogService.ShowConfirm(
            "Đề xuất thay đổi nhân sự",
            $"{staff.FullName} • {staff.Code}",
            "Trưởng ban không được thay đổi quyền hạn hoặc tài khoản nhân sự. Đề xuất (điều chuyển, tạm khóa...) sẽ gửi ADMIN và ở trạng thái 'Chờ phê duyệt'.",
            "Gửi đề xuất",
            () => _notificationService.Show("Đã gửi đề xuất", $"Đề xuất về {staff.FullName} đang chờ ADMIN phê duyệt (mô phỏng).", "INFO"),
            "WARNING");
    }
}
