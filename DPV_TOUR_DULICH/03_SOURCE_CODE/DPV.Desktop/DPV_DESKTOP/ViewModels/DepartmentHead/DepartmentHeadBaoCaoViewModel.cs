using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadBaoCaoViewModel : ViewModelBase
{
    private readonly IDepartmentHeadDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<DepartmentMonthlyStat> _allMonthlyStats;

    private string _selectedPeriod = "6 tháng gần đây";

    public DepartmentHeadBaoCaoViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;

        PageTitle = "Báo Cáo & Thống Kê Ban";
        PageSubtitle = "Thống kê đợt khởi hành, lượt khách, tỷ lệ đúng lịch và hiệu suất HDV thuộc ban được phân công (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Báo cáo ban"];

        _allMonthlyStats = dataService.GetMonthlyStats().ToList();
        DepartmentName = dataService.GetDepartment().Name;
        Periods = ["6 tháng gần đây", "Quý IV/2026", "Tháng 12/2026"];

        foreach (var g in dataService.GetGuides().OrderByDescending(x => x.Rating).ThenByDescending(x => x.ToursThisYear))
            TopGuides.Add(g);

        SelectPeriodCommand = new RelayCommand<string>(p =>
        {
            if (!string.IsNullOrWhiteSpace(p))
                SelectedPeriod = p;
        });
        ExportReportCommand = new RelayCommand(ExportReport);

        ApplyPeriod();
    }

    public string DepartmentName { get; }
    public IReadOnlyList<string> Periods { get; }
    public ObservableCollection<DepartmentMonthlyStat> VisibleStats { get; } = new();
    public ObservableCollection<DepartmentGuideModel> TopGuides { get; } = new();

    public string SelectedPeriod
    {
        get => _selectedPeriod;
        set
        {
            if (SetProperty(ref _selectedPeriod, value))
                ApplyPeriod();
        }
    }

    public int TotalDepartures => VisibleStats.Sum(x => x.Departures);
    public int TotalGuests => VisibleStats.Sum(x => x.Guests);
    public string AverageOnTimeRate => VisibleStats.Count == 0
        ? "0.0%"
        : $"{VisibleStats.Average(x => x.OnTimeRate):0.0}%";
    public string AverageGuideRating => TopGuides.Count == 0
        ? "0.0"
        : $"★ {TopGuides.Average(g => g.Rating):0.00}";

    public ICommand SelectPeriodCommand { get; }
    public ICommand ExportReportCommand { get; }

    private void ApplyPeriod()
    {
        IEnumerable<DepartmentMonthlyStat> filtered = SelectedPeriod switch
        {
            "Quý IV/2026" => _allMonthlyStats.TakeLast(3),
            "Tháng 12/2026" => _allMonthlyStats.TakeLast(1),
            _ => _allMonthlyStats
        };

        VisibleStats.Clear();
        foreach (var s in filtered)
            VisibleStats.Add(s);

        OnPropertyChanged(nameof(TotalDepartures));
        OnPropertyChanged(nameof(TotalGuests));
        OnPropertyChanged(nameof(AverageOnTimeRate));
    }

    private void ExportReport()
    {
        _dialogService.ShowInfo(
            "Xuất báo cáo hoạt động ban (Demo)",
            $"{DepartmentName} • Kỳ: {SelectedPeriod}",
            $"Phạm vi: Chỉ dữ liệu thuộc {DepartmentName} (không bao gồm dữ liệu toàn công ty).\n\n" +
            $"• Tổng đợt khởi hành: {TotalDepartures}\n" +
            $"• Tổng lượt khách: {TotalGuests:N0}\n" +
            $"• Tỷ lệ đúng lịch trung bình: {AverageOnTimeRate}\n" +
            $"• Đánh giá HDV trung bình: {AverageGuideRating}\n\n" +
            "Chức năng xuất file Excel/PDF thật sẽ được kết nối khi triển khai Backend API.",
            "INFO");
        _notificationService.Show("Đã tạo bản xem trước báo cáo", $"Báo cáo kỳ '{SelectedPeriod}' đã sẵn sàng (mô phỏng).", "SUCCESS");
    }
}
