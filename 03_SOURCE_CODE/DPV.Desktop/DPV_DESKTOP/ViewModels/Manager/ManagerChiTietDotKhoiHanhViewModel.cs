using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerChiTietDotKhoiHanhViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;
    private readonly Action _goBack;

    private string _passengerSearch = string.Empty;

    public ManagerChiTietDotKhoiHanhViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate,
        Action goBack,
        string? departureCode = null)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _goBack = goBack;

        Departure = (!string.IsNullOrWhiteSpace(departureCode)
            ? _dataService.GetDepartureByCode(departureCode)
            : null) ?? _dataService.GetDepartures().First();

        PageTitle = $"Chi Tiết Đợt Khởi Hành — {Departure.Code}";
        PageSubtitle = $"{Departure.TourName} • {Departure.DateRangeText}";
        Breadcrumbs = ["Quản lý tổng", "Đợt khởi hành", Departure.Code];

        ProgressItems = new ObservableCollection<DepartureProgressItem>(Departure.ProgressLogs);
        RelatedIncidents = new ObservableCollection<IncidentModel>(
            _dataService.GetIncidents().Where(i => i.DepartureCode.Equals(Departure.Code, StringComparison.OrdinalIgnoreCase)));

        GoBackCommand = new RelayCommand(_goBack);
        OpenParentTourCommand = new RelayCommand(() => _navigate(ManagerRouteKey.TourDetail, Departure.TourCode));
        OpenGuideAssignmentCommand = new RelayCommand(() => _navigate(ManagerRouteKey.GuideAssignment, Departure.Code));
        OpenIncidentsCommand = new RelayCommand(() => _navigate(ManagerRouteKey.IncidentManagement, Departure.Code));
        ExportManifestDemoCommand = new RelayCommand(() =>
            _notificationService.Show("Xuất Manifest (Demo)", $"Đã tạo bản Manifest gồm {Departure.Passengers.Count} hành khách mẫu cho {Departure.Code}.", "INFO"));
        ToggleRegistrationCommand = new RelayCommand(ToggleRegistrationStatus);
        RecordMilestoneDemoCommand = new RelayCommand(RecordSimulatedMilestone);

        FilterPassengers();
    }

    public ManagerDepartureModel Departure { get; }
    public ObservableCollection<PassengerManifestItem> FilteredPassengers { get; } = new();
    public ObservableCollection<DepartureProgressItem> ProgressItems { get; }
    public ObservableCollection<IncidentModel> RelatedIncidents { get; }

    public string PassengerSearch
    {
        get => _passengerSearch;
        set { if (SetProperty(ref _passengerSearch, value)) FilterPassengers(); }
    }

    public string GuideKpiTone => Departure.NeedsPrimaryGuide ? "ERROR" : "TEAL";
    public string GuideKpiSubtitle => $"HDV Phụ: {Departure.AssistantGuideName}";

    public int CompletedMilestones => ProgressItems.Count(p => p.IsDone);
    public string ProgressSummaryText => $"{CompletedMilestones}/{ProgressItems.Count} mốc";
    public string ProgressKpiSubtitle => RelatedIncidents.Count > 0
        ? $"{RelatedIncidents.Count} sự cố ghi nhận trên đợt"
        : "Không có sự cố phát sinh";

    public string SingleSupplementFormatted => $"{Departure.SingleSupplementPrice:N0} đ";
    public string InfantPriceFormatted => $"{Departure.InfantPrice:N0} đ";

    public decimal TotalPlannedExpense => Departure.Expenses.Sum(e => e.PlannedAmount);
    public decimal TotalActualExpense => Departure.Expenses.Sum(e => e.ActualAmount);
    public decimal ExpenseVariance => TotalActualExpense - TotalPlannedExpense;

    public string TotalPlannedExpenseFormatted => $"{TotalPlannedExpense:N0} đ";
    public string TotalActualExpenseFormatted => $"{TotalActualExpense:N0} đ";
    public string ExpenseVarianceFormatted => ExpenseVariance >= 0
        ? $"+{ExpenseVariance:N0} đ"
        : $"{ExpenseVariance:N0} đ";
    public string ExpenseVarianceTone => ExpenseVariance > 0 ? "WARNING" : "SUCCESS";

    public ICommand GoBackCommand { get; }
    public ICommand OpenParentTourCommand { get; }
    public ICommand OpenGuideAssignmentCommand { get; }
    public ICommand OpenIncidentsCommand { get; }
    public ICommand ExportManifestDemoCommand { get; }
    public ICommand ToggleRegistrationCommand { get; }
    public ICommand RecordMilestoneDemoCommand { get; }

    private void FilterPassengers()
    {
        IEnumerable<PassengerManifestItem> query = Departure.Passengers;
        if (!string.IsNullOrWhiteSpace(PassengerSearch))
        {
            var term = PassengerSearch.Trim();
            query = query.Where(p =>
                p.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Phone.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.IdNumber.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.CabinOrSeat.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        FilteredPassengers.Clear();
        foreach (var p in query)
            FilteredPassengers.Add(p);
    }

    private void ToggleRegistrationStatus()
    {
        var isClosing = Departure.StatusCode == "MO_DANG_KY";
        _dialogService.ShowConfirm(
            isClosing ? $"Đóng đăng ký đợt {Departure.Code}?" : $"Mở lại đăng ký đợt {Departure.Code}?",
            "Cập nhật trạng thái mở bán (Mô phỏng)",
            isClosing
                ? "Khách hàng mới sẽ tạm không thể đặt thêm chỗ trên đợt này (dữ liệu mô phỏng)."
                : "Đợt khởi hành sẽ mở lại nhận đặt chỗ từ cổng Khách hàng & Sales (dữ liệu mô phỏng).",
            isClosing ? "Đóng đăng ký" : "Mở bán lại",
            () =>
            {
                Departure.StatusCode = isClosing ? "DONG_DANG_KY" : "MO_DANG_KY";
                Departure.StatusLabel = isClosing ? "Đóng đăng ký" : "Mở bán";
                Departure.StatusTone = isClosing ? "NEUTRAL" : "SUCCESS";
                _notificationService.Show("Cập nhật đợt thành công (Demo)", $"{Departure.Code} → {Departure.StatusLabel}.", isClosing ? "WARNING" : "SUCCESS");
            },
            isClosing ? "WARNING" : "SUCCESS");
    }

    private void RecordSimulatedMilestone()
    {
        var item = new DepartureProgressItem(
            $"Cập nhật điều hành #{ProgressItems.Count + 1}",
            DateTime.Now.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture),
            "Lê Thị Lan Anh (QUAN_LY_TONG)",
            "Đã kiểm tra chéo danh sách khách, phương tiện và liên hệ HDV phụ trách (Demo).",
            true);

        Departure.ProgressLogs.Add(item);
        ProgressItems.Add(item);
        OnPropertyChanged(nameof(CompletedMilestones));
        OnPropertyChanged(nameof(ProgressSummaryText));
        _notificationService.Show("Đã ghi nhận mốc tiến độ (Demo)", $"Thêm mốc '{item.Milestone}' vào {Departure.Code}.", "SUCCESS");
    }
}
