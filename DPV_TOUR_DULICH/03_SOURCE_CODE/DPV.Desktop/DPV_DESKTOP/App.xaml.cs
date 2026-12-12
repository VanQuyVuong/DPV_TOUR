using System.Windows;
using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Views.Auth;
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

        var openManager = e.Args.Any(arg =>
            arg.Equals("--role=manager", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--manager", StringComparison.OrdinalIgnoreCase));

        var openDepartmentHead = e.Args.Any(arg =>
            arg.Equals("--role=truongban", StringComparison.OrdinalIgnoreCase) ||
            arg.Equals("--truongban", StringComparison.OrdinalIgnoreCase));

        if (openAdmin)
        {
            ShowWorkspaceWindow(new MainWindow());
            return;
        }

        if (openManager)
        {
            ShowWorkspaceWindow(new ManagerMainWindow());
            return;
        }

        if (openDepartmentHead)
        {
            ShowWorkspaceWindow(new DepartmentHeadMainWindow());
            return;
        }

        // Mặc định mở cửa sổ Đăng nhập dùng chung (Shared Desktop Auth)
        OpenAuthWindow();
    }

    private void OpenAuthWindow()
    {
        var authWindow = new AuthWindow();
        authWindow.Authenticated += (_, user) =>
        {
            Window targetWindow = user.Role switch
            {
                DesktopAuthRole.Admin => new MainWindow(),
                DesktopAuthRole.QuanLyTong => new ManagerMainWindow(),
                DesktopAuthRole.TruongBan => new DepartmentHeadMainWindow(),
                _ => new ManagerMainWindow()
            };

            ShowWorkspaceWindow(targetWindow);
            authWindow.Close();
        };

        MainWindow = authWindow;
        authWindow.Show();
    }

    private void ShowWorkspaceWindow(Window window)
    {
        MainWindow = window;
        window.Show();
    }
}
