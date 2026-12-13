using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Services;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed class AdminQuanLyPhongBanViewModel : ViewModelBase
{
    private readonly IAdminDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<DepartmentDemoItem> _allDepartments;

    private string _searchText = string.Empty;
    private string _selectedStatus = "Tất cả";
    private DepartmentDemoItem? _selectedDepartment;

    public AdminQuanLyPhongBanViewModel(
        IAdminDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;

        PageTitle = "Quản Lý Phòng Ban";
        PageSubtitle = "Quản trị cơ cấu các Ban chuyên môn, phân công Trưởng ban và xem yêu cầu thành lập Ban từ QUAN_LY_TONG.";
        Breadcrumbs = ["Quản trị hệ thống", "Quản lý phòng ban"];

        _allDepartments = _dataService.GetDepartments().ToList();
        StatusOptions = ["Tất cả", "CHINH_THUC", "CHO_PHE_DUYET"];

        ResetFilterCommand = new RelayCommand(ResetFilters);
        CreateDepartmentDemoCommand = new RelayCommand(() =>
            _dialogService.ShowInfo(
                "Thành lập Phòng / Ban mới (Template Placeholder)",
                "ADMIN có thể trực tiếp tạo phòng ban mới hoặc phê duyệt đề xuất từ QUAN_LY_TONG",
                "Form tạo phòng ban đầy đủ và kết nối API Backend sẽ được triển khai ở giai đoạn nghiệp vụ tiếp theo.",
                "INFO"));
        InspectDepartmentCommand = new RelayCommand<DepartmentDemoItem>(InspectDepartment);
        SaveSelectedDemoCommand = new RelayCommand(SaveSelectedDepartmentDemo);

        ApplyFilter();
    }

    public IReadOnlyList<string> StatusOptions { get; }
    public ObservableCollection<DepartmentDemoItem> FilteredDepartments { get; } = new();

    public int TotalCount => _allDepartments.Count;
    public int OfficialCount => _allDepartments.Count(d => d.StatusCode == "CHINH_THUC");
    public int PendingCount => _allDepartments.Count(d => d.StatusCode == "CHO_PHE_DUYET");
    public int TotalStaffCount => _allDepartments.Sum(d => d.StaffCount);

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            if (SetProperty(ref _selectedStatus, value))
                ApplyFilter();
        }
    }

    public DepartmentDemoItem? SelectedDepartment
    {
        get => _selectedDepartment;
        set => SetProperty(ref _selectedDepartment, value);
    }

    public ICommand ResetFilterCommand { get; }
    public ICommand CreateDepartmentDemoCommand { get; }
    public ICommand InspectDepartmentCommand { get; }
    public ICommand SaveSelectedDemoCommand { get; }

    private void ApplyFilter()
    {
        IEnumerable<DepartmentDemoItem> query = _allDepartments;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(d =>
                d.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.ManagerName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedStatus != "Tất cả")
            query = query.Where(d => d.StatusCode.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));

        FilteredDepartments.Clear();
        foreach (var item in query)
            FilteredDepartments.Add(item);

        if (SelectedDepartment is null || !FilteredDepartments.Contains(SelectedDepartment))
            SelectedDepartment = FilteredDepartments.FirstOrDefault();
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedStatus = "Tất cả";
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedStatus));
        ApplyFilter();
    }

    private void InspectDepartment(DepartmentDemoItem? dept)
    {
        if (dept is null) return;
        SelectedDepartment = dept;
        _dialogService.ShowInfo(
            $"Chi tiết Phòng / Ban — {dept.Code}",
            $"{dept.Name} ({dept.StatusLabel})",
            $"Khu vực: {dept.Region}\n" +
            $"Trưởng ban phụ trách: {dept.ManagerName}\n" +
            $"Quy mô: {dept.StaffCount} nhân sự ({dept.GuideCount} HDV)\n" +
            $"Số TOUR đang liên kết: {dept.ActiveTourCount}\n" +
            $"Người tạo / đề xuất: {dept.CreatedBy} ({dept.CreatedByRole})\n" +
            $"Người phê duyệt: {dept.ApprovedBy}\n\n" +
            $"Phạm vi chức năng:\n{dept.ScopeDescription}",
            "INFO");
    }

    private void SaveSelectedDepartmentDemo()
    {
        if (SelectedDepartment is null) return;
        _notificationService.Show(
            "Lưu xem trước (Demo)",
            $"Đã cập nhật thông tin mẫu của '{SelectedDepartment.Name}' trên UI (chưa kết nối Backend).",
            "SUCCESS");
    }
}
