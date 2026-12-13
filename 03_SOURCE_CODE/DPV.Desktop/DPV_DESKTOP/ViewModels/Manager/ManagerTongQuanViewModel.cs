using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerTongQuanViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly Action<ManagerRouteKey, object?> _navigate;

    private string _selectedPeriod = "Hôm nay";
    private string _selectedQueueTab = "TOURS"; // TOURS | DEPARTURES | CUSTOM_REQUESTS

    public ManagerTongQuanViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        Action<ManagerRouteKey, object?> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _navigate = navigate;

        PageTitle = "Tổng Quan Điều Hành (QUAN_LY_TONG)";
        PageSubtitle = "Giám sát điều phối TOUR, Đợt khởi hành, phân công HDV, yêu cầu Tour riêng và sự cố hiện trường (Dữ liệu mẫu).";
        Breadcrumbs = ["Quản lý tổng", "Tổng quan điều hành"];

        Periods = ["Hôm nay", "Tuần này", "Tháng này"];

        SelectPeriodCommand = new RelayCommand<string>(p => { if (!string.IsNullOrWhiteSpace(p)) SelectedPeriod = p; });
        SelectQueueTabCommand = new RelayCommand<string>(t => { if (!string.IsNullOrWhiteSpace(t)) SelectedQueueTab = t; });
        CreateTourCommand = new RelayCommand(() => _navigate(ManagerRouteKey.CreateTour, null));
        CreateDepartureCommand = new RelayCommand(() => _navigate(ManagerRouteKey.CreateDeparture, null));
        OpenTourDetailCommand = new RelayCommand<ManagerTourModel>(t => { if (t is not null) _navigate(ManagerRouteKey.TourDetail, t.Code); });
        OpenDepartureDetailCommand = new RelayCommand<ManagerDepartureModel>(d => { if (d is not null) _navigate(ManagerRouteKey.DepartureDetail, d.Code); });
        OpenCustomRequestDetailCommand = new RelayCommand<CustomTourRequestModel>(r => { if (r is not null) _navigate(ManagerRouteKey.CustomTourRequestDetail, r.Code); });
        OpenIncidentsCommand = new RelayCommand(() => _navigate(ManagerRouteKey.IncidentManagement, null));
        OpenGuideAssignmentCommand = new RelayCommand(() => _navigate(ManagerRouteKey.GuideAssignment, null));
        RefreshDemoCommand = new RelayCommand(() =>
        {
            LoadData();
            _notificationService.Show("Đã làm mới dữ liệu mẫu", $"Cập nhật tổng quan điều hành cho kỳ '{SelectedPeriod}'.", "SUCCESS");
        });

        LoadData();
    }

    public IReadOnlyList<string> Periods { get; }
    public ObservableCollection<KpiMetricItem> Kpis { get; } = new();
    public ObservableCollection<ManagerTourModel> PendingOrDraftTours { get; } = new();
    public ObservableCollection<ManagerDepartureModel> UpcomingDepartures { get; } = new();
    public ObservableCollection<CustomTourRequestModel> OpenCustomRequests { get; } = new();
    public ObservableCollection<IncidentModel> ActiveIncidents { get; } = new();
    public ObservableCollection<DepartmentProposalSummary> DepartmentProposals { get; } = new();

    public string SelectedPeriod
    {
        get => _selectedPeriod;
        set
        {
            if (SetProperty(ref _selectedPeriod, value))
                RefreshKpis();
        }
    }

    public string SelectedQueueTab
    {
        get => _selectedQueueTab;
        set
        {
            if (SetProperty(ref _selectedQueueTab, value))
            {
                OnPropertyChanged(nameof(IsToursTab));
                OnPropertyChanged(nameof(IsDeparturesTab));
                OnPropertyChanged(nameof(IsCustomRequestsTab));
            }
        }
    }

    public bool IsToursTab => SelectedQueueTab == "TOURS";
    public bool IsDeparturesTab => SelectedQueueTab == "DEPARTURES";
    public bool IsCustomRequestsTab => SelectedQueueTab == "CUSTOM_REQUESTS";

    public ICommand SelectPeriodCommand { get; }
    public ICommand SelectQueueTabCommand { get; }
    public ICommand CreateTourCommand { get; }
    public ICommand CreateDepartureCommand { get; }
    public ICommand OpenTourDetailCommand { get; }
    public ICommand OpenDepartureDetailCommand { get; }
    public ICommand OpenCustomRequestDetailCommand { get; }
    public ICommand OpenIncidentsCommand { get; }
    public ICommand OpenGuideAssignmentCommand { get; }
    public ICommand RefreshDemoCommand { get; }

    private void LoadData()
    {
        RefreshKpis();

        PendingOrDraftTours.Clear();
        foreach (var t in _dataService.GetTours().Where(x => x.StatusCode is "CHO_DUYET" or "NHAP" or "TU_CHOI"))
            PendingOrDraftTours.Add(t);

        UpcomingDepartures.Clear();
        foreach (var d in _dataService.GetDepartures())
            UpcomingDepartures.Add(d);

        OpenCustomRequests.Clear();
        foreach (var r in _dataService.GetCustomTourRequests())
            OpenCustomRequests.Add(r);

        ActiveIncidents.Clear();
        foreach (var inc in _dataService.GetIncidents())
            ActiveIncidents.Add(inc);

        DepartmentProposals.Clear();
        foreach (var p in _dataService.GetDepartmentProposals())
            DepartmentProposals.Add(p);
    }

    private void RefreshKpis()
    {
        var tours = _dataService.GetTours();
        var deps = _dataService.GetDepartures();
        var reqs = _dataService.GetCustomTourRequests();
        var incs = _dataService.GetIncidents();

        var activeDeps = deps.Count(d => d.StatusCode is "DANG_DI" or "MO_DANG_KY" or "DA_DAY");
        var pendingTours = tours.Count(t => t.StatusCode == "CHO_DUYET");
        var needGuide = deps.Count(d => d.NeedsPrimaryGuide);
        var openReqs = reqs.Count(r => r.StatusCode is "MOI_TAO" or "CHO_BAO_GIA");
        var openIncs = incs.Count(i => i.StatusCode == "DANG_XU_LY");

        Kpis.Clear();
        Kpis.Add(new("ĐỢT KHỞI HÀNH HOẠT ĐỘNG", activeDeps.ToString("00"), "đợt chạy", $"{needGuide} đợt thiếu HDV", $"Kỳ: {SelectedPeriod} • Tổng {deps.Count} đợt", "IconCategories", "INFO", 82));
        Kpis.Add(new("TOUR CHỜ ADMIN DUYỆT", pendingTours.ToString("00"), "sản phẩm", "Đã gửi duyệt", $"Tổng catalog: {tours.Count} TOUR", "IconTours", "WARNING", 60));
        Kpis.Add(new("YÊU CẦU TOUR RIÊNG", openReqs.ToString("00"), "hồ sơ mở", "Ưu tiên SLA", $"Tổng {reqs.Count} yêu cầu B2B/B2C", "IconApprovals", "TEAL", 75));
        Kpis.Add(new("SỰ CỐ CẦN XỬ LÝ", openIncs.ToString("00"), "vụ việc", openIncs > 0 ? "Cấp 1 khẩn cấp" : "An toàn", $"Tổng {incs.Count} sự cố ghi nhận", "IconInfo", openIncs > 0 ? "ERROR" : "SUCCESS", openIncs > 0 ? 100 : 10));
    }
}
