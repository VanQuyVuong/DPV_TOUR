using System.Windows;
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

        Window startupWindow = openAdmin ? new MainWindow() : new ManagerMainWindow();
        MainWindow = startupWindow;
        startupWindow.Show();
    }
}
