using System.Windows;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.Guide;

namespace DPV_DESKTOP.Views.Guide;

public partial class LiveGuideWindow : Window
{
    public LiveGuideWorkspaceViewModel ViewModel { get; }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public LiveGuideWindow(IGuideApiService guideApi, DesktopSessionState session)
    {
        InitializeComponent();
        ViewModel = new LiveGuideWorkspaceViewModel(guideApi, session);
        ViewModel.SwitchRoleRequested += (_, _) => SwitchRoleRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SignOutRequested += (_, _) => SignOutRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SessionExpired += (_, msg) => SessionExpired?.Invoke(this, msg);
        DataContext = ViewModel;

        Loaded += async (_, _) => await ViewModel.InitializeAsync();
    }
}
