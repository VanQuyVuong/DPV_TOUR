using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services.Auth;

namespace DPV_DESKTOP.ViewModels.Auth;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly IDesktopAuthService _authService;
    private readonly IDesktopAuthNavigationService _navigation;

    private string _email = string.Empty;
    private string _password = string.Empty;
    private bool _rememberEmail = true;
    private bool _simulateInvalidLogin;
    private string _emailError = string.Empty;
    private string _passwordError = string.Empty;
    private string _feedbackTitle = string.Empty;
    private string _feedbackMessage = string.Empty;
    private string _feedbackTone = "INFO";

    public LoginViewModel(IDesktopAuthService authService, IDesktopAuthNavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;

        PageTitle = "Đăng nhập hệ thống nội bộ";
        PageSubtitle = "DPVDESKAuthDangNhap • Dùng chung cho ADMIN, QUAN_LY_TONG và TRUONG_BAN";

        DemoAccounts = _authService.GetDemoDesktopAccounts();

        LoginCommand = new RelayCommand(ExecuteLogin, () => !IsLoading);
        ForgotPasswordCommand = new RelayCommand(ExecuteOpenForgotPassword, () => !IsLoading);
        SelectDemoEmailCommand = new RelayCommand<string>(ExecuteSelectDemoEmail);
    }

    public IReadOnlyList<DesktopAuthUser> DemoAccounts { get; }

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
            {
                EmailError = string.Empty;
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                PasswordError = string.Empty;
            }
        }
    }

    public bool RememberEmail
    {
        get => _rememberEmail;
        set => SetProperty(ref _rememberEmail, value);
    }

    public bool SimulateInvalidLogin
    {
        get => _simulateInvalidLogin;
        set => SetProperty(ref _simulateInvalidLogin, value);
    }

    public string EmailError
    {
        get => _emailError;
        private set
        {
            if (SetProperty(ref _emailError, value))
                OnPropertyChanged(nameof(HasEmailError));
        }
    }

    public bool HasEmailError => !string.IsNullOrWhiteSpace(EmailError);

    public string PasswordError
    {
        get => _passwordError;
        private set
        {
            if (SetProperty(ref _passwordError, value))
                OnPropertyChanged(nameof(HasPasswordError));
        }
    }

    public bool HasPasswordError => !string.IsNullOrWhiteSpace(PasswordError);

    public string FeedbackTitle
    {
        get => _feedbackTitle;
        private set => SetProperty(ref _feedbackTitle, value);
    }

    public string FeedbackMessage
    {
        get => _feedbackMessage;
        private set
        {
            if (SetProperty(ref _feedbackMessage, value))
                OnPropertyChanged(nameof(HasFeedback));
        }
    }

    public string FeedbackTone
    {
        get => _feedbackTone;
        private set => SetProperty(ref _feedbackTone, value);
    }

    public bool HasFeedback => !string.IsNullOrWhiteSpace(FeedbackMessage);

    public string SubmitButtonText => IsLoading ? "Đang xác thực vai trò (Mô phỏng)..." : "Đăng nhập";

    public RelayCommand LoginCommand { get; }
    public RelayCommand ForgotPasswordCommand { get; }
    public ICommand SelectDemoEmailCommand { get; }

    public override void OnNavigatedTo()
    {
        if (string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(_navigation.FlowContext.RememberedEmail))
        {
            Email = _navigation.FlowContext.RememberedEmail;
        }

        if (!string.IsNullOrWhiteSpace(_navigation.FlowContext.StatusBannerMessage))
        {
            FeedbackTitle = "Thông báo phiên làm việc";
            FeedbackTone = _navigation.FlowContext.StatusBannerTone;
            FeedbackMessage = _navigation.FlowContext.StatusBannerMessage;
            _navigation.FlowContext.StatusBannerMessage = string.Empty;
        }
    }

    private void ExecuteSelectDemoEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        Email = email.Trim();
        SimulateInvalidLogin = false;
        FeedbackTitle = string.Empty;
        FeedbackMessage = string.Empty;
    }

    private void ExecuteOpenForgotPassword()
    {
        if (_authService.IsValidEmail(Email))
        {
            _navigation.FlowContext.PendingResetEmail = Email.Trim();
        }
        _navigation.NavigateTo(DesktopAuthRoute.ForgotPassword);
    }

    private async void ExecuteLogin()
    {
        EmailError = string.Empty;
        PasswordError = string.Empty;
        FeedbackTitle = string.Empty;
        FeedbackMessage = string.Empty;

        var valid = true;
        if (string.IsNullOrWhiteSpace(Email))
        {
            EmailError = "Vui lòng nhập địa chỉ Email đăng nhập.";
            valid = false;
        }
        else if (!_authService.IsValidEmail(Email))
        {
            EmailError = "Địa chỉ Email chưa đúng định dạng (VD: admin@dpv.vn).";
            valid = false;
        }

        if (string.IsNullOrEmpty(Password))
        {
            PasswordError = "Vui lòng nhập mật khẩu.";
            valid = false;
        }
        else if (Password.Length < 6)
        {
            PasswordError = "Mật khẩu cần tối thiểu 6 ký tự.";
            valid = false;
        }

        if (!valid)
            return;

        IsLoading = true;
        OnPropertyChanged(nameof(SubmitButtonText));
        LoginCommand.RaiseCanExecuteChanged();
        ForgotPasswordCommand.RaiseCanExecuteChanged();

        try
        {
            await Task.Delay(320);

            var result = _authService.SimulateLogin(Email, Password, SimulateInvalidLogin);

            if (result.Outcome == DesktopLoginOutcome.InvalidCredentials)
            {
                FeedbackTone = "ERROR";
                FeedbackTitle = result.Title;
                FeedbackMessage = result.Message;
                return;
            }

            if (result.Outcome == DesktopLoginOutcome.WebOnlyRole)
            {
                FeedbackTone = "WARNING";
                FeedbackTitle = result.Title;
                FeedbackMessage = result.Message;
                return;
            }

            if (result.User is not null)
            {
                _navigation.FlowContext.RememberedEmail = RememberEmail ? result.User.Email : string.Empty;
                // Xóa mật khẩu khỏi bộ nhớ ViewModel ngay sau khi xác thực mô phỏng
                Password = string.Empty;

                FeedbackTone = "SUCCESS";
                FeedbackTitle = result.Title;
                FeedbackMessage = result.Message;

                await Task.Delay(250);
                _navigation.CompleteAuthentication(result.User);
            }
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(SubmitButtonText));
            LoginCommand.RaiseCanExecuteChanged();
            ForgotPasswordCommand.RaiseCanExecuteChanged();
        }
    }
}
