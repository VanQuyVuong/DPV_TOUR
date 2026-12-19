using System.Windows;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.DepartmentHead;

namespace DPV_DESKTOP.Views.DepartmentHead;

public partial class LiveDepartmentHeadWindow : Window
{
    public LiveDepartmentHeadWorkspaceViewModel ViewModel { get; }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public LiveDepartmentHeadWindow(IDepartmentHeadApiService api, DesktopSessionState session)
    {
        InitializeComponent();
        ViewModel = new LiveDepartmentHeadWorkspaceViewModel(api, session);
        ViewModel.SwitchRoleRequested += (_, _) => SwitchRoleRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SignOutRequested += (_, _) => SignOutRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SessionExpired += (_, msg) => SessionExpired?.Invoke(this, msg);
        DataContext = ViewModel;

        Loaded += async (_, _) => await ViewModel.InitializeAsync();
    }
}
