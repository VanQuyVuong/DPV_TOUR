using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerQuanLyDotKhoiHanhViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;

    private string _searchText = string.Empty;
    private string _selectedStatus = "Tất cả trạng thái";
    private bool _onlyMissingGuide;
    private ManagerDepartureModel? _selectedDeparture;

    public ManagerQuanLyDotKhoiHanhViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;

        PageTitle = "Quản Lý Đợt Khởi Hành (Departures)";
        PageSubtitle = "Giám sát lịch chạy thực tế, phân bổ ghế, giá bán theo đợt và tình trạng HDV (tách biệt với sản phẩm TOUR gốc).";
        Breadcrumbs = ["Quản lý tổng", "Đợt khởi hành", "Danh sách đợt"];

        StatusOptions = ["Tất cả trạng thái", "MO_DANG_KY", "DANG_DI", "DA_DAY", "DONG_DANG_KY", "DA_HUY"];

        CreateDepartureCommand = new RelayCommand(() => _navigate(ManagerRouteKey.CreateDeparture, null));
        OpenDetailCommand = new RelayCommand<ManagerDepartureModel>(d =>
        {
            var target = d ?? SelectedDeparture;
            if (target is not null) _navigate(ManagerRouteKey.DepartureDetail, target.Code);
        });
        OpenGuideAssignCommand = new RelayCommand(() => _navigate(ManagerRouteKey.GuideAssignment, SelectedDeparture?.Code));
        ToggleOpenCloseCommand = new RelayCommand(ToggleOpenCloseSelected);
        CancelDepartureDemoCommand = new RelayCommand(PromptCancelSelected);
        ResetFilterCommand = new RelayCommand(ResetFilters);
        ExportManifestDemoCommand = new RelayCommand(() =>
            _notificationService.Show("Xuất Manifest (Demo)", $"Đã tạo bản xem trước danh sách hành khách cho đợt {SelectedDeparture?.Code ?? "đang chọn"}.", "INFO"));

        ApplyFilter();
    }

    public IReadOnlyList<string> StatusOptions { get; }
    public ObservableCollection<ManagerDepartureModel> FilteredDepartures { get; } = new();

    public int TotalCount => _dataService.GetDepartures().Count;
    public int RunningOrOpenCount => _dataService.GetDepartures().Count(d => d.StatusCode is "DANG_DI" or "MO_DANG_KY");
    public int MissingGuideCount => _dataService.GetDepartures().Count(d => d.NeedsPrimaryGuide);
    public string AverageOccupancyText
    {
        get
        {
            var list = _dataService.GetDepartures();
            if (list.Count == 0) return "0%";
            var avg = list.Average(d => d.OccupancyPercent);
            return $"{avg:0.0}%";
        }
    }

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

    public bool OnlyMissingGuide
    {
        get => _onlyMissingGuide;
        set { if (SetProperty(ref _onlyMissingGuide, value)) ApplyFilter(); }
    }

    public ManagerDepartureModel? SelectedDeparture
    {
        get => _selectedDeparture;
        set => SetProperty(ref _selectedDeparture, value);
    }

    public ICommand CreateDepartureCommand { get; }
    public ICommand OpenDetailCommand { get; }
    public ICommand OpenGuideAssignCommand { get; }
    public ICommand ToggleOpenCloseCommand { get; }
    public ICommand CancelDepartureDemoCommand { get; }
    public ICommand ResetFilterCommand { get; }
    public ICommand ExportManifestDemoCommand { get; }

    private void ApplyFilter()
    {
        IEnumerable<ManagerDepartureModel> query = _dataService.GetDepartures();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(d =>
                d.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.TourName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                d.TourCode.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedStatus != "Tất cả trạng thái")
            query = query.Where(d => d.StatusCode == SelectedStatus);

        if (OnlyMissingGuide)
            query = query.Where(d => d.NeedsPrimaryGuide);

        FilteredDepartures.Clear();
        foreach (var item in query)
            FilteredDepartures.Add(item);

        if (SelectedDeparture is null || !FilteredDepartures.Contains(SelectedDeparture))
            SelectedDeparture = FilteredDepartures.FirstOrDefault();

        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(RunningOrOpenCount));
        OnPropertyChanged(nameof(MissingGuideCount));
        OnPropertyChanged(nameof(AverageOccupancyText));
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedStatus = "Tất cả trạng thái";
        _onlyMissingGuide = false;
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedStatus));
        OnPropertyChanged(nameof(OnlyMissingGuide));
        ApplyFilter();
    }

    private void ToggleOpenCloseSelected()
    {
        if (SelectedDeparture is null) return;
        var isClosing = SelectedDeparture.StatusCode == "MO_DANG_KY";
        SelectedDeparture.StatusCode = isClosing ? "DONG_DANG_KY" : "MO_DANG_KY";
        SelectedDeparture.StatusLabel = isClosing ? "Đóng đăng ký" : "Mở bán";
        SelectedDeparture.StatusTone = isClosing ? "NEUTRAL" : "SUCCESS";
        ApplyFilter();
        _notificationService.Show(
            "Cập nhật trạng thái đợt (Demo)",
            $"{SelectedDeparture.Code} đã chuyển sang '{SelectedDeparture.StatusLabel}'.",
            isClosing ? "WARNING" : "SUCCESS");
    }

    private void PromptCancelSelected()
    {
        if (SelectedDeparture is null) return;
        var target = SelectedDeparture;
        _dialogService.ShowConfirm(
            $"Xác nhận hủy đợt khởi hành — {target.Code}",
            "Cảnh báo nghiệp vụ (Mô phỏng)",
            $"Đợt {target.Code} hiện đã có {target.BookedSeats} chỗ đặt. Bạn muốn mô phỏng chuyển trạng thái sang DA_HUY trên giao diện Template?",
            "Xác nhận hủy (Demo)",
            () =>
            {
                target.StatusCode = "DA_HUY";
                target.StatusLabel = "Đã hủy";
                target.StatusTone = "ERROR";
                ApplyFilter();
                _notificationService.Show("Đã chuyển trạng thái hủy (Demo)", $"Đợt {target.Code} → DA_HUY.", "WARNING");
            },
            "ERROR");
    }
}
