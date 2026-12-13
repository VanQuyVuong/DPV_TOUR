using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadTourViewModel : ViewModelBase
{
    private readonly IDepartmentHeadDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<DepartmentHeadRouteKey> _navigate;
    private readonly List<DepartmentTourModel> _allTours;

    private string _searchText = string.Empty;
    private string _statusFilter = "ALL"; // ALL | DANG_BAN | TAM_DUNG | CHO_DUYET

    public DepartmentHeadTourViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _allTours = dataService.GetTours().ToList();

        PageTitle = "Tour Được Giao Cho Ban";
        PageSubtitle = "Theo dõi các Tour thuộc ban. Trưởng ban chỉ xem và đề xuất, không tạo hoặc sửa Tour (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Tour"];

        SetStatusFilterCommand = new RelayCommand<string>(s =>
        {
            if (!string.IsNullOrWhiteSpace(s))
                StatusFilter = s;
        });
        ViewDetailCommand = new RelayCommand<DepartmentTourModel>(ViewDetail);
        ViewDeparturesCommand = new RelayCommand<DepartmentTourModel>(ViewDepartures);
        SuggestChangeCommand = new RelayCommand<DepartmentTourModel>(SuggestChange);
        ResetFilterCommand = new RelayCommand(() =>
        {
            SearchText = string.Empty;
            StatusFilter = "ALL";
        });

        ApplyFilter();
    }

    public ObservableCollection<DepartmentTourModel> VisibleTours { get; } = new();

    public int TotalCount => _allTours.Count;
    public int OnSaleCount => _allTours.Count(t => t.StatusKey == "DANG_BAN");
    public int PausedCount => _allTours.Count(t => t.StatusKey == "TAM_DUNG");
    public int PendingCount => _allTours.Count(t => t.StatusKey == "CHO_DUYET");
    public string SummaryText => $"Hiển thị {VisibleTours.Count}/{TotalCount} tour";
    public bool HasNoResults => VisibleTours.Count == 0;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string StatusFilter
    {
        get => _statusFilter;
        set
        {
            if (SetProperty(ref _statusFilter, value))
                ApplyFilter();
        }
    }

    public ICommand SetStatusFilterCommand { get; }
    public ICommand ViewDetailCommand { get; }
    public ICommand ViewDeparturesCommand { get; }
    public ICommand SuggestChangeCommand { get; }
    public ICommand ResetFilterCommand { get; }

    private void ApplyFilter()
    {
        var keyword = SearchText.Trim();
        var query = _allTours.Where(t =>
            (StatusFilter == "ALL" || t.StatusKey == StatusFilter) &&
            (keyword.Length == 0 ||
             t.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             t.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             t.Destination.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

        VisibleTours.Clear();
        foreach (var t in query)
            VisibleTours.Add(t);

        OnPropertyChanged(nameof(SummaryText));
        OnPropertyChanged(nameof(HasNoResults));
    }

    private void ViewDetail(DepartmentTourModel? tour)
    {
        if (tour is null)
            return;

        var departures = _dataService.GetDepartures().Where(d => d.TourCode == tour.Code).ToList();
        var departureText = departures.Count == 0
            ? "Chưa có đợt khởi hành."
            : string.Join("\n", departures.Select(d => $"• {d.Code}: {d.StartDate} ({d.OccupancyText} khách, {d.AssignmentLabel})"));

        _dialogService.ShowInfo(
            tour.Name,
            $"{tour.Code} • {tour.StatusLabel}",
            $"Điểm đến: {tour.Destination}\nThời lượng: {tour.Duration}\nGiá từ: {tour.Price}\nĐiểm nhấn: {tour.Highlights}\n\nĐợt khởi hành:\n{departureText}",
            "INFO");
    }

    private void ViewDepartures(DepartmentTourModel? tour)
    {
        if (tour is null)
            return;

        if (tour.ActiveDepartures == 0)
        {
            _notificationService.Show("Chưa có đợt khởi hành", $"{tour.Name} hiện chưa có đợt khởi hành nào.", "WARNING");
            return;
        }

        _navigate(DepartmentHeadRouteKey.Departures);
    }

    private void SuggestChange(DepartmentTourModel? tour)
    {
        if (tour is null)
            return;

        if (tour.StatusKey == "CHO_DUYET")
        {
            _notificationService.Show("Tour đang chờ phê duyệt", $"{tour.Code} đang được cấp trên xem xét, chưa thể gửi thêm đề xuất.", "WARNING");
            return;
        }

        _dialogService.ShowConfirm(
            "Đề xuất điều chỉnh Tour",
            $"{tour.Code} • {tour.Name}",
            "Trưởng ban không được sửa Tour trực tiếp. Đề xuất sẽ gửi Quản lý tổng và hiển thị 'Chờ phê duyệt'.",
            "Gửi đề xuất",
            () => _notificationService.Show("Đã gửi đề xuất", $"Đề xuất điều chỉnh {tour.Code} đang chờ Quản lý tổng phê duyệt (mô phỏng).", "INFO"),
            "WARNING");
    }
}
