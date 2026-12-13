using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadHuongDanVienViewModel : ViewModelBase
{
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<DepartmentHeadRouteKey> _navigate;
    private readonly List<DepartmentGuideModel> _allGuides;

    private string _searchText = string.Empty;
    private string _availabilityFilter = "ALL"; // ALL | SAN_SANG | DANG_DI_TOUR | NGHI_PHEP

    public DepartmentHeadHuongDanVienViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _allGuides = dataService.GetGuides().ToList();

        PageTitle = "Hướng Dẫn Viên Của Ban";
        PageSubtitle = "Theo dõi tình trạng sẵn sàng, đánh giá và lịch của hướng dẫn viên thuộc ban (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Hướng dẫn viên"];

        SetAvailabilityFilterCommand = new RelayCommand<string>(a =>
        {
            if (!string.IsNullOrWhiteSpace(a))
                AvailabilityFilter = a;
        });
        ViewDetailCommand = new RelayCommand<DepartmentGuideModel>(ViewDetail);
        ContactCommand = new RelayCommand<DepartmentGuideModel>(Contact);
        GoToAssignmentCommand = new RelayCommand<DepartmentGuideModel>(GoToAssignment);
        ResetFilterCommand = new RelayCommand(() =>
        {
            SearchText = string.Empty;
            AvailabilityFilter = "ALL";
        });

        ApplyFilter();
    }

    public ObservableCollection<DepartmentGuideModel> VisibleGuides { get; } = new();

    public int TotalCount => _allGuides.Count;
    public int ReadyCount => _allGuides.Count(g => g.AvailabilityKey == "SAN_SANG");
    public int OnTourCount => _allGuides.Count(g => g.AvailabilityKey == "DANG_DI_TOUR");
    public int OnLeaveCount => _allGuides.Count(g => g.AvailabilityKey == "NGHI_PHEP");
    public string SummaryText => $"Hiển thị {VisibleGuides.Count}/{TotalCount} hướng dẫn viên";
    public bool HasNoResults => VisibleGuides.Count == 0;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string AvailabilityFilter
    {
        get => _availabilityFilter;
        set
        {
            if (SetProperty(ref _availabilityFilter, value))
                ApplyFilter();
        }
    }

    public ICommand SetAvailabilityFilterCommand { get; }
    public ICommand ViewDetailCommand { get; }
    public ICommand ContactCommand { get; }
    public ICommand GoToAssignmentCommand { get; }
    public ICommand ResetFilterCommand { get; }

    private void ApplyFilter()
    {
        var keyword = SearchText.Trim();
        var query = _allGuides.Where(g =>
            (AvailabilityFilter == "ALL" || g.AvailabilityKey == AvailabilityFilter) &&
            (keyword.Length == 0 ||
             g.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             g.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             g.Languages.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
             g.Specialty.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

        VisibleGuides.Clear();
        foreach (var g in query)
            VisibleGuides.Add(g);

        OnPropertyChanged(nameof(SummaryText));
        OnPropertyChanged(nameof(HasNoResults));
    }

    private void ViewDetail(DepartmentGuideModel? guide)
    {
        if (guide is null)
            return;

        _dialogService.ShowInfo(
            $"Hồ sơ HDV — {guide.FullName}",
            $"{guide.Code} • {guide.AvailabilityLabel}",
            $"Ngôn ngữ: {guide.Languages}\nChuyên môn: {guide.Specialty}\nĐánh giá: {guide.Rating:0.0}/5\nSố tour trong năm: {guide.ToursThisYear}\nĐiện thoại: {guide.Phone}\nLịch hiện tại: {guide.CurrentAssignment}",
            "INFO");
    }

    private void Contact(DepartmentGuideModel? guide)
    {
        if (guide is null)
            return;

        _notificationService.Show("Đã gửi thông báo (mô phỏng)", $"Tin nhắn liên hệ đã gửi tới {guide.FullName} ({guide.Phone}).", "SUCCESS");
    }

    private void GoToAssignment(DepartmentGuideModel? guide)
    {
        if (guide is null)
            return;

        if (guide.AvailabilityKey != "SAN_SANG")
        {
            _notificationService.Show("HDV chưa sẵn sàng", $"{guide.FullName} đang ở trạng thái '{guide.AvailabilityLabel}', không thể phân công thêm.", "WARNING");
            return;
        }

        _notificationService.Show("Chuyển đến Đợt khởi hành", $"Chọn đợt cần phân công cho {guide.FullName}.", "INFO");
        _navigate(DepartmentHeadRouteKey.Departures);
    }
}
