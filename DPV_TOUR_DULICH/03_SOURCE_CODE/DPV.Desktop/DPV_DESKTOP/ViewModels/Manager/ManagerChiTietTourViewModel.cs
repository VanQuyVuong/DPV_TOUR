using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerChiTietTourViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;
    private readonly Action _goBack;

    private string _activeTab = "INFO"; // INFO | DESTINATIONS | ITINERARY | POLICY | DEPARTURES

    public ManagerChiTietTourViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate,
        Action goBack,
        string? tourCode)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _goBack = goBack;

        Tour = (!string.IsNullOrWhiteSpace(tourCode) ? _dataService.GetTourByCode(tourCode) : null)
            ?? _dataService.GetTours().First();

        PageTitle = $"Chi Tiết TOUR — {Tour.Code}";
        PageSubtitle = Tour.Name;
        Breadcrumbs = ["Quản lý tổng", "Quản lý TOUR", Tour.Code];

        LinkedDepartures = new ObservableCollection<ManagerDepartureModel>(_dataService.GetDeparturesByTour(Tour.Code));

        SelectTabCommand = new RelayCommand<string>(t => { if (!string.IsNullOrWhiteSpace(t)) ActiveTab = t; });
        GoBackCommand = new RelayCommand(() => _goBack());
        SubmitForApprovalCommand = new RelayCommand(SubmitForApproval);
        CreateDepartureCommand = new RelayCommand(() => _navigate(ManagerRouteKey.CreateDeparture, Tour.Code));
        OpenDepartureDetailCommand = new RelayCommand<ManagerDepartureModel>(d =>
        {
            if (d is not null) _navigate(ManagerRouteKey.DepartureDetail, d.Code);
        });
    }

    public ManagerTourModel Tour { get; }
    public ObservableCollection<ManagerDepartureModel> LinkedDepartures { get; }

    public string ActiveTab
    {
        get => _activeTab;
        set
        {
            if (SetProperty(ref _activeTab, value))
            {
                OnPropertyChanged(nameof(IsInfoTab));
                OnPropertyChanged(nameof(IsDestinationsTab));
                OnPropertyChanged(nameof(IsItineraryTab));
                OnPropertyChanged(nameof(IsPolicyTab));
                OnPropertyChanged(nameof(IsDeparturesTab));
            }
        }
    }

    public bool IsInfoTab => ActiveTab == "INFO";
    public bool IsDestinationsTab => ActiveTab == "DESTINATIONS";
    public bool IsItineraryTab => ActiveTab == "ITINERARY";
    public bool IsPolicyTab => ActiveTab == "POLICY";
    public bool IsDeparturesTab => ActiveTab == "DEPARTURES";

    public ICommand SelectTabCommand { get; }
    public ICommand GoBackCommand { get; }
    public ICommand SubmitForApprovalCommand { get; }
    public ICommand CreateDepartureCommand { get; }
    public ICommand OpenDepartureDetailCommand { get; }

    private void SubmitForApproval()
    {
        if (Tour.StatusCode is not ("NHAP" or "TU_CHOI"))
        {
            _notificationService.Show("Trạng thái hiện tại không thể gửi duyệt", $"TOUR đang ở trạng thái '{Tour.StatusLabel}'.", "WARNING");
            return;
        }

        _dialogService.ShowConfirm(
            $"Gửi duyệt {Tour.Code} lên ADMIN",
            "Mô phỏng chuyển trạng thái → CHO_DUYET",
            $"Xác nhận gửi sản phẩm \"{Tour.Name}\" lên ADMIN xem xét phê duyệt?",
            "Gửi duyệt",
            () =>
            {
                var now = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                Tour.StatusCode = "CHO_DUYET";
                Tour.StatusLabel = "Chờ ADMIN duyệt";
                Tour.StatusTone = "WARNING";
                Tour.SubmittedBy = $"Lê Thị Lan Anh ({now})";
                Tour.ApprovedBy = "Đang chờ ADMIN xem xét";
                Tour.UpdatedAt = now;
                Tour.History.Add(new(now, "Lê Thị Lan Anh", "QUAN_LY_TONG", "Gửi phê duyệt lên ADMIN (→ CHO_DUYET)"));
                _notificationService.Show("Đã gửi duyệt TOUR", $"{Tour.Code} đã chuyển sang trạng thái Chờ ADMIN duyệt.", "SUCCESS");
            },
            "INFO");
    }
}
