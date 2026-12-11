using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed class AdminModulePlaceholderViewModel : ViewModelBase
{
    public AdminModulePlaceholderViewModel(
        string title,
        string subtitle,
        IReadOnlyList<string> breadcrumbs,
        string iconKey,
        string scopeDescription,
        Action<AdminRouteKey> navigate,
        IDialogService dialogService)
    {
        PageTitle = title;
        PageSubtitle = subtitle;
        Breadcrumbs = breadcrumbs;
        IconKey = iconKey;
        ScopeDescription = scopeDescription;

        BackToDashboardCommand = new RelayCommand(() => navigate(AdminRouteKey.Dashboard));
        PreviewDialogCommand = new RelayCommand(() =>
            dialogService.ShowInfo(
                $"{title} — Kế hoạch mở rộng",
                "Giai đoạn Template UI",
                $"{scopeDescription}\n\nMàn hình này đã được gắn sẵn vào hệ thống Navigation và Theme chung. Khi triển khai giai đoạn nghiệp vụ, chỉ cần thay View/ViewModel tương ứng mà không cần sửa MainWindow.",
                "INFO"));
    }

    public string IconKey { get; }
    public string ScopeDescription { get; }
    public ICommand BackToDashboardCommand { get; }
    public ICommand PreviewDialogCommand { get; }
}
