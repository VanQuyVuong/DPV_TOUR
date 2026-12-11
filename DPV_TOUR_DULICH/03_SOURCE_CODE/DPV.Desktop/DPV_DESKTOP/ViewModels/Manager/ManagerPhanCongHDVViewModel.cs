using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerPhanCongHDVViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;

    private string _departureFilterMode = "Tất cả đợt";
    private string _guideSearchText = string.Empty;
    private string _selectedRegion = "Tất cả khu vực";
    private bool _onlyAvailableGuides;
    private ManagerDepartureModel? _selectedDeparture;

    public ManagerPhanCongHDVViewModel(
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

        PageTitle = "Phân Công Hướng Dẫn Viên (HDV)";
        PageSubtitle = "Điều phối 01 HDV Chính (bắt buộc) và HDV Phụ cho từng đợt khởi hành; tự động cảnh báo và chặn gán khi trùng lịch chạy.";
        Breadcrumbs = ["Quản lý tổng", "Đợt khởi hành & HDV", "Phân công HDV"];

        DepartureFilterOptions = ["Tất cả đợt", "Chưa có HDV chính", "Đã có HDV chính"];
        RegionOptions = ["Tất cả khu vực", "Miền Bắc", "Miền Trung", "Quốc Tế"];

        AssignPrimaryGuideCommand = new RelayCommand<GuideCandidateModel>(AssignPrimaryGuide);
        AssignAssistantGuideCommand = new RelayCommand<GuideCandidateModel>(AssignAssistantGuide);
        ClearPrimaryGuideCommand = new RelayCommand(ClearPrimaryGuide, () => SelectedDeparture is not null && !SelectedDeparture.NeedsPrimaryGuide);
        ClearAssistantGuideCommand = new RelayCommand(ClearAssistantGuide, () => SelectedDeparture is not null && !string.IsNullOrWhiteSpace(SelectedDeparture.AssistantGuideCode));
        OpenDepartureDetailCommand = new RelayCommand(() =>
        {
            if (SelectedDeparture is not null)
                _navigate(ManagerRouteKey.DepartureDetail, SelectedDeparture.Code);
        });
        ResetGuideFilterCommand = new RelayCommand(ResetGuideFilters);

        ApplyDepartureFilter(preselectedDepartureCode);
        ApplyGuideFilter();
    }

    public IReadOnlyList<string> DepartureFilterOptions { get; }
    public IReadOnlyList<string> RegionOptions { get; }

    public ObservableCollection<ManagerDepartureModel> FilteredDepartures { get; } = new();
    public ObservableCollection<GuideCandidateModel> FilteredGuides { get; } = new();

    public int UrgentNeedGuideCount => _dataService.GetDepartures().Count(d => d.NeedsPrimaryGuide);
    public int AssignedDepartureCount => _dataService.GetDepartures().Count(d => !d.NeedsPrimaryGuide);
    public int AvailableGuidesCount => _dataService.GetGuideCandidates().Count(g => g.CanAssign);
    public int ConflictGuidesCount => _dataService.GetGuideCandidates().Count(g => g.HasScheduleConflict);
    public string AvailableGuidesSummary => $"{AvailableGuidesCount}/{_dataService.GetGuideCandidates().Count} HDV";
    public string UrgentKpiTone => UrgentNeedGuideCount > 0 ? "ERROR" : "SUCCESS";

    public string DepartureFilterMode
    {
        get => _departureFilterMode;
        set { if (SetProperty(ref _departureFilterMode, value)) ApplyDepartureFilter(SelectedDeparture?.Code); }
    }

    public string GuideSearchText
    {
        get => _guideSearchText;
        set { if (SetProperty(ref _guideSearchText, value)) ApplyGuideFilter(); }
    }

    public string SelectedRegion
    {
        get => _selectedRegion;
        set { if (SetProperty(ref _selectedRegion, value)) ApplyGuideFilter(); }
    }

    public bool OnlyAvailableGuides
    {
        get => _onlyAvailableGuides;
        set { if (SetProperty(ref _onlyAvailableGuides, value)) ApplyGuideFilter(); }
    }

    public ManagerDepartureModel? SelectedDeparture
    {
        get => _selectedDeparture;
        set
        {
            if (SetProperty(ref _selectedDeparture, value))
            {
                ClearPrimaryGuideCommand.RaiseCanExecuteChanged();
                ClearAssistantGuideCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public ICommand AssignPrimaryGuideCommand { get; }
    public ICommand AssignAssistantGuideCommand { get; }
    public RelayCommand ClearPrimaryGuideCommand { get; }
    public RelayCommand ClearAssistantGuideCommand { get; }
    public ICommand OpenDepartureDetailCommand { get; }
    public ICommand ResetGuideFilterCommand { get; }

    public bool TryAssignGuide(GuideCandidateModel guide, bool asPrimary)
    {
        if (SelectedDeparture is null)
            return false;

        if (!guide.CanAssign)
        {
            _notificationService.Show(
                "Không thể phân công HDV",
                $"{guide.FullName} ({guide.Code}) đang bị trùng lịch hoặc không hoạt động. {guide.ConflictDetail}",
                "ERROR");
            return false;
        }

        if (asPrimary)
        {
            if (SelectedDeparture.AssistantGuideCode == guide.Code)
            {
                SelectedDeparture.AssistantGuideCode = string.Empty;
                SelectedDeparture.AssistantGuideName = "Chưa gán HDV phụ";
            }

            SelectedDeparture.PrimaryGuideCode = guide.Code;
            SelectedDeparture.PrimaryGuideName = guide.FullName;

            if (SelectedDeparture.StatusCode == "DA_DAY" && SelectedDeparture.StatusLabel.Contains("Chưa HDV", StringComparison.OrdinalIgnoreCase))
            {
                SelectedDeparture.StatusLabel = "Đã đầy (Sẵn sàng)";
                SelectedDeparture.StatusTone = "SUCCESS";
            }

            _notificationService.Show(
                "Đã phân công HDV Chính (Demo)",
                $"Gán {guide.FullName} ({guide.Code}) làm HDV_CHINH cho đợt {SelectedDeparture.Code}.",
                "SUCCESS");
        }
        else
        {
            if (SelectedDeparture.PrimaryGuideCode == guide.Code)
            {
                _notificationService.Show(
                    "Trùng vai trò trên cùng đợt",
                    $"{guide.FullName} hiện đang là HDV Chính của đợt {SelectedDeparture.Code}. Vui lòng chọn HDV khác cho vai trò HDV Phụ.",
                    "WARNING");
                return false;
            }

            SelectedDeparture.AssistantGuideCode = guide.Code;
            SelectedDeparture.AssistantGuideName = guide.FullName;
            _notificationService.Show(
                "Đã phân công HDV Phụ (Demo)",
                $"Gán {guide.FullName} ({guide.Code}) làm HDV_PHU cho đợt {SelectedDeparture.Code}.",
                "INFO");
        }

        RefreshMetrics();
        ClearPrimaryGuideCommand.RaiseCanExecuteChanged();
        ClearAssistantGuideCommand.RaiseCanExecuteChanged();
        return true;
    }

    private void AssignPrimaryGuide(GuideCandidateModel? guide)
    {
        if (guide is null || SelectedDeparture is null) return;

        if (!guide.CanAssign)
        {
            TryAssignGuide(guide, asPrimary: true);
            return;
        }

        if (!SelectedDeparture.NeedsPrimaryGuide && SelectedDeparture.PrimaryGuideCode != guide.Code)
        {
            var dep = SelectedDeparture;
            _dialogService.ShowConfirm(
                $"Thay đổi HDV Chính — {dep.Code}",
                $"Đợt hiện đang do {dep.PrimaryGuideName} ({dep.PrimaryGuideCode}) phụ trách",
                $"Mỗi đợt khởi hành chỉ có duy nhất 01 HDV_CHINH. Xác nhận thay thế bằng {guide.FullName} ({guide.Code}) trên giao diện mô phỏng?",
                "Xác nhận thay HDV Chính",
                () => TryAssignGuide(guide, asPrimary: true),
                "WARNING");
            return;
        }

        TryAssignGuide(guide, asPrimary: true);
    }

    private void AssignAssistantGuide(GuideCandidateModel? guide)
    {
        if (guide is null || SelectedDeparture is null) return;
        TryAssignGuide(guide, asPrimary: false);
    }

    private void ClearPrimaryGuide()
    {
        if (SelectedDeparture is null || SelectedDeparture.NeedsPrimaryGuide) return;
        var dep = SelectedDeparture;
        var oldGuide = dep.PrimaryGuideName;
        _dialogService.ShowConfirm(
            $"Gỡ HDV Chính khỏi đợt {dep.Code}?",
            "Xác nhận điều chỉnh phân công (Demo)",
            $"Gỡ {oldGuide} khỏi vị trí HDV Chính sẽ khiến đợt {dep.Code} quay về trạng thái cần bổ sung HDV gấp.",
            "Gỡ phân công",
            () =>
            {
                dep.PrimaryGuideCode = string.Empty;
                dep.PrimaryGuideName = "Chưa gán HDV chính";
                RefreshMetrics();
                ClearPrimaryGuideCommand.RaiseCanExecuteChanged();
                _notificationService.Show("Đã gỡ HDV Chính (Demo)", $"Đợt {dep.Code} hiện chưa có HDV Chính.", "WARNING");
            },
            "WARNING");
    }

    private void ClearAssistantGuide()
    {
        if (SelectedDeparture is null || string.IsNullOrWhiteSpace(SelectedDeparture.AssistantGuideCode)) return;
        var oldGuide = SelectedDeparture.AssistantGuideName;
        SelectedDeparture.AssistantGuideCode = string.Empty;
        SelectedDeparture.AssistantGuideName = "Chưa gán HDV phụ";
        ClearAssistantGuideCommand.RaiseCanExecuteChanged();
        _notificationService.Show("Đã gỡ HDV Phụ (Demo)", $"Đã gỡ {oldGuide} khỏi đợt {SelectedDeparture.Code}.", "INFO");
    }

    private void ApplyDepartureFilter(string? preferredCode)
    {
        IEnumerable<ManagerDepartureModel> query = _dataService.GetDepartures();

        query = DepartureFilterMode switch
        {
            "Chưa có HDV chính" => query.Where(d => d.NeedsPrimaryGuide),
            "Đã có HDV chính" => query.Where(d => !d.NeedsPrimaryGuide),
            _ => query
        };

        FilteredDepartures.Clear();
        foreach (var dep in query)
            FilteredDepartures.Add(dep);

        SelectedDeparture = (!string.IsNullOrWhiteSpace(preferredCode)
            ? FilteredDepartures.FirstOrDefault(d => d.Code.Equals(preferredCode, StringComparison.OrdinalIgnoreCase))
            : null) ?? FilteredDepartures.FirstOrDefault(d => d.NeedsPrimaryGuide) ?? FilteredDepartures.FirstOrDefault();

        RefreshMetrics();
    }

    private void ApplyGuideFilter()
    {
        IEnumerable<GuideCandidateModel> query = _dataService.GetGuideCandidates();

        if (!string.IsNullOrWhiteSpace(GuideSearchText))
        {
            var term = GuideSearchText.Trim();
            query = query.Where(g =>
                g.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Specialties.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                g.Languages.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedRegion != "Tất cả khu vực")
            query = query.Where(g => g.Region.Equals(SelectedRegion, StringComparison.OrdinalIgnoreCase));

        if (OnlyAvailableGuides)
            query = query.Where(g => g.CanAssign);

        FilteredGuides.Clear();
        foreach (var g in query)
            FilteredGuides.Add(g);
    }

    private void ResetGuideFilters()
    {
        _guideSearchText = string.Empty;
        _selectedRegion = "Tất cả khu vực";
        _onlyAvailableGuides = false;
        OnPropertyChanged(nameof(GuideSearchText));
        OnPropertyChanged(nameof(SelectedRegion));
        OnPropertyChanged(nameof(OnlyAvailableGuides));
        ApplyGuideFilter();
    }

    private void RefreshMetrics()
    {
        OnPropertyChanged(nameof(UrgentNeedGuideCount));
        OnPropertyChanged(nameof(AssignedDepartureCount));
        OnPropertyChanged(nameof(AvailableGuidesCount));
        OnPropertyChanged(nameof(ConflictGuidesCount));
        OnPropertyChanged(nameof(AvailableGuidesSummary));
        OnPropertyChanged(nameof(UrgentKpiTone));
    }
}
