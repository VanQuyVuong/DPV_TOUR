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
        ViewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(LiveLoginViewModel.Password) && string.IsNullOrEmpty(ViewModel.Password))
            {
                if (!string.IsNullOrEmpty(LoginPasswordBox.Password))
                {
                    LoginPasswordBox.Clear();
                }
            }
        };

        DataContext = ViewModel;

        if (startInRoleSelection)
        {
            ViewModel.EnterRoleSelectionForCurrentSession();
        }
        else if (!string.IsNullOrWhiteSpace(initialNotice))
        {
            ViewModel.ShowExternalNotice(initialNotice);
        }
    }

    private void LoginPasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        ViewModel.Password = LoginPasswordBox.Password;
    }

    private async void LoginPasswordBox_OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && ViewModel.LoginCommand.CanExecute(null))
        {
            await ViewModel.LoginCommand.ExecuteAsync();
        }
    }
}
