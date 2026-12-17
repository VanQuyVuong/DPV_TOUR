using System.Windows;
using System.Windows.Input;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.Auth;

namespace DPV_DESKTOP.Views.Auth;

public partial class LiveAuthWindow : Window
{
    public LiveLoginViewModel ViewModel { get; }

    public event EventHandler<DesktopSessionState>? WorkspaceReady;

    public LiveAuthWindow(IDesktopAuthApiService authApiService, bool startInRoleSelection = false, string? initialNotice = null)
    {
        InitializeComponent();
        ViewModel = new LiveLoginViewModel(authApiService);
        ViewModel.WorkspaceReady += (_, session) => WorkspaceReady?.Invoke(this, session);

        DataContext = ViewModel;

        if (startInRoleSelection)
        {
            ViewModel.EnterRoleSelectionForCurrentSession();
        }
        else if (!string.IsNullOrWhiteSpace(initialNotice))
        {
            ViewModel.ShowExternalNotice(initialNotice);
        }

        Loaded += (_, _) =>
        {
            if (ViewModel.IsLoginFormVisible)
            {
                UsernameTextBox.Focus();
            }
        };
    }

    private async void Input_OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && ViewModel.LoginCommand.CanExecute(null))
        {
            await ViewModel.LoginCommand.ExecuteAsync();
        }
    }
}
