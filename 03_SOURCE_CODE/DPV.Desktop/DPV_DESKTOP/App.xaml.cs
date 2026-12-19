using System.Windows;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.Views.Admin;
using DPV_DESKTOP.Views.Auth;
using DPV_DESKTOP.Views.DepartmentHead;
using DPV_DESKTOP.Views.Guide;
using DPV_DESKTOP.Views.Manager;

namespace DPV_DESKTOP;

public partial class App : Application
{
    private DesktopApiClient? _apiClient;
    private DesktopAuthApiService? _authApiService;
    private AdminApiService? _adminApiService;
    private ManagerApiService? _managerApiService;
    private DepartmentHeadApiService? _departmentHeadApiService;
    private GuideApiService? _guideApiService;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        // Legacy static template preview flags (preserved for backwards compatibility).
        if (e.Args.Any(a => a.Equals("--template-admin", StringComparison.OrdinalIgnoreCase)))
        {
            ShowTemplateWindow(new MainWindow());
            return;
        }

        if (e.Args.Any(a => a.Equals("--template-manager", StringComparison.OrdinalIgnoreCase)))
        {
            ShowTemplateWindow(new ManagerMainWindow());
            return;
        }

        if (e.Args.Any(a => a.Equals("--template-truongban", StringComparison.OrdinalIgnoreCase)))
        {
            ShowTemplateWindow(new DepartmentHeadMainWindow());
            return;
        }

        if (e.Args.Any(a => a.Equals("--template-auth", StringComparison.OrdinalIgnoreCase)))
        {
            ShowTemplateWindow(new AuthWindow());
            return;
        }

        // Default production startup: 100% live HTTP connection to DPV Backend API.
        _apiClient = new DesktopApiClient();
        _authApiService = new DesktopAuthApiService(_apiClient);
        _adminApiService = new AdminApiService(_apiClient);
        _managerApiService = new ManagerApiService(_apiClient);
        _departmentHeadApiService = new DepartmentHeadApiService(_apiClient);
        _guideApiService = new GuideApiService(_apiClient);

        OpenLiveAuthWindow(startInRoleSelection: false);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _apiClient?.Dispose();
        base.OnExit(e);
    }

    private void OpenLiveAuthWindow(bool startInRoleSelection, string? notice = null)
    {
        var previousWindow = MainWindow;
        var authWindow = new LiveAuthWindow(_authApiService!, startInRoleSelection, notice);
        authWindow.WorkspaceReady += (_, session) => OpenLiveWorkspace(session);
        authWindow.Closed += (_, _) =>
        {
            if (MainWindow == authWindow)
            {
                Shutdown();
            }
        };

        MainWindow = authWindow;
        authWindow.Show();
        previousWindow?.Close();
    }

    private void OpenLiveWorkspace(DesktopSessionState session)
    {
        var previousWindow = MainWindow;
        Window workspaceWindow;

        switch (session.SelectedRoleCode.Trim().ToUpperInvariant())
        {
            case "ADMIN":
            {
                var win = new LiveAdminWindow(_adminApiService!, session);
                win.SwitchRoleRequested += (_, _) => OpenLiveAuthWindow(startInRoleSelection: true);
                win.SignOutRequested += (_, _) => HandleSignOut("Đã đăng xuất tài khoản ADMIN.");
                win.SessionExpired += (_, msg) => HandleSignOut(msg);
                workspaceWindow = win;
                break;
            }
            case "QUAN_LY_TONG":
            {
                var win = new LiveManagerWindow(_managerApiService!, session);
                win.SwitchRoleRequested += (_, _) => OpenLiveAuthWindow(startInRoleSelection: true);
                win.SignOutRequested += (_, _) => HandleSignOut("Đã đăng xuất tài khoản QUAN_LY_TONG.");
                win.SessionExpired += (_, msg) => HandleSignOut(msg);
                workspaceWindow = win;
                break;
            }
            case "TRUONG_BAN":
            {
                var win = new LiveDepartmentHeadWindow(_departmentHeadApiService!, session);
                win.SwitchRoleRequested += (_, _) => OpenLiveAuthWindow(startInRoleSelection: true);
                win.SignOutRequested += (_, _) => HandleSignOut("Đã đăng xuất tài khoản TRUONG_BAN.");
                win.SessionExpired += (_, msg) => HandleSignOut(msg);
                workspaceWindow = win;
                break;
            }
            case "HDV":
            {
                var win = new LiveGuideWindow(_guideApiService!, session);
                win.SwitchRoleRequested += (_, _) => OpenLiveAuthWindow(startInRoleSelection: true);
                win.SignOutRequested += (_, _) => HandleSignOut("Đã đăng xuất tài khoản HDV.");
                win.SessionExpired += (_, msg) => HandleSignOut(msg);
                workspaceWindow = win;
                break;
            }
            default:
                OpenLiveAuthWindow(startInRoleSelection: true, notice: $"Vai trò '{session.SelectedRoleCode}' chưa có giao diện Desktop trực tuyến.");
                return;
        }

        workspaceWindow.Closed += (_, _) =>
        {
            if (MainWindow == workspaceWindow)
            {
                Shutdown();
            }
        };

        MainWindow = workspaceWindow;
        workspaceWindow.Show();
        previousWindow?.Close();
    }

    private void HandleSignOut(string notice)
    {
        _authApiService?.SignOut();
        OpenLiveAuthWindow(startInRoleSelection: false, notice: notice);
    }

    private void ShowTemplateWindow(Window window)
    {
        ShutdownMode = ShutdownMode.OnLastWindowClose;
        MainWindow = window;
        window.Show();
    }
}
