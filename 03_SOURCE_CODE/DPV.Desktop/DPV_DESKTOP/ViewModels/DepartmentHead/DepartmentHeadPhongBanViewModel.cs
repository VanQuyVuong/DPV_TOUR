using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.DepartmentHead;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.DepartmentHead;

namespace DPV_DESKTOP.ViewModels.DepartmentHead;

public sealed class DepartmentHeadPhongBanViewModel : ViewModelBase
{
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;

    public DepartmentHeadPhongBanViewModel(
        IDepartmentHeadDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<DepartmentHeadRouteKey> navigate)
    {
        _notificationService = notificationService;
        _dialogService = dialogService;

        PageTitle = "Thông Tin Phòng Ban";
        PageSubtitle = "Thông tin ban được phân công và phạm vi quyền hạn của Trưởng ban (Dữ liệu mẫu).";
        Breadcrumbs = ["Trưởng ban", "Phòng ban"];

        Department = dataService.GetDepartment();
        foreach (var p in dataService.GetPermissions())
            Permissions.Add(p);

        StaffCount = dataService.GetStaff().Count;
        GuideCount = dataService.GetGuides().Count;
        TourCount = dataService.GetTours().Count;
        DepartureCount = dataService.GetDepartures().Count;

        OpenStaffCommand = new RelayCommand(() => navigate(DepartmentHeadRouteKey.Staff));
        OpenGuidesCommand = new RelayCommand(() => navigate(DepartmentHeadRouteKey.Guides));
        OpenToursCommand = new RelayCommand(() => navigate(DepartmentHeadRouteKey.Tours));
        OpenDeparturesCommand = new RelayCommand(() => navigate(DepartmentHeadRouteKey.Departures));
        RequestChangeCommand = new RelayCommand(RequestInfoChange);
    }

    public DepartmentInfoModel Department { get; }
    public ObservableCollection<DepartmentPermissionItem> Permissions { get; } = new();
    public int StaffCount { get; }
    public int GuideCount { get; }
    public int TourCount { get; }
    public int DepartureCount { get; }

    public ICommand OpenStaffCommand { get; }
    public ICommand OpenGuidesCommand { get; }
    public ICommand OpenToursCommand { get; }
    public ICommand OpenDeparturesCommand { get; }
    public ICommand RequestChangeCommand { get; }

    private void RequestInfoChange()
    {
        _dialogService.ShowConfirm(
            "Đề xuất chỉnh sửa thông tin ban",
            Department.Code,
            "Trưởng ban không có quyền sửa trực tiếp thông tin phòng ban. Đề xuất sẽ được gửi ADMIN xem xét và hiển thị trạng thái 'Chờ phê duyệt'.",
            "Gửi đề xuất",
            () => _notificationService.Show("Đã gửi đề xuất", "Đề xuất chỉnh sửa thông tin ban đang chờ ADMIN phê duyệt (mô phỏng).", "INFO"),
            "WARNING");
    }
}
