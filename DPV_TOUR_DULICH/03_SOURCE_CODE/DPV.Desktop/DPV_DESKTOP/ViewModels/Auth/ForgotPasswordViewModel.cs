using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services.Auth;

namespace DPV_DESKTOP.ViewModels.Auth;

public sealed class ForgotPasswordViewModel : ViewModelBase
{
    private readonly IDesktopAuthService _authService;
    private readonly IDesktopAuthNavigationService _navigation;

    private string _email = string.Empty;
    private string _emailError = string.Empty;
    private bool _isRequestSent;
    private string _sentNoticeMessage = string.Empty;

    public ForgotPasswordViewModel(IDesktopAuthService authService, IDesktopAuthNavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;

        PageTitle = "Quên mật khẩu";
        PageSubtitle = "DPVDESKAuthQuenMatKhau • Yêu cầu khôi phục mật khẩu nội bộ";

        SendRequestCommand = new RelayCommand(ExecuteSendRequest, () => !IsLoading);
        ContinueToOtpCommand = new RelayCommand(ExecuteContinueToOtp, () => !IsLoading);
        ChangeEmailCommand = new RelayCommand(ExecuteChangeEmail, () => !IsLoading);
        BackToLoginCommand = new RelayCommand(ExecuteBackToLogin, () => !IsLoading);
    }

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

    public bool IsRequestSent
    {
        get => _isRequestSent;
        private set => SetProperty(ref _isRequestSent, value);
    }

    public string SentNoticeMessage
    {
        get => _sentNoticeMessage;
        private set => SetProperty(ref _sentNoticeMessage, value);
    }

    public string SubmitButtonText => IsLoading ? "Đang gửi yêu cầu (Mô phỏng)..." : "Gửi yêu cầu đặt lại mật khẩu";

    public RelayCommand SendRequestCommand { get; }
    public RelayCommand ContinueToOtpCommand { get; }
    public RelayCommand ChangeEmailCommand { get; }
    public RelayCommand BackToLoginCommand { get; }

    public override void OnNavigatedTo()
    {
        if (string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(_navigation.FlowContext.PendingResetEmail))
        {
            Email = _navigation.FlowContext.PendingResetEmail;
        }
    }

    private async void ExecuteSendRequest()
    {
        EmailError = string.Empty;

        if (string.IsNullOrWhiteSpace(Email))
        {
            EmailError = "Vui lòng nhập địa chỉ Email tài khoản nội bộ.";
            return;
        }

        if (!_authService.IsValidEmail(Email))
        {
            EmailError = "Địa chỉ Email chưa đúng định dạng (VD: manager@dpv.vn).";
            return;
        }

        IsLoading = true;
        OnPropertyChanged(nameof(SubmitButtonText));
        RaiseCommands();

        try
        {
            await Task.Delay(300);

            var cleanEmail = Email.Trim();
            _navigation.FlowContext.PendingResetEmail = cleanEmail;
            _navigation.FlowContext.VerifiedResetToken = string.Empty;

            // Bảo vệ quyền riêng tư: KHÔNG tiết lộ Email có tồn tại trong hệ thống hay không
            SentNoticeMessage =
                $"Nếu địa chỉ {cleanEmail} tồn tại trong hệ thống DPV, mã xác thực OTP / hướng dẫn đặt lại mật khẩu đã được gửi tới hộp thư (mô phỏng — hệ thống không tiết lộ trạng thái tồn tại của tài khoản).";
            IsRequestSent = true;
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(SubmitButtonText));
            RaiseCommands();
        }
    }

    private void ExecuteContinueToOtp()
    {
        if (_authService.IsValidEmail(Email))
        {
            _navigation.FlowContext.PendingResetEmail = Email.Trim();
        }
        _navigation.NavigateTo(DesktopAuthRoute.VerifyOtp);
    }

    private void ExecuteChangeEmail()
    {
        IsRequestSent = false;
        SentNoticeMessage = string.Empty;
    }

    private void ExecuteBackToLogin()
        => _navigation.NavigateTo(DesktopAuthRoute.Login);

    private void RaiseCommands()
    {
        SendRequestCommand.RaiseCanExecuteChanged();
        ContinueToOtpCommand.RaiseCanExecuteChanged();
        ChangeEmailCommand.RaiseCanExecuteChanged();
        BackToLoginCommand.RaiseCanExecuteChanged();
    }
}
