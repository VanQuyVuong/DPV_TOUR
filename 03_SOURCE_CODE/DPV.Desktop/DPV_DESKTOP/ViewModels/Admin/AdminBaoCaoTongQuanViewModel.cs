using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Services;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed class AdminBaoCaoTongQuanViewModel : ViewModelBase
{
    private readonly IAdminDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<TourPerformanceDemoItem> _allTours;

    private string _selectedPeriod = "Tháng này";
    private string _selectedDepartment = "Tất cả các Ban";

    public AdminBaoCaoTongQuanViewModel(
        IAdminDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;

        PageTitle = "Báo Cáo Tổng Quan";
        PageSubtitle = "Tổng hợp đa chiều Doanh thu booking, Tỷ lệ lấp đầy Departure và hiệu suất các Ban (không bao gồm module kê khai thuế).";
        Breadcrumbs = ["Báo cáo & Kiểm soát", "Báo cáo tổng quan"];

        Periods = ["Hôm nay", "7 ngày qua", "Tháng này", "Quý 4/2026", "Năm 2026"];
        _allTours = _dataService.GetTourPerformance().ToList();
        DepartmentOptions = ["Tất cả các Ban", .. _allTours.Select(t => t.DepartmentName).Distinct()];

        SelectPeriodCommand = new RelayCommand<string>(SelectPeriod);
        ExportReportDemoCommand = new RelayCommand(() =>
            _dialogService.ShowInfo(
                "Xuất Báo Cáo Excel / PDF (Demo)",
                $"Kỳ báo cáo: {SelectedPeriod} • Phạm vi: {SelectedDepartment}",
                "Đây là màn hình minh họa Template. Số liệu hiển thị là dữ liệu mẫu phục vụ kiểm tra bố cục KPI, biểu đồ và bảng xếp hạng Tour.",
                "INFO"));
        ScheduleReportDemoCommand = new RelayCommand(() =>
            _notificationService.Show("Lên lịch gửi báo cáo (Demo)", "Đã mở cấu hình mô phỏng gửi định kỳ hàng tuần.", "INFO"));

        RefreshData();
        ApplyTourFilter();
    }

    public IReadOnlyList<string> Periods { get; }
    public IReadOnlyList<string> DepartmentOptions { get; }
    public ObservableCollection<KpiMetricItem> ReportKpis { get; } = new();
    public ObservableCollection<WeeklyChartPoint> WeeklyFinance { get; } = new();
    public ObservableCollection<RevenueSegmentDemoItem> RevenueSegments { get; } = new();
    public ObservableCollection<TourPerformanceDemoItem> FilteredTourPerformance { get; } = new();

    public string SelectedPeriod
    {
        get => _selectedPeriod;
        set
        {
            if (SetProperty(ref _selectedPeriod, value))
                RefreshData();
        }
    }

    public string SelectedDepartment
    {
        get => _selectedDepartment;
        set
        {
            if (SetProperty(ref _selectedDepartment, value))
                ApplyTourFilter();
        }
    }

    public ICommand SelectPeriodCommand { get; }
    public ICommand ExportReportDemoCommand { get; }
    public ICommand ScheduleReportDemoCommand { get; }

    private void SelectPeriod(string? period)
    {
        if (!string.IsNullOrWhiteSpace(period))
            SelectedPeriod = period;
    }

    private void RefreshData()
    {
        ReportKpis.Clear();
        foreach (var item in _dataService.GetReportKpis(SelectedPeriod))
            ReportKpis.Add(item);

        WeeklyFinance.Clear();
        foreach (var item in _dataService.GetReportWeeklyFinance(SelectedPeriod))
            WeeklyFinance.Add(item);

        RevenueSegments.Clear();
        foreach (var item in _dataService.GetRevenueSegments(SelectedPeriod))
            RevenueSegments.Add(item);
    }

    private void ApplyTourFilter()
    {
        IEnumerable<TourPerformanceDemoItem> query = _allTours;
        if (SelectedDepartment != "Tất cả các Ban")
            query = query.Where(t => t.DepartmentName == SelectedDepartment);

        FilteredTourPerformance.Clear();
        foreach (var item in query)
            FilteredTourPerformance.Add(item);
    }
}
