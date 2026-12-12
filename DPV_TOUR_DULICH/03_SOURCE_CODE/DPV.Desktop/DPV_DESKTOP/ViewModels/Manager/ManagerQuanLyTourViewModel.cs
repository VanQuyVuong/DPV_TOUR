using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerQuanLyTourViewModel : ViewModelBase
{
    private const int PageSize = 5;

    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;

    private string _searchText = string.Empty;
    private string _selectedTourType = "Tất cả loại Tour";
    private string _selectedStatus = "Tất cả trạng thái";
    private int _currentPage = 1;
    private int _totalPages = 1;
    private string _paginationSummary = string.Empty;
    private ManagerTourModel? _selectedTour;

    public ManagerQuanLyTourViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;

        PageTitle = "Quản Lý Sản Phẩm TOUR";
        PageSubtitle = "Quản lý danh mục sản phẩm TOUR gốc (tách biệt hoàn toàn với Đợt khởi hành). Gửi duyệt TOUR bản nháp lên ADMIN.";
        Breadcrumbs = ["Quản lý tổng", "Sản phẩm TOUR", "Danh sách TOUR"];

        TourTypeOptions = ["Tất cả loại Tour", .. _dataService.GetTourTypeOptions()];
        StatusOptions = ["Tất cả trạng thái", "NHAP", "CHO_DUYET", "DA_DUYET", "TU_CHOI", "CONG_KHAI", "NGUNG_BAN"];

        CreateTourCommand = new RelayCommand(() => _navigate(ManagerRouteKey.CreateTour, null));
        OpenTourDetailCommand = new RelayCommand<ManagerTourModel>(t =>
        {
            var target = t ?? SelectedTour;
            if (target is not null) _navigate(ManagerRouteKey.TourDetail, target.Code);
        });
        CreateDepartureForTourCommand = new RelayCommand<ManagerTourModel>(t =>
        {
            var target = t ?? SelectedTour;
            if (target is not null) _navigate(ManagerRouteKey.CreateDeparture, target.Code);
        });
        SubmitForApprovalCommand = new RelayCommand<ManagerTourModel>(SubmitTourForApproval);
        ResetFilterCommand = new RelayCommand(ResetFilters);
        PreviousPageCommand = new RelayCommand(() => GoToPage(CurrentPage - 1), () => CurrentPage > 1);
        NextPageCommand = new RelayCommand(() => GoToPage(CurrentPage + 1), () => CurrentPage < TotalPages);
        ExportDemoCommand = new RelayCommand(() =>
            _notificationService.Show("Xuất danh sách TOUR (Demo)", "Đã xuất bản xem trước danh mục TOUR (mô phỏng).", "INFO"));

        ApplyFilter();
    }

    public IReadOnlyList<string> TourTypeOptions { get; }
    public IReadOnlyList<string> StatusOptions { get; }
    public ObservableCollection<ManagerTourModel> PagedTours { get; } = new();

    public int TotalTourCount => _dataService.GetTours().Count;
    public int PublishedTourCount => _dataService.GetTours().Count(t => t.StatusCode == "CONG_KHAI");
    public int PendingTourCount => _dataService.GetTours().Count(t => t.StatusCode == "CHO_DUYET");
    public int DraftOrRejectedCount => _dataService.GetTours().Count(t => t.StatusCode is "NHAP" or "TU_CHOI");

    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value)) { _currentPage = 1; ApplyFilter(); } }
    }

    public string SelectedTourType
    {
        get => _selectedTourType;
        set { if (SetProperty(ref _selectedTourType, value)) { _currentPage = 1; ApplyFilter(); } }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set { if (SetProperty(ref _selectedStatus, value)) { _currentPage = 1; ApplyFilter(); } }
    }

    public ManagerTourModel? SelectedTour
    {
        get => _selectedTour;
        set => SetProperty(ref _selectedTour, value);
    }

    public int CurrentPage { get => _currentPage; private set => SetProperty(ref _currentPage, value); }
    public int TotalPages { get => _totalPages; private set => SetProperty(ref _totalPages, value); }
    public string PaginationSummary { get => _paginationSummary; private set => SetProperty(ref _paginationSummary, value); }

    public ICommand CreateTourCommand { get; }
    public ICommand OpenTourDetailCommand { get; }
    public ICommand CreateDepartureForTourCommand { get; }
    public ICommand SubmitForApprovalCommand { get; }
    public ICommand ResetFilterCommand { get; }
    public RelayCommand PreviousPageCommand { get; }
    public RelayCommand NextPageCommand { get; }
    public ICommand ExportDemoCommand { get; }

    private void ApplyFilter()
    {
        IEnumerable<ManagerTourModel> query = _dataService.GetTours();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(t =>
                t.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.DestinationsSummary.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedTourType != "Tất cả loại Tour")
            query = query.Where(t => t.TourType == SelectedTourType);

        if (SelectedStatus != "Tất cả trạng thái")
            query = query.Where(t => t.StatusCode == SelectedStatus);

        var filtered = query.ToList();
        TotalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)PageSize));
        if (CurrentPage > TotalPages) CurrentPage = TotalPages;

        var slice = filtered.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
        PagedTours.Clear();
        foreach (var item in slice)
            PagedTours.Add(item);

        if (SelectedTour is null || !PagedTours.Contains(SelectedTour))
            SelectedTour = PagedTours.FirstOrDefault();

        var start = filtered.Count == 0 ? 0 : ((CurrentPage - 1) * PageSize) + 1;
        var end = Math.Min(CurrentPage * PageSize, filtered.Count);
        PaginationSummary = $"Hiển thị {start} – {end} trong tổng số {filtered.Count} sản phẩm TOUR";

        PreviousPageCommand.RaiseCanExecuteChanged();
        NextPageCommand.RaiseCanExecuteChanged();
        RaiseCountsChanged();
    }

    private void GoToPage(int page)
    {
        if (page < 1 || page > TotalPages) return;
        CurrentPage = page;
        ApplyFilter();
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedTourType = "Tất cả loại Tour";
        _selectedStatus = "Tất cả trạng thái";
        _currentPage = 1;
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedTourType));
        OnPropertyChanged(nameof(SelectedStatus));
        ApplyFilter();
    }

    private void SubmitTourForApproval(ManagerTourModel? tour)
    {
        var target = tour ?? SelectedTour;
        if (target is null) return;

        if (target.StatusCode is not ("NHAP" or "TU_CHOI"))
        {
            _notificationService.Show("Không thể gửi duyệt", $"TOUR {target.Code} đang ở trạng thái '{target.StatusLabel}'. Chỉ gửi duyệt từ NHAP hoặc TU_CHOI.", "WARNING");
            return;
        }

        _dialogService.ShowConfirm(
            $"Gửi duyệt TOUR lên ADMIN — {target.Code}",
            "Quy trình phê duyệt QUAN_LY_TONG → ADMIN (Mô phỏng)",
            $"Xác nhận gửi sản phẩm \"{target.Name}\" sang trạng thái CHO_DUYET để ADMIN xem xét phê duyệt?",
            "Gửi duyệt ngay",
            () =>
            {
                var now = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                target.StatusCode = "CHO_DUYET";
                target.StatusLabel = "Chờ ADMIN duyệt";
                target.StatusTone = "WARNING";
                target.SubmittedBy = $"Lê Thị Lan Anh ({now})";
                target.ApprovedBy = "Đang chờ ADMIN xem xét";
                target.UpdatedAt = now;
                target.History.Add(new(now, "Lê Thị Lan Anh", "QUAN_LY_TONG", "Gửi phê duyệt lên ADMIN (→ CHO_DUYET)"));
                ApplyFilter();
                _notificationService.Show("Đã gửi yêu cầu phê duyệt", $"TOUR {target.Code} đã chuyển sang trạng thái Chờ ADMIN duyệt (Demo).", "SUCCESS");
            },
            "INFO");
    }

    private void RaiseCountsChanged()
    {
        OnPropertyChanged(nameof(TotalTourCount));
        OnPropertyChanged(nameof(PublishedTourCount));
        OnPropertyChanged(nameof(PendingTourCount));
        OnPropertyChanged(nameof(DraftOrRejectedCount));
    }
}
