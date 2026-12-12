using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services.Auth;

namespace DPV_DESKTOP.ViewModels.Auth;

public sealed class AuthShellViewModel : ViewModelBase
{
    public IDesktopAuthService AuthService { get; }
    public IDesktopAuthNavigationService Navigation { get; }

    public ViewModelBase? CurrentViewModel => Navigation.CurrentViewModel;

    public string CurrentRouteLabel => Navigation.CurrentRoute switch
    {
        DesktopAuthRoute.Login => "DPVDESKAuthDangNhap",
        DesktopAuthRoute.ForgotPassword => "DPVDESKAuthQuenMatKhau",
        DesktopAuthRoute.VerifyOtp => "DPVDESKAuthXacThucOTP",
        DesktopAuthRoute.ResetPassword => "DPVDESKAuthDatLaiMatKhau",
        _ => "DPV_DESKTOP_AUTH"
    };

    public event EventHandler<DesktopAuthUser>? Authenticated;

    public AuthShellViewModel(
        IDesktopAuthService? authService = null,
        IDesktopAuthNavigationService? navigation = null)
    {
        AuthService = authService ?? new DesktopAuthMockService();
        Navigation = navigation ?? new DesktopAuthNavigationService();

        Navigation.CurrentViewModelChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(CurrentViewModel));
            OnPropertyChanged(nameof(CurrentRouteLabel));
        };

        Navigation.Authenticated += (_, user) => Authenticated?.Invoke(this, user);

        RegisterAvailableRoutes();
        Navigation.NavigateTo(DesktopAuthRoute.Login);
    }

    /// <summary>
    /// Đăng ký các ViewModel màn hình AUTH sẵn có.
    /// Các màn hình sẽ được gắn tuần tự qua từng commit độc lập.
    /// </summary>
    private void RegisterAvailableRoutes()
    {
        Navigation.RegisterRoute(DesktopAuthRoute.Login, () => new LoginViewModel(AuthService, Navigation));
        Navigation.RegisterRoute(DesktopAuthRoute.ForgotPassword, () => new ForgotPasswordViewModel(AuthService, Navigation));
        Navigation.RegisterRoute(DesktopAuthRoute.VerifyOtp, () => new VerifyOtpViewModel(AuthService, Navigation));
        Navigation.RegisterRoute(DesktopAuthRoute.ResetPassword, () => new ResetPasswordViewModel(AuthService, Navigation));
    }
}
