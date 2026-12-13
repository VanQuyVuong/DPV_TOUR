using System.Globalization;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerTaoDotKhoiHanhViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;
    private readonly Action _goBack;

    private ManagerTourModel? _selectedTour;
    private string _departureCode = string.Empty;
    private string _region = "Miền Trung";
    private DateTime _startDate = new(2026, 12, 28);
    private DateTime _endDate = new(2026, 12, 31);
    private string _pickupTime = "07:30";
    private string _pickupPoint = "Sân bay Quốc tế Đà Nẵng – Cổng Ga Đến Quốc Nội";
    private string _transportInfo = "Xe du lịch 35 chỗ đời mới (Đang khóa lịch nhà xe đối tác)";
    private string _hotelOrCruiseInfo = "Khách sạn 5★ đối tác khu vực trung tâm (15 phòng Deluxe)";
    private string _requiredGuideQualification = "Thẻ HDV Nội địa còn hạn + kinh nghiệm tuyến";
    private string _maxCapacityText = "30";
    private string _minCapacityText = "12";
    private string _adultPriceText = "5490000";
    private string _childPriceText = "4150000";
    private string _infantPriceText = "200000";
    private string _singleSupplementText = "1500000";
    private string _estimatedCostText = "118000000";
    private string _managerNote = string.Empty;
    private string _validationError = string.Empty;

    public ManagerTaoDotKhoiHanhViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate,
        Action goBack,
        string? preselectedTourCode = null)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _goBack = goBack;

        PageTitle = "Tạo Đợt Khởi Hành Mới";
        PageSubtitle = "Lập lịch chạy thực tế, ma trận giá bán, phân bổ chỗ và dự phóng tài chính cho một đợt khởi hành cụ thể của sản phẩm TOUR.";
        Breadcrumbs = ["Quản lý tổng", "Đợt khởi hành", "Tạo đợt mới"];

        TourOptions = _dataService.GetTours();
        RegionOptions = ["Miền Bắc", "Miền Trung", "Miền Nam", "Quốc Tế"];

        SaveDraftCommand = new RelayCommand(() => SaveDeparture(publishImmediately: false));
        PublishDepartureCommand = new RelayCommand(() => SaveDeparture(publishImmediately: true));
        CancelCommand = new RelayCommand(_goBack);

        var initialTour = !string.IsNullOrWhiteSpace(preselectedTourCode)
            ? _dataService.GetTourByCode(preselectedTourCode)
            : TourOptions.FirstOrDefault(t => t.StatusCode is "CONG_KHAI" or "DA_DUYET") ?? TourOptions.FirstOrDefault();

        SelectedTour = initialTour;
    }

    public IReadOnlyList<ManagerTourModel> TourOptions { get; }
    public IReadOnlyList<string> RegionOptions { get; }

    public ManagerTourModel? SelectedTour
    {
        get => _selectedTour;
        set
        {
            if (SetProperty(ref _selectedTour, value) && value is not null)
            {
                ApplyDefaultsFromTour(value);
                OnPropertyChanged(nameof(SelectedTourStatusWarning));
                OnPropertyChanged(nameof(HasTourStatusWarning));
            }
        }
    }

    public bool HasTourStatusWarning => SelectedTour is not null && SelectedTour.StatusCode is not ("CONG_KHAI" or "DA_DUYET");

    public string SelectedTourStatusWarning => SelectedTour is null
        ? string.Empty
        : HasTourStatusWarning
            ? $"Lưu ý nghiệp vụ: Sản phẩm {SelectedTour.Code} đang ở trạng thái '{SelectedTour.StatusLabel}'. Đợt khởi hành nên lưu ở dạng Nháp và chỉ mở bán chính thức sau khi ADMIN phê duyệt TOUR gốc."
            : string.Empty;

    public string DepartureCode { get => _departureCode; set => SetProperty(ref _departureCode, value); }
    public string Region { get => _region; set => SetProperty(ref _region, value); }

    public DateTime StartDate
    {
        get => _startDate;
        set
        {
            if (SetProperty(ref _startDate, value))
            {
                if (SelectedTour is not null && SelectedTour.Days > 0)
                    EndDate = value.AddDays(Math.Max(1, SelectedTour.Days - 1));
                OnPropertyChanged(nameof(DateSummaryPreview));
            }
        }
    }

    public DateTime EndDate
    {
        get => _endDate;
        set
        {
            if (SetProperty(ref _endDate, value))
                OnPropertyChanged(nameof(DateSummaryPreview));
        }
    }

    public string PickupTime { get => _pickupTime; set => SetProperty(ref _pickupTime, value); }
    public string PickupPoint { get => _pickupPoint; set => SetProperty(ref _pickupPoint, value); }
    public string TransportInfo { get => _transportInfo; set => SetProperty(ref _transportInfo, value); }
    public string HotelOrCruiseInfo { get => _hotelOrCruiseInfo; set => SetProperty(ref _hotelOrCruiseInfo, value); }
    public string RequiredGuideQualification { get => _requiredGuideQualification; set => SetProperty(ref _requiredGuideQualification, value); }

    public string MaxCapacityText
    {
        get => _maxCapacityText;
        set { if (SetProperty(ref _maxCapacityText, value)) NotifyFinancialChanges(); }
    }

    public string MinCapacityText
    {
        get => _minCapacityText;
        set { if (SetProperty(ref _minCapacityText, value)) NotifyFinancialChanges(); }
    }

    public string AdultPriceText
    {
        get => _adultPriceText;
        set { if (SetProperty(ref _adultPriceText, value)) NotifyFinancialChanges(); }
    }

    public string ChildPriceText
    {
        get => _childPriceText;
        set => SetProperty(ref _childPriceText, value);
    }

    public string InfantPriceText
    {
        get => _infantPriceText;
        set => SetProperty(ref _infantPriceText, value);
    }

    public string SingleSupplementText
    {
        get => _singleSupplementText;
        set => SetProperty(ref _singleSupplementText, value);
    }

    public string EstimatedCostText
    {
        get => _estimatedCostText;
        set { if (SetProperty(ref _estimatedCostText, value)) NotifyFinancialChanges(); }
    }

    public string ManagerNote { get => _managerNote; set => SetProperty(ref _managerNote, value); }
    public string ValidationError { get => _validationError; set => SetProperty(ref _validationError, value); }

    public string DateSummaryPreview => $"{StartDate:dd/MM/yyyy} – {EndDate:dd/MM/yyyy} ({Math.Max(1, (EndDate.Date - StartDate.Date).Days + 1)} ngày)";

    public decimal ProjectedMaxRevenue => ParseInt(MaxCapacityText) * ParseDecimal(AdultPriceText);
    public decimal ProjectedMinRevenue => ParseInt(MinCapacityText) * ParseDecimal(AdultPriceText);
    public decimal ParsedEstimatedCost => ParseDecimal(EstimatedCostText);
    public decimal ProjectedGrossProfit => ProjectedMaxRevenue - ParsedEstimatedCost;
    public double ProjectedMarginPercent => ProjectedMaxRevenue <= 0 ? 0 : Math.Round((double)(ProjectedGrossProfit / ProjectedMaxRevenue * 100m), 1);

    public string ProjectedMaxRevenueFormatted => $"{ProjectedMaxRevenue:N0} đ";
    public string ProjectedMinRevenueFormatted => $"{ProjectedMinRevenue:N0} đ";
    public string ParsedEstimatedCostFormatted => $"{ParsedEstimatedCost:N0} đ";
    public string ProjectedGrossProfitFormatted => $"{ProjectedGrossProfit:N0} đ";
    public string ProjectedMarginBadge => $"{ProjectedMarginPercent:0.0}% biên lợi nhuận";
    public string MarginTone => ProjectedMarginPercent >= 20 ? "SUCCESS" : ProjectedMarginPercent >= 10 ? "WARNING" : "ERROR";

    public ICommand SaveDraftCommand { get; }
    public ICommand PublishDepartureCommand { get; }
    public ICommand CancelCommand { get; }

    private void ApplyDefaultsFromTour(ManagerTourModel tour)
    {
        var suffix = (_dataService.GetDepartures().Count + 10).ToString(CultureInfo.InvariantCulture);
        var codeTag = tour.Code.Contains("DN", StringComparison.OrdinalIgnoreCase) ? "DN"
            : tour.Code.Contains("QN", StringComparison.OrdinalIgnoreCase) ? "QN"
            : tour.Code.Contains("12", StringComparison.OrdinalIgnoreCase) ? "JP"
            : "HL";

        DepartureCode = $"DPV-DEP-2026-{codeTag}{suffix}";
        Region = tour.TourType.Contains("Quốc Tế", StringComparison.OrdinalIgnoreCase) ? "Quốc Tế"
            : tour.DestinationsSummary.Contains("Đà Nẵng", StringComparison.OrdinalIgnoreCase) || tour.DestinationsSummary.Contains("Hội An", StringComparison.OrdinalIgnoreCase) ? "Miền Trung"
            : "Miền Bắc";

        EndDate = StartDate.AddDays(Math.Max(1, tour.Days - 1));
        MaxCapacityText = tour.MaxGuests.ToString(CultureInfo.InvariantCulture);
        MinCapacityText = tour.MinGuests.ToString(CultureInfo.InvariantCulture);
        AdultPriceText = Math.Round(tour.ReferenceAdultPrice).ToString(CultureInfo.InvariantCulture);
        ChildPriceText = Math.Round(tour.ReferenceAdultPrice * 0.75m).ToString(CultureInfo.InvariantCulture);
        InfantPriceText = tour.ReferenceAdultPrice >= 10_000_000m ? "3500000" : "200000";
        SingleSupplementText = tour.ReferenceAdultPrice >= 10_000_000m ? "5500000" : "1200000";
        EstimatedCostText = Math.Round(tour.MaxGuests * tour.ReferenceAdultPrice * 0.72m).ToString(CultureInfo.InvariantCulture);
        NotifyFinancialChanges();
    }

    private void NotifyFinancialChanges()
    {
        OnPropertyChanged(nameof(ProjectedMaxRevenue));
        OnPropertyChanged(nameof(ProjectedMinRevenue));
        OnPropertyChanged(nameof(ParsedEstimatedCost));
        OnPropertyChanged(nameof(ProjectedGrossProfit));
        OnPropertyChanged(nameof(ProjectedMarginPercent));
        OnPropertyChanged(nameof(ProjectedMaxRevenueFormatted));
        OnPropertyChanged(nameof(ProjectedMinRevenueFormatted));
        OnPropertyChanged(nameof(ParsedEstimatedCostFormatted));
        OnPropertyChanged(nameof(ProjectedGrossProfitFormatted));
        OnPropertyChanged(nameof(ProjectedMarginBadge));
        OnPropertyChanged(nameof(MarginTone));
    }

    private void SaveDeparture(bool publishImmediately)
    {
        ValidationError = string.Empty;

        if (SelectedTour is null)
        {
            ValidationError = "Vui lòng chọn sản phẩm TOUR gốc cho đợt khởi hành.";
            return;
        }

        if (string.IsNullOrWhiteSpace(DepartureCode))
        {
            ValidationError = "Mã đợt khởi hành không được để trống.";
            return;
        }

        if (_dataService.GetDepartureByCode(DepartureCode.Trim()) is not null)
        {
            ValidationError = $"Mã đợt khởi hành '{DepartureCode.Trim()}' đã tồn tại trong dữ liệu demo.";
            return;
        }

        if (EndDate.Date < StartDate.Date)
        {
            ValidationError = "Ngày kết thúc phải lớn hơn hoặc bằng ngày khởi hành.";
            return;
        }

        var maxCap = ParseInt(MaxCapacityText);
        var minCap = ParseInt(MinCapacityText);
        if (maxCap <= 0 || minCap <= 0 || minCap > maxCap)
        {
            ValidationError = "Số chỗ tối đa và tối thiểu không hợp lệ (cần: 0 < Tối thiểu ≤ Tối đa).";
            return;
        }

        var adultPrice = ParseDecimal(AdultPriceText);
        if (adultPrice <= 0)
        {
            ValidationError = "Giá bán người lớn phải lớn hơn 0 VNĐ.";
            return;
        }

        if (publishImmediately && HasTourStatusWarning)
        {
            _dialogService.ShowConfirm(
                "Xác nhận mở bán đợt cho TOUR chưa duyệt (Demo)",
                $"TOUR {SelectedTour.Code} hiện ở trạng thái {SelectedTour.StatusLabel}",
                "Theo quy trình chuẩn, đợt khởi hành chỉ mở đăng ký sau khi TOUR gốc được ADMIN phê duyệt. Bạn vẫn muốn mô phỏng tạo đợt ở trạng thái Mở bán?",
                "Vẫn tạo (Demo)",
                () => CommitDeparture(publishImmediately: true, maxCap, minCap, adultPrice),
                "WARNING");
            return;
        }

        CommitDeparture(publishImmediately, maxCap, minCap, adultPrice);
    }

    private void CommitDeparture(bool publishImmediately, int maxCap, int minCap, decimal adultPrice)
    {
        var tour = SelectedTour!;
        var newDeparture = new ManagerDepartureModel
        {
            Code = DepartureCode.Trim().ToUpperInvariant(),
            TourCode = tour.Code,
            TourName = tour.Name,
            DepartmentName = tour.DepartmentName,
            Region = Region,
            StartDate = StartDate.Date,
            EndDate = EndDate.Date,
            PickupTime = string.IsNullOrWhiteSpace(PickupTime) ? "07:30" : PickupTime.Trim(),
            PickupPoint = string.IsNullOrWhiteSpace(PickupPoint) ? "Điểm hẹn trung tâm" : PickupPoint.Trim(),
            TransportInfo = string.IsNullOrWhiteSpace(TransportInfo) ? "Xe du lịch tiêu chuẩn" : TransportInfo.Trim(),
            HotelOrCruiseInfo = string.IsNullOrWhiteSpace(HotelOrCruiseInfo) ? "Lưu trú tiêu chuẩn đối tác" : HotelOrCruiseInfo.Trim(),
            MaxCapacity = maxCap,
            MinCapacity = minCap,
            BookedSeats = 0,
            AdultPrice = adultPrice,
            ChildPrice = ParseDecimal(ChildPriceText),
            InfantPrice = ParseDecimal(InfantPriceText),
            SingleSupplementPrice = ParseDecimal(SingleSupplementText),
            EstimatedCost = ParseDecimal(EstimatedCostText),
            StatusCode = publishImmediately ? "MO_DANG_KY" : "DONG_DANG_KY",
            StatusLabel = publishImmediately ? "Mở bán" : "Nháp / Chưa mở bán",
            StatusTone = publishImmediately ? "SUCCESS" : "NEUTRAL",
            RequiredGuideQualification = string.IsNullOrWhiteSpace(RequiredGuideQualification) ? "Thẻ HDV còn hạn" : RequiredGuideQualification.Trim(),
            ManagerNote = string.IsNullOrWhiteSpace(ManagerNote) ? "Đợt khởi hành mới lập từ giao diện QUAN_LY_TONG (Demo)." : ManagerNote.Trim(),
            Checklist =
            [
                new("Chốt dịch vụ vận chuyển & lưu trú", "Cần xác nhận trước ngày khởi hành 5 ngày", false),
                new("Phân công HDV Chính", "Chưa phân công — mở màn hình Phân công HDV", false)
            ],
            ProgressLogs =
            [
                new("Khởi tạo đợt khởi hành", DateTime.Now.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture), "Lê Thị Lan Anh (QUAN_LY_TONG)", publishImmediately ? "Đã mở bán trên cổng đặt chỗ (Demo)." : "Lưu nháp nội bộ.", true)
            ],
            Expenses =
            [
                new("Dự toán chi phí vận hành tổng", "Khối Điều hành DPV", ParseDecimal(EstimatedCostText), 0m, "Dự toán ban đầu")
            ]
        };

        _dataService.AddDeparture(newDeparture);
        _notificationService.Show(
            publishImmediately ? "Đã mở bán đợt khởi hành (Demo)" : "Đã lưu nháp đợt khởi hành (Demo)",
            $"{newDeparture.Code} thuộc {tour.Code} ({newDeparture.DateRangeText}).",
            publishImmediately ? "SUCCESS" : "INFO");

        _navigate(ManagerRouteKey.DepartureDetail, newDeparture.Code);
    }

    private static int ParseInt(string text)
        => int.TryParse(text?.Replace(".", "").Replace(",", "").Trim(), out var v) ? Math.Max(0, v) : 0;

    private static decimal ParseDecimal(string text)
        => decimal.TryParse(text?.Replace(".", "").Replace(",", "").Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? Math.Max(0m, v) : 0m;
}
