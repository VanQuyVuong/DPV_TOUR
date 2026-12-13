using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerQuanLyYeuCauTourRiengViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;

    private string _searchText = string.Empty;
    private string _selectedStatus = "Tất cả trạng thái";
    private string _selectedDepartmentFilter = "Tất cả Ban";
    private CustomTourRequestModel? _selectedRequest;

    private string _dispatchDepartment = string.Empty;
    private string _dispatchGuide = string.Empty;
    private string _dispatchNote = string.Empty;

    public ManagerQuanLyYeuCauTourRiengViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;

        PageTitle = "Quản Lý Yêu Cầu Tour Riêng (Custom Tours)";
        PageSubtitle = "Tiếp nhận yêu cầu thiết kế đoàn riêng / MICE, phân công Ban chuyên trách khảo sát và điều phối báo giá.";
        Breadcrumbs = ["Quản lý tổng", "Tour riêng & Sự cố", "Yêu cầu Tour riêng"];

        StatusOptions = ["Tất cả trạng thái", "MOI_TAO", "DANG_XU_LY", "CHO_BAO_GIA", "DA_BAO_GIA", "HOAN_TAT"];
        DepartmentOptions = _dataService.GetDepartmentOptions();
        DepartmentFilterOptions = ["Tất cả Ban", "Chưa phân công", .. DepartmentOptions];
        GuideOptions = _dataService.GetGuideCandidates().Select(g => $"{g.FullName} ({g.Code})").ToList();

        OpenDetailCommand = new RelayCommand<CustomTourRequestModel>(r =>
        {
            var target = r ?? SelectedRequest;
            if (target is not null)
                _navigate(ManagerRouteKey.CustomTourRequestDetail, target.Code);
        });
        ConfirmDispatchCommand = new RelayCommand(PromptDispatchDepartment, () => SelectedRequest is not null);
        ResetFilterCommand = new RelayCommand(ResetFilters);

        ApplyFilter();
    }

    public IReadOnlyList<string> StatusOptions { get; }
    public IReadOnlyList<string> DepartmentOptions { get; }
    public IReadOnlyList<string> DepartmentFilterOptions { get; }
    public IReadOnlyList<string> GuideOptions { get; }

    public ObservableCollection<CustomTourRequestModel> FilteredRequests { get; } = new();

    public int TotalCount => _dataService.GetCustomTourRequests().Count;
    public int NewCount => _dataService.GetCustomTourRequests().Count(r => r.StatusCode == "MOI_TAO");
    public int PendingQuoteCount => _dataService.GetCustomTourRequests().Count(r => r.StatusCode is "DANG_XU_LY" or "CHO_BAO_GIA");
    public int QuotedOrDoneCount => _dataService.GetCustomTourRequests().Count(r => r.StatusCode is "DA_BAO_GIA" or "HOAN_TAT");

    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value)) ApplyFilter(); }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set { if (SetProperty(ref _selectedStatus, value)) ApplyFilter(); }
    }

    public string SelectedDepartmentFilter
    {
        get => _selectedDepartmentFilter;
        set { if (SetProperty(ref _selectedDepartmentFilter, value)) ApplyFilter(); }
    }

    public CustomTourRequestModel? SelectedRequest
    {
        get => _selectedRequest;
        set
        {
            if (SetProperty(ref _selectedRequest, value))
            {
                SyncDispatchFields(value);
                ConfirmDispatchCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string DispatchDepartment { get => _dispatchDepartment; set => SetProperty(ref _dispatchDepartment, value); }
    public string DispatchGuide { get => _dispatchGuide; set => SetProperty(ref _dispatchGuide, value); }
    public string DispatchNote { get => _dispatchNote; set => SetProperty(ref _dispatchNote, value); }

    public ICommand OpenDetailCommand { get; }
    public RelayCommand ConfirmDispatchCommand { get; }
    public ICommand ResetFilterCommand { get; }

    public bool DispatchSelectedToDepartment()
    {
        if (SelectedRequest is null || string.IsNullOrWhiteSpace(DispatchDepartment))
            return false;

        var req = SelectedRequest;
        req.AssignedDepartment = DispatchDepartment;
        if (!string.IsNullOrWhiteSpace(DispatchGuide))
            req.ProposedGuide = DispatchGuide;

        if (!string.IsNullOrWhiteSpace(DispatchNote))
            req.ManagerNote = DispatchNote.Trim();

        if (req.StatusCode == "MOI_TAO")
        {
            req.StatusCode = "DANG_XU_LY";
            req.StatusLabel = "Đang xử lý (Đã phân Ban)";
            req.StatusTone = "INFO";
            req.DepartmentFeedback = $"Đã chuyển yêu cầu tới {req.AssignedDepartment} để lập phương án & chiết tính giá.";
        }

        req.History.Add(new ManagerHistoryEntry(
            DateTime.Now.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture),
            "Lê Thị Lan Anh",
            "QUAN_LY_TONG",
            $"Phân công {req.AssignedDepartment} xử lý yêu cầu",
            string.IsNullOrWhiteSpace(DispatchNote) ? $"HDV đề xuất: {req.ProposedGuide}" : DispatchNote.Trim()));

        RefreshMetrics();
        _notificationService.Show(
            "Đã phân công Ban chuyên trách (Demo)",
            $"{req.Code} → {req.AssignedDepartment} (HDV đề xuất: {req.ProposedGuide}).",
            "SUCCESS");
        return true;
    }

    private void PromptDispatchDepartment()
    {
        if (SelectedRequest is null) return;
        if (string.IsNullOrWhiteSpace(DispatchDepartment))
        {
            _notificationService.Show("Thiếu thông tin phân công", "Vui lòng chọn Phòng / Ban chuyên trách trước khi xác nhận.", "WARNING");
            return;
        }

        _dialogService.ShowConfirm(
            $"Xác nhận phân công Ban — {SelectedRequest.Code}",
            $"Đoàn: {SelectedRequest.CustomerOrOrgName}",
            $"Chuyển yêu cầu tới '{DispatchDepartment}' kèm HDV đề xuất '{DispatchGuide}' để Trưởng Ban phản hồi khảo sát?",
            "Xác nhận phân công",
            () => DispatchSelectedToDepartment(),
            "INFO");
    }

    private void SyncDispatchFields(CustomTourRequestModel? req)
    {
        if (req is null)
        {
            DispatchDepartment = DepartmentOptions.FirstOrDefault() ?? string.Empty;
            DispatchGuide = GuideOptions.FirstOrDefault() ?? string.Empty;
            DispatchNote = string.Empty;
            return;
        }

        DispatchDepartment = DepartmentOptions.Contains(req.AssignedDepartment)
            ? req.AssignedDepartment
            : DepartmentOptions.FirstOrDefault() ?? string.Empty;
        DispatchGuide = GuideOptions.Contains(req.ProposedGuide)
            ? req.ProposedGuide
            : GuideOptions.FirstOrDefault() ?? string.Empty;
        DispatchNote = req.ManagerNote;
    }

    private void ApplyFilter()
    {
        IEnumerable<CustomTourRequestModel> query = _dataService.GetCustomTourRequests();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(r =>
                r.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.CustomerOrOrgName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.DestinationSummary.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.ContactPerson.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedStatus != "Tất cả trạng thái")
            query = query.Where(r => r.StatusCode == SelectedStatus);

        if (SelectedDepartmentFilter != "Tất cả Ban")
            query = query.Where(r => r.AssignedDepartment.Equals(SelectedDepartmentFilter, StringComparison.OrdinalIgnoreCase));

        FilteredRequests.Clear();
        foreach (var item in query)
            FilteredRequests.Add(item);

        if (SelectedRequest is null || !FilteredRequests.Contains(SelectedRequest))
            SelectedRequest = FilteredRequests.FirstOrDefault();

        RefreshMetrics();
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedStatus = "Tất cả trạng thái";
        _selectedDepartmentFilter = "Tất cả Ban";
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedStatus));
        OnPropertyChanged(nameof(SelectedDepartmentFilter));
        ApplyFilter();
    }

    private void RefreshMetrics()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(NewCount));
        OnPropertyChanged(nameof(PendingQuoteCount));
        OnPropertyChanged(nameof(QuotedOrDoneCount));
    }
}
