using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerTaoTourViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;
    private readonly Action _goBack;

    private string _tourCode = "TOUR-NEW-01";
    private string _tourName = string.Empty;
    private string _selectedTourType;
    private string _selectedDepartment;
    private string _destinationsText = "Đà Nẵng • Bà Nà Hills • Hội An";
    private int _days = 3;
    private int _nights = 2;
    private string _referencePriceText = "4500000";
    private string _selectedCancellationPolicy;
    private string _description = string.Empty;
    private string _coverImagePlaceholder = "tour-cover-danang-default.jpg (Minh họa)";
    private string _validationError = string.Empty;

    public ManagerTaoTourViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate,
        Action goBack)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _goBack = goBack;

        PageTitle = "Tạo Sản Phẩm TOUR Mới";
        PageSubtitle = "Khởi tạo nội dung TOUR gốc (không gắn ngày khởi hành cụ thể). Có thể lưu nháp hoặc gửi ADMIN phê duyệt ngay.";
        Breadcrumbs = ["Quản lý tổng", "Quản lý TOUR", "Tạo TOUR mới"];

        TourTypeOptions = _dataService.GetTourTypeOptions();
        DepartmentOptions = _dataService.GetDepartmentOptions();
        CancellationPolicyOptions = _dataService.GetCancellationPolicyOptions();

        _selectedTourType = TourTypeOptions[0];
        _selectedDepartment = DepartmentOptions[0];
        _selectedCancellationPolicy = CancellationPolicyOptions[0];
        _tourCode = $"TOUR-NEW-{_dataService.GetTours().Count + 1:00}";

        SaveDraftCommand = new RelayCommand(() => SaveTour(submitForApproval: false));
        SubmitForApprovalCommand = new RelayCommand(PromptSubmitForApproval);
        CancelCommand = new RelayCommand(() => _goBack());
        FillSampleDaNangCommand = new RelayCommand(FillSampleDaNang);
    }

    public IReadOnlyList<string> TourTypeOptions { get; }
    public IReadOnlyList<string> DepartmentOptions { get; }
    public IReadOnlyList<string> CancellationPolicyOptions { get; }

    public string TourCode { get => _tourCode; set => SetProperty(ref _tourCode, value); }
    public string TourName { get => _tourName; set => SetProperty(ref _tourName, value); }
    public string SelectedTourType { get => _selectedTourType; set => SetProperty(ref _selectedTourType, value); }
    public string SelectedDepartment { get => _selectedDepartment; set => SetProperty(ref _selectedDepartment, value); }
    public string DestinationsText { get => _destinationsText; set => SetProperty(ref _destinationsText, value); }
    public int Days { get => _days; set { if (SetProperty(ref _days, value)) OnPropertyChanged(nameof(DurationPreview)); } }
    public int Nights { get => _nights; set { if (SetProperty(ref _nights, value)) OnPropertyChanged(nameof(DurationPreview)); } }
    public string ReferencePriceText { get => _referencePriceText; set => SetProperty(ref _referencePriceText, value); }
    public string SelectedCancellationPolicy { get => _selectedCancellationPolicy; set => SetProperty(ref _selectedCancellationPolicy, value); }
    public string Description { get => _description; set => SetProperty(ref _description, value); }
    public string CoverImagePlaceholder { get => _coverImagePlaceholder; set => SetProperty(ref _coverImagePlaceholder, value); }
    public string ValidationError { get => _validationError; private set => SetProperty(ref _validationError, value); }

    public string DurationPreview => $"{Days} Ngày {Nights} Đêm";

    public ICommand SaveDraftCommand { get; }
    public ICommand SubmitForApprovalCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand FillSampleDaNangCommand { get; }

    private void FillSampleDaNang()
    {
        TourName = "Đà Nẵng – Cù Lao Chàm – Phố Cổ Hội An 3N4Đ";
        SelectedTourType = TourTypeOptions[0];
        SelectedDepartment = DepartmentOptions.Last();
        DestinationsText = "Đà Nẵng • Cù Lao Chàm • Hội An • Bà Nà Hills";
        Days = 3;
        Nights = 4;
        ReferencePriceText = "5290000";
        Description = "Chương trình khám phá biển đảo miền Trung và di sản Hội An do QUAN_LY_TONG đề xuất.";
        ValidationError = string.Empty;
    }

    private bool Validate(out decimal parsedPrice)
    {
        parsedPrice = 0;
        if (string.IsNullOrWhiteSpace(TourCode) || string.IsNullOrWhiteSpace(TourName))
        {
            ValidationError = "Vui lòng nhập đầy đủ Mã TOUR và Tên sản phẩm TOUR.";
            return false;
        }
        if (Days <= 0 || Nights < 0)
        {
            ValidationError = "Số ngày phải lớn hơn 0 và số đêm không âm.";
            return false;
        }
        if (!decimal.TryParse(ReferencePriceText.Replace(".", "").Replace(",", "").Trim(), out parsedPrice) || parsedPrice <= 0)
        {
            ValidationError = "Giá tham chiếu người lớn phải là số dương hợp lệ (VNĐ).";
            return false;
        }
        ValidationError = string.Empty;
        return true;
    }

    private void PromptSubmitForApproval()
    {
        if (!Validate(out _)) return;

        _dialogService.ShowConfirm(
            $"Gửi duyệt TOUR mới — {TourCode}",
            "Quy trình QUAN_LY_TONG → ADMIN phê duyệt (Demo)",
            $"Tạo mới sản phẩm \"{TourName}\" và gửi ngay sang trạng thái CHO_DUYET để ADMIN kiểm tra phê duyệt?",
            "Tạo & Gửi duyệt",
            () => SaveTour(submitForApproval: true),
            "INFO");
    }

    private void SaveTour(bool submitForApproval)
    {
        if (!Validate(out var price)) return;

        var now = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        var destList = DestinationsText
            .Split(['•', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        var newTour = new ManagerTourModel
        {
            Code = TourCode.Trim().ToUpperInvariant(),
            Name = TourName.Trim(),
            TourType = SelectedTourType,
            DepartmentName = SelectedDepartment,
            DestinationsSummary = DestinationsText.Trim(),
            DurationText = DurationPreview,
            Days = Days,
            Nights = Nights,
            ReferenceAdultPrice = price,
            StatusCode = submitForApproval ? "CHO_DUYET" : "NHAP",
            StatusLabel = submitForApproval ? "Chờ ADMIN duyệt" : "Bản nháp",
            StatusTone = submitForApproval ? "WARNING" : "NEUTRAL",
            CreatedBy = "Lê Thị Lan Anh",
            CreatedByRole = "QUAN_LY_TONG",
            CreatedAt = now,
            SubmittedBy = submitForApproval ? $"Lê Thị Lan Anh ({now})" : "Chưa gửi duyệt",
            ApprovedBy = submitForApproval ? "Đang chờ ADMIN xem xét" : "—",
            ApprovedAt = "—",
            UpdatedAt = now,
            Description = string.IsNullOrWhiteSpace(Description) ? "Nội dung sản phẩm đang hoàn thiện." : Description.Trim(),
            CancellationPolicyName = SelectedCancellationPolicy,
            Destinations = destList,
            Itinerary = [new(1, "Ngày 1 – Khởi hành theo tuyến điểm", "08:00 – 18:00", destList.FirstOrDefault() ?? "Điểm đến chính", "Lịch trình chi tiết cập nhật tại màn hình Chi tiết TOUR.")],
            CancellationRules = [new("Trước ≥ 7 ngày", "Hoàn 100%", SelectedCancellationPolicy)],
            History =
            [
                new(now, "Lê Thị Lan Anh", "QUAN_LY_TONG", submitForApproval ? "Tạo mới & gửi duyệt lên ADMIN (CHO_DUYET)" : "Tạo mới bản nháp (NHAP)")
            ]
        };

        _dataService.AddTour(newTour);
        _notificationService.Show(
            submitForApproval ? "Đã gửi duyệt TOUR mới" : "Đã lưu bản nháp TOUR",
            $"{newTour.Code} – {newTour.Name} ({newTour.StatusLabel}) [Dữ liệu mẫu].",
            "SUCCESS");

        _navigate(ManagerRouteKey.TourDetail, newTour.Code);
    }
}
