using System.Windows;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.Admin;

namespace DPV_DESKTOP.Views.Admin;

public partial class LiveAdminWindow : Window
{
    public LiveAdminWorkspaceViewModel ViewModel { get; }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public LiveAdminWindow(IAdminApiService adminApi, DesktopSessionState session)
    {
        InitializeComponent();
        ViewModel = new LiveAdminWorkspaceViewModel(adminApi, session);
        ViewModel.SwitchRoleRequested += (_, _) => SwitchRoleRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SignOutRequested += (_, _) => SignOutRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SessionExpired += (_, msg) => SessionExpired?.Invoke(this, msg);
        DataContext = ViewModel;

        Loaded += async (_, _) => await ViewModel.InitializeAsync();
    }
}
