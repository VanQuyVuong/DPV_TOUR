using System.Windows;
using DPV_DESKTOP.Views.DepartmentHead;
using DPV_DESKTOP.Views.Manager;

namespace DPV_DESKTOP;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var openAdmin = e.Args.Any(arg =>
            arg.Equals("--role=admin", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--admin", StringComparison.OrdinalIgnoreCase));

        var openDepartmentHead = e.Args.Any(arg =>
            arg.Equals("--role=truongban", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--truongban", StringComparison.OrdinalIgnoreCase));

        Window startupWindow = openAdmin
            ? new MainWindow()
            : openDepartmentHead
                ? new DepartmentHeadMainWindow()
                : new ManagerMainWindow();
        MainWindow = startupWindow;
        startupWindow.Show();
    }
}
