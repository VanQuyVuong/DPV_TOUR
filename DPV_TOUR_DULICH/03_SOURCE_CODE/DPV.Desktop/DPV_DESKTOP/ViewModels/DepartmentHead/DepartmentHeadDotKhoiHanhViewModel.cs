using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadDotKhoiHanhViewModel : ViewModelBase
{
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<DepartmentDepartureModel> _allDepartures;

    private string _searchText = string.Empty;
    private string _assignmentFilter = "ALL"; // ALL | THIEU_HDV | CHO_PHE_DUYET | DA_PHAN_CONG
    private DepartmentDepartureModel? _selectedDeparture;
    private DepartmentGuideModel? _selectedGuide;

    public DepartmentHeadDotKhoiHanhViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _notificationService = notificationService;
        _dialogService = dialogService;
        _allDepartures = dataService.GetDepartures().ToList();

        PageTitle = "Đợt Khởi Hành & Phân Công HDV";
        PageSubtitle = "Theo dõi đợt khởi hành của ban và đề xuất phân công hướng dẫn viên. Phân công cần Quản lý tổng phê duyệt (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Đợt khởi hành"];

        foreach (var guide in dataService.GetGuides().Where(g => g.AvailabilityKey == "SAN_SANG"))
            AvailableGuides.Add(guide);

        SetAssignmentFilterCommand = new RelayCommand<string>(f =>
        {
            if (!string.IsNullOrWhiteSpace(f))
                AssignmentFilter = f;
        });
        SelectDepartureCommand = new RelayCommand<DepartmentDepartureModel>(d =>
        {
            SelectedDeparture = d;
            SelectedGuide = null;
        });
        SubmitAssignmentCommand = new RelayCommand(SubmitAssignment, () => SelectedDeparture is not null && SelectedGuide is not null);
        CancelProposalCommand = new RelayCommand<DepartmentDepartureModel>(CancelProposal);
        ClosePanelCommand = new RelayCommand(() =>
        {
            SelectedDeparture = null;
            SelectedGuide = null;
        });
        ResetFilterCommand = new RelayCommand(() =>
        {
            SearchText = string.Empty;
            AssignmentFilter = "ALL";
        });

        ApplyFilter();
    }

    public ObservableCollection<DepartmentDepartureModel> VisibleDepartures { get; } = new();
    public ObservableCollection<DepartmentGuideModel> AvailableGuides { get; } = new();

    public int TotalCount => _allDepartures.Count;
    public int MissingGuideCount => _allDepartures.Count(d => d.AssignmentKey == "THIEU_HDV");
    public int PendingApprovalCount => _allDepartures.Count(d => d.AssignmentKey == "CHO_PHE_DUYET");
    public int AssignedCount => _allDepartures.Count(d => d.AssignmentKey == "DA_PHAN_CONG");
    public string SummaryText => $"Hiển thị {VisibleDepartures.Count}/{TotalCount} đợt khởi hành";
    public bool HasNoResults => VisibleDepartures.Count == 0;
    public bool IsPanelOpen => SelectedDeparture is not null;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string AssignmentFilter
    {
        get => _assignmentFilter;
        set
        {
            if (SetProperty(ref _assignmentFilter, value))
                ApplyFilter();
        }
    }

    public DepartmentDepartureModel? SelectedDeparture
    {
        get => _selectedDeparture;
        set
        {
            if (SetProperty(ref _selectedDeparture, value))
            {
                OnPropertyChanged(nameof(IsPanelOpen));
                SubmitAssignmentCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DepartmentGuideModel? SelectedGuide
    {
        get => _selectedGuide;
        set
        {
            if (SetProperty(ref _selectedGuide, value))
                SubmitAssignmentCommand.RaiseCanExecuteChanged();
        }
    }

    public ICommand SetAssignmentFilterCommand { get; }
    public ICommand SelectDepartureCommand { get; }
    public RelayCommand SubmitAssignmentCommand { get; }
    public ICommand CancelProposalCommand { get; }
    public ICommand ClosePanelCommand { get; }
    public ICommand ResetFilterCommand { get; }

    private void ApplyFilter()
    {
        var keyword = SearchText.Trim();
        var query = _allDepartures.Where(d =>
            (AssignmentFilter == "ALL" || d.AssignmentKey == AssignmentFilter) &&
            (keyword.Length == 0 ||
             d.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             d.TourName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             d.GuideName.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

        VisibleDepartures.Clear();
        foreach (var d in query)
            VisibleDepartures.Add(d);

        OnPropertyChanged(nameof(SummaryText));
        OnPropertyChanged(nameof(HasNoResults));
    }

    private void RefreshCounters()
    {
        OnPropertyChanged(nameof(MissingGuideCount));
        OnPropertyChanged(nameof(PendingApprovalCount));
        OnPropertyChanged(nameof(AssignedCount));
        ApplyFilter();
    }

    private void SubmitAssignment()
    {
        var departure = SelectedDeparture;
        var guide = SelectedGuide;
        if (departure is null || guide is null)
            return;

        _dialogService.ShowConfirm(
            "Gửi đề xuất phân công HDV",
            $"{departure.Code} • {departure.TourName}",
            $"Đề xuất phân công {guide.FullName} (★ {guide.Rating:0.0}, {guide.Languages}) cho đợt khởi hành {departure.StartDate}.\n\nĐề xuất sẽ ở trạng thái 'Chờ phê duyệt' cho đến khi Quản lý tổng xác nhận.",
            "Gửi phê duyệt",
            () =>
            {
                departure.SetAssignment("CHO_PHE_DUYET", "Chờ phê duyệt", "WARNING", guide.FullName);
                _notificationService.Show("Đã gửi đề xuất", $"{guide.FullName} → {departure.Code} đang chờ Quản lý tổng phê duyệt (mô phỏng).", "INFO");
                SelectedDeparture = null;
                SelectedGuide = null;
                RefreshCounters();
            },
            "WARNING");
    }

    private void CancelProposal(DepartmentDepartureModel? departure)
    {
        if (departure is null || departure.AssignmentKey != "CHO_PHE_DUYET")
            return;

        departure.SetAssignment("THIEU_HDV", "Thiếu HDV", "ERROR", string.Empty);
        _notificationService.Show("Đã hủy đề xuất", $"Đề xuất phân công cho {departure.Code} đã được thu hồi.", "SUCCESS");
        RefreshCounters();
    }
}
