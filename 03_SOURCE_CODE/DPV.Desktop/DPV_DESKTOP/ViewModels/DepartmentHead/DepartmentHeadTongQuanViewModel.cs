using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadTongQuanViewModel : ViewModelBase
{
    private readonly IDepartmentHeadDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<DepartmentHeadRouteKey> _navigate;
    private readonly List<DepartmentRequestModel> _allRequests;

    private string _selectedRequestFilter = "ALL"; // ALL | PHAN_CONG_HDV | NGHI_PHEP | SU_CO | DIEU_CHINH

    public DepartmentHeadTongQuanViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;

        PageTitle = "Tổng Quan Hoạt Động Ban";
        PageSubtitle = "Theo dõi nhân sự, hướng dẫn viên, đợt khởi hành và yêu cầu cần xử lý của ban bạn phụ trách (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Tổng quan ban"];

        _allRequests = _dataService.GetRequests().ToList();

        SelectRequestFilterCommand = new RelayCommand<string>(f =>
        {
            if (!string.IsNullOrWhiteSpace(f))
                SelectedRequestFilter = f;
        });
        HandleRequestCommand = new RelayCommand<DepartmentRequestModel>(HandleRequest);
        OpenDeparturesCommand = new RelayCommand(() => _navigate(DepartmentHeadRouteKey.Departures));
        OpenGuidesCommand = new RelayCommand(() => _navigate(DepartmentHeadRouteKey.Guides));
        OpenStaffCommand = new RelayCommand(() => _navigate(DepartmentHeadRouteKey.Staff));
        OpenReportsCommand = new RelayCommand(() => _navigate(DepartmentHeadRouteKey.Reports));
        RefreshDemoCommand = new RelayCommand(() =>
        {
            LoadData();
            _notificationService.Show("Đã làm mới dữ liệu mẫu", "Tổng quan hoạt động ban đã được cập nhật.", "SUCCESS");
        });

        LoadData();
    }

    public ObservableCollection<KpiMetricItem> Kpis { get; } = new();
    public ObservableCollection<DepartmentRequestModel> VisibleRequests { get; } = new();
    public ObservableCollection<DepartmentDepartureModel> DeparturesNeedingGuide { get; } = new();
    public ObservableCollection<DepartmentGuideModel> AvailableGuides { get; } = new();

    public string DepartmentName => _dataService.GetDepartment().Name;

    public string SelectedRequestFilter
    {
        get => _selectedRequestFilter;
        set
        {
            if (SetProperty(ref _selectedRequestFilter, value))
                ApplyRequestFilter();
        }
    }

    public bool HasNoRequests => VisibleRequests.Count == 0;

    public ICommand SelectRequestFilterCommand { get; }
    public ICommand HandleRequestCommand { get; }
    public ICommand OpenDeparturesCommand { get; }
    public ICommand OpenGuidesCommand { get; }
    public ICommand OpenStaffCommand { get; }
    public ICommand OpenReportsCommand { get; }
    public ICommand RefreshDemoCommand { get; }

    private void LoadData()
    {
        Kpis.Clear();
        foreach (var kpi in _dataService.GetDashboardKpis())
            Kpis.Add(kpi);

        DeparturesNeedingGuide.Clear();
        foreach (var dep in _dataService.GetDepartures().Where(d => d.NeedsGuide).OrderBy(d => d.DaysUntilStart))
            DeparturesNeedingGuide.Add(dep);

        AvailableGuides.Clear();
        foreach (var guide in _dataService.GetGuides().Where(g => g.AvailabilityKey == "SAN_SANG"))
            AvailableGuides.Add(guide);

        ApplyRequestFilter();
    }

    private void ApplyRequestFilter()
    {
        VisibleRequests.Clear();
        foreach (var req in _allRequests.Where(r => SelectedRequestFilter == "ALL" || r.TypeKey == SelectedRequestFilter))
            VisibleRequests.Add(req);

        OnPropertyChanged(nameof(HasNoRequests));
    }

    private void HandleRequest(DepartmentRequestModel? request)
    {
        if (request is null || !request.IsPending)
            return;

        if (request.TypeKey == "PHAN_CONG_HDV")
        {
            _notificationService.Show("Chuyển đến Đợt khởi hành", $"Chọn hướng dẫn viên cho yêu cầu {request.Code}.", "INFO");
            _navigate(DepartmentHeadRouteKey.Departures);
            return;
        }

        var needsApproval = request.RequiresUpperApproval;
        var body = needsApproval
            ? $"{request.Title}\n\nYêu cầu này vượt phạm vi của Trưởng ban nên sẽ được gửi lên Quản lý tổng và chuyển sang trạng thái 'Chờ phê duyệt'."
            : $"{request.Title}\n\nXác nhận đã xử lý yêu cầu này (mô phỏng).";

        _dialogService.ShowConfirm(
            needsApproval ? "Gửi cấp trên phê duyệt" : "Xác nhận xử lý yêu cầu",
            request.Code,
            body,
            needsApproval ? "Gửi phê duyệt" : "Xác nhận",
            () =>
            {
                if (needsApproval)
                {
                    request.SetStatus("CHO_PHE_DUYET", "Chờ phê duyệt", "WARNING");
                    _notificationService.Show("Đã gửi phê duyệt", $"{request.Code} đang chờ Quản lý tổng phê duyệt.", "INFO");
                }
                else
                {
                    request.SetStatus("DA_XU_LY", "Đã xử lý", "SUCCESS");
                    _notificationService.Show("Đã xử lý yêu cầu", $"{request.Code} đã được đánh dấu hoàn thành (mô phỏng).", "SUCCESS");
                }

                LoadData();
            },
            needsApproval ? "WARNING" : "INFO");
    }
}
