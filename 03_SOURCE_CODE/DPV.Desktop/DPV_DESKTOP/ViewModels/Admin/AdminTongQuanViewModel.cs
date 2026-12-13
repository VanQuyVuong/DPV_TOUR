using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed class AdminTongQuanViewModel : ViewModelBase
{
    private readonly IAdminDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<AdminRouteKey> _navigate;
    private string _selectedPeriod = "Tháng này";

    public AdminTongQuanViewModel(
        IAdminDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<AdminRouteKey> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;

        PageTitle = "Tổng Quan Hệ Thống";
        PageSubtitle = "Trung tâm giám sát toàn hệ thống DPV Tour Du Lịch — chế độ dữ liệu mẫu (Template UI).";
        Breadcrumbs = ["Tổng quan", "Dashboard Tổng quan"];

        Periods = ["Hôm nay", "7 ngày qua", "Tháng này", "Quý này"];

        SelectPeriodCommand = new RelayCommand<string>(SelectPeriod);
        SyncDemoCommand = new RelayCommand(RunDemoSync);
        ExportDemoCommand = new RelayCommand(() =>
            _notificationService.Show("Xuất báo cáo (Demo)", $"Đã tạo bản xem trước tổng quan kỳ '{SelectedPeriod}' (mô phỏng).", "INFO"));
        InspectTourCommand = new RelayCommand<PendingTourItem>(InspectPendingTour);
        ApproveTourDemoCommand = new RelayCommand<PendingTourItem>(PromptApproveTourDemo);
        OpenDepartmentsCommand = new RelayCommand(() => _navigate(AdminRouteKey.Departments));
        OpenAuditLogsCommand = new RelayCommand(() => _navigate(AdminRouteKey.AuditLogs));
        OpenApprovalsCommand = new RelayCommand(() => _navigate(AdminRouteKey.Approvals));

        LoadData();
    }

    public IReadOnlyList<string> Periods { get; }
    public ObservableCollection<KpiMetricItem> Kpis { get; } = new();
    public ObservableCollection<WeeklyChartPoint> WeeklyTrend { get; } = new();
    public ObservableCollection<PendingTourItem> PendingTours { get; } = new();
    public ObservableCollection<DepartmentWorkloadItem> DepartmentWorkloads { get; } = new();
    public ObservableCollection<RecentAuditItem> RecentAudits { get; } = new();

    public string SelectedPeriod
    {
        get => _selectedPeriod;
        set
        {
            if (SetProperty(ref _selectedPeriod, value))
                RefreshPeriodMetrics();
        }
    }

    public ICommand SelectPeriodCommand { get; }
    public ICommand SyncDemoCommand { get; }
    public ICommand ExportDemoCommand { get; }
    public ICommand InspectTourCommand { get; }
    public ICommand ApproveTourDemoCommand { get; }
    public ICommand OpenDepartmentsCommand { get; }
    public ICommand OpenAuditLogsCommand { get; }
    public ICommand OpenApprovalsCommand { get; }

    private void LoadData()
    {
        RefreshPeriodMetrics();

        PendingTours.Clear();
        foreach (var item in _dataService.GetPendingTours())
            PendingTours.Add(item);

        DepartmentWorkloads.Clear();
        foreach (var item in _dataService.GetDepartmentWorkloads())
            DepartmentWorkloads.Add(item);

        RecentAudits.Clear();
        foreach (var item in _dataService.GetRecentAudits())
            RecentAudits.Add(item);
    }

    private void RefreshPeriodMetrics()
    {
        Kpis.Clear();
        foreach (var kpi in _dataService.GetDashboardKpis(SelectedPeriod))
            Kpis.Add(kpi);

        WeeklyTrend.Clear();
        foreach (var pt in _dataService.GetDashboardWeeklyTrend(SelectedPeriod))
            WeeklyTrend.Add(pt);
    }

    private void SelectPeriod(string? period)
    {
        if (!string.IsNullOrWhiteSpace(period))
            SelectedPeriod = period;
    }

    private void RunDemoSync()
    {
        RefreshPeriodMetrics();
        _notificationService.Show("Đồng bộ dữ liệu mẫu", $"Đã làm mới số liệu minh họa cho kỳ '{SelectedPeriod}'.", "SUCCESS");
    }

    private void InspectPendingTour(PendingTourItem? tour)
    {
        if (tour is null) return;
        _dialogService.ShowInfo(
            $"Chi tiết TOUR chờ duyệt — {tour.Code}",
            "Xem trước (Template UI • Dữ liệu mẫu)",
            $"Tên TOUR: {tour.TourName}\n" +
            $"Phân loại: {tour.Category}\n" +
            $"Giá niêm yết mẫu: {tour.ListedPriceText}\n" +
            $"Phòng ban đề xuất: {tour.DepartmentName}\n" +
            $"Người gửi yêu cầu: {tour.CreatedByName} ({tour.CreatedByRole})\n" +
            $"Thời điểm gửi: {tour.SubmittedAt}\n" +
            $"Trạng thái hiện tại: {tour.StatusCode} ({tour.StatusLabel})\n\n" +
            "Lưu ý: TOUR là sản phẩm du lịch, tách biệt với ĐỢT KHỞI HÀNH. Phê duyệt thực tế sẽ thực thi qua Backend API.",
            "INFO");
    }

    private void PromptApproveTourDemo(PendingTourItem? tour)
    {
        if (tour is null) return;
        _dialogService.ShowConfirm(
            $"Xác nhận duyệt mẫu — {tour.Code}",
            "Mô phỏng tương tác Template (không ghi Database)",
            $"Bạn muốn mô phỏng thao tác ADMIN phê duyệt sản phẩm:\n\"{tour.TourName}\"\n(Người đề xuất: {tour.CreatedByName} – {tour.CreatedByRole})?\n\nTrạng thái mô phỏng: CHO_DUYET → DA_DUYET.",
            "Duyệt (Demo)",
            () =>
            {
                PendingTours.Remove(tour);
                _notificationService.Show("Đã mô phỏng phê duyệt", $"{tour.Code} đã được gỡ khỏi hàng đợi mẫu (chưa lưu DB).", "SUCCESS");
            },
            "SUCCESS");
    }
}
