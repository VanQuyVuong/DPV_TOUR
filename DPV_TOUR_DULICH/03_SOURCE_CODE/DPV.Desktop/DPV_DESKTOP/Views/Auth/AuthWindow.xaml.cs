using System.Windows;
using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.ViewModels.Auth;

namespace DPV_DESKTOP.Views.Auth;

public partial class AuthWindow : Window
{
    public AuthShellViewModel ViewModel { get; }

    public event EventHandler<DesktopAuthUser>? Authenticated;

    public AuthWindow()
    {
        InitializeComponent();
        ViewModel = new AuthShellViewModel();
        ViewModel.Authenticated += (_, user) => Authenticated?.Invoke(this, user);
        DataContext = ViewModel;
    }
}
