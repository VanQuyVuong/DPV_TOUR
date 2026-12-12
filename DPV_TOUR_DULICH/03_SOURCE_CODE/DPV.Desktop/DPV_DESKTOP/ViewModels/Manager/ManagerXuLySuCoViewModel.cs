using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerXuLySuCoViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;

    private string _searchText = string.Empty;
    private string _selectedSeverity = "Tất cả mức độ";
    private string _selectedStatus = "Tất cả trạng thái";
    private IncidentModel? _selectedIncident;
    private string _managerResolutionInput = string.Empty;

    public ManagerXuLySuCoViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate,
        string? preselectedDepartureCode = null)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;

        PageTitle = "Trung Tâm Xử Lý Sự Cố & Điều Chỉnh Lịch Trình";
        PageSubtitle = "Tiếp nhận báo cáo sự cố từ HDV hiện trường, thẩm định phương án đổi lịch trình, duyệt chi phí phát sinh và gửi thông báo đoàn.";
        Breadcrumbs = ["Quản lý tổng", "Tour riêng & Sự cố", "Xử lý sự cố"];

        SeverityOptions = ["Tất cả mức độ", "NGHIEM_TRONG", "TRUNG_BINH", "NHE"];
        StatusOptions = ["Tất cả trạng thái", "DANG_XU_LY", "DA_GIAI_QUYET"];

        ApproveScheduleChangeCommand = new RelayCommand(PromptApproveScheduleChange, () => SelectedIncident is not null && !SelectedIncident.ItineraryChangeApproved);
        RequestMoreInfoCommand = new RelayCommand(RequestMoreInfoFromGuide, () => SelectedIncident is not null);
        MarkResolvedCommand = new RelayCommand(PromptMarkResolved, () => SelectedIncident is not null && SelectedIncident.StatusCode != "DA_GIAI_QUYET");
        OpenRelatedDepartureCommand = new RelayCommand(() =>
        {
            if (SelectedIncident is not null)
                _navigate(ManagerRouteKey.DepartureDetail, SelectedIncident.DepartureCode);
        });
        ResetFilterCommand = new RelayCommand(ResetFilters);

        ApplyFilter(preselectedDepartureCode);
    }

    public IReadOnlyList<string> SeverityOptions { get; }
    public IReadOnlyList<string> StatusOptions { get; }

    public ObservableCollection<IncidentModel> FilteredIncidents { get; } = new();

    public int ActiveIncidentCount => _dataService.GetIncidents().Count(i => i.StatusCode != "DA_GIAI_QUYET");
    public int ResolvedIncidentCount => _dataService.GetIncidents().Count(i => i.StatusCode == "DA_GIAI_QUYET");
    public int ApprovedScheduleChangeCount => _dataService.GetIncidents().Count(i => i.ItineraryChangeApproved);
    public string ActiveKpiTone => ActiveIncidentCount > 0 ? "ERROR" : "SUCCESS";

    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value)) ApplyFilter(SelectedIncident?.DepartureCode); }
    }

    public string SelectedSeverity
    {
        get => _selectedSeverity;
        set { if (SetProperty(ref _selectedSeverity, value)) ApplyFilter(SelectedIncident?.DepartureCode); }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set { if (SetProperty(ref _selectedStatus, value)) ApplyFilter(SelectedIncident?.DepartureCode); }
    }

    public IncidentModel? SelectedIncident
    {
        get => _selectedIncident;
        set
        {
            if (SetProperty(ref _selectedIncident, value))
            {
                ManagerResolutionInput = value?.ResolutionNote ?? string.Empty;
                RaiseActionCanExecute();
            }
        }
    }

    public string ManagerResolutionInput
    {
        get => _managerResolutionInput;
        set => SetProperty(ref _managerResolutionInput, value);
    }

    public RelayCommand ApproveScheduleChangeCommand { get; }
    public RelayCommand RequestMoreInfoCommand { get; }
    public RelayCommand MarkResolvedCommand { get; }
    public ICommand OpenRelatedDepartureCommand { get; }
    public ICommand ResetFilterCommand { get; }

    public bool ApproveSelectedItineraryChange()
    {
        if (SelectedIncident is null) return false;

        var inc = SelectedIncident;
        inc.ItineraryChangeApproved = true;
        inc.StatusLabel = "Đã duyệt đổi lịch";
        inc.StatusTone = "INFO";
        inc.ResolutionNote = string.IsNullOrWhiteSpace(ManagerResolutionInput)
            ? $"[{DateTime.Now.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture)}] QUAN_LY_TONG đã phê duyệt phương án đổi lịch trình & trích dự toán {inc.ExtraBudgetFormatted} chăm sóc khách."
            : ManagerResolutionInput.Trim();

        ManagerResolutionInput = inc.ResolutionNote;
        RefreshMetrics();
        RaiseActionCanExecute();

        _notificationService.Show(
            "Đã phê duyệt đổi lịch trình (Demo)",
            $"Sự cố {inc.Code} ({inc.DepartureCode}): Đã duyệt phương án mới và mô phỏng phát thông báo cho HDV & khách đoàn.",
            "SUCCESS");
        return true;
    }

    public bool ResolveSelectedIncident()
    {
        if (SelectedIncident is null) return false;

        var inc = SelectedIncident;
        inc.StatusCode = "DA_GIAI_QUYET";
        inc.StatusLabel = "Đã xử lý xong";
        inc.StatusTone = "SUCCESS";
        if (!string.IsNullOrWhiteSpace(ManagerResolutionInput))
            inc.ResolutionNote = ManagerResolutionInput.Trim();

        RefreshMetrics();
        RaiseActionCanExecute();

        _notificationService.Show(
            "Đã đóng sự cố (Demo)",
            $"Sự cố {inc.Code} đã chuyển sang trạng thái DA_GIAI_QUYET.",
            "SUCCESS");
        return true;
    }

    private void PromptApproveScheduleChange()
    {
        if (SelectedIncident is null) return;
        var inc = SelectedIncident;
        _dialogService.ShowConfirm(
            $"Phê duyệt phương án đổi lịch — {inc.Code}",
            $"Đợt {inc.DepartureCode} • Dự toán phát sinh: {inc.ExtraBudgetFormatted}",
            "Xác nhận phê duyệt lịch trình điều chỉnh và mô phỏng gửi thông báo đa kênh tới HDV và hành khách trong đoàn?",
            "Phê duyệt đổi lịch (Demo)",
            () => ApproveSelectedItineraryChange(),
            "WARNING");
    }

    private void RequestMoreInfoFromGuide()
    {
        if (SelectedIncident is null) return;
        var inc = SelectedIncident;
        var stamp = DateTime.Now.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture);
        inc.ResolutionNote = $"[{stamp}] Đã gửi yêu cầu {inc.ReportedByGuide} bổ sung ảnh hiện trường & xác nhận tình trạng an toàn của hành khách.";
        ManagerResolutionInput = inc.ResolutionNote;
        _notificationService.Show(
            "Đã yêu cầu bổ sung thông tin (Demo)",
            $"Đã gửi thông báo tới {inc.ReportedByGuide} ({inc.GuidePhone}).",
            "INFO");
    }

    private void PromptMarkResolved()
    {
        if (SelectedIncident is null) return;
        var inc = SelectedIncident;
        _dialogService.ShowConfirm(
            $"Đóng sự cố — {inc.Code}",
            $"Đoàn: {inc.TourSummary}",
            "Xác nhận toàn bộ hành khách đã an toàn, lịch trình ổn định và đánh dấu sự cố này là Đã giải quyết (DA_GIAI_QUYET)?",
            "Đánh dấu đã xử lý",
            () => ResolveSelectedIncident(),
            "SUCCESS");
    }

    private void ApplyFilter(string? preferredDepartureCode)
    {
        IEnumerable<IncidentModel> query = _dataService.GetIncidents();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(i =>
                i.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.DepartureCode.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.TourSummary.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.ReportedByGuide.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.SituationSummary.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedSeverity != "Tất cả mức độ")
            query = query.Where(i => i.SeverityCode == SelectedSeverity);

        if (SelectedStatus != "Tất cả trạng thái")
            query = query.Where(i => i.StatusCode == SelectedStatus);

        FilteredIncidents.Clear();
        foreach (var item in query)
            FilteredIncidents.Add(item);

        SelectedIncident = (!string.IsNullOrWhiteSpace(preferredDepartureCode)
            ? FilteredIncidents.FirstOrDefault(i => i.DepartureCode.Equals(preferredDepartureCode, StringComparison.OrdinalIgnoreCase))
            : null) ?? FilteredIncidents.FirstOrDefault(i => i.StatusCode != "DA_GIAI_QUYET") ?? FilteredIncidents.FirstOrDefault();

        RefreshMetrics();
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedSeverity = "Tất cả mức độ";
        _selectedStatus = "Tất cả trạng thái";
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedSeverity));
        OnPropertyChanged(nameof(SelectedStatus));
        ApplyFilter(null);
    }

    private void RefreshMetrics()
    {
        OnPropertyChanged(nameof(ActiveIncidentCount));
        OnPropertyChanged(nameof(ResolvedIncidentCount));
        OnPropertyChanged(nameof(ApprovedScheduleChangeCount));
        OnPropertyChanged(nameof(ActiveKpiTone));
    }

    private void RaiseActionCanExecute()
    {
        ApproveScheduleChangeCommand.RaiseCanExecuteChanged();
        RequestMoreInfoCommand.RaiseCanExecuteChanged();
        MarkResolvedCommand.RaiseCanExecuteChanged();
    }
}
