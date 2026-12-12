using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services.Auth;

namespace DPV_DESKTOP.ViewModels.Auth;

public sealed class ResetPasswordViewModel : ViewModelBase
{
    private readonly IDesktopAuthService _authService;
    private readonly IDesktopAuthNavigationService _navigation;

    private string _email = string.Empty;
    private string _resetToken = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _tokenError = string.Empty;
    private string _newPasswordError = string.Empty;
    private string _confirmPasswordError = string.Empty;
    private bool _isCompleted;
    private DesktopPasswordRulesStatus _rules;

    public ResetPasswordViewModel(IDesktopAuthService authService, IDesktopAuthNavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;
        _rules = _authService.EvaluatePasswordRules(string.Empty);

        PageTitle = "Đặt lại mật khẩu mới";
        PageSubtitle = "DPVDESKAuthDatLaiMatKhau • Thiết lập mật khẩu mới sau khi xác minh OTP/Token";

        SubmitResetCommand = new RelayCommand(ExecuteSubmitReset, () => !IsLoading && !IsCompleted);
        BackToOtpCommand = new RelayCommand(() => _navigation.NavigateTo(DesktopAuthRoute.VerifyOtp), () => !IsLoading);
        ReturnToLoginCommand = new RelayCommand(ExecuteReturnToLogin, () => !IsLoading);
    }

    public string Email
    {
        get => _email;
        private set => SetProperty(ref _email, value);
    }

    public string ResetToken
    {
        get => _resetToken;
        set
        {
            if (SetProperty(ref _resetToken, value))
                TokenError = string.Empty;
        }
    }

    public string NewPassword
    {
        get => _newPassword;
        set
        {
            if (SetProperty(ref _newPassword, value))
            {
                NewPasswordError = string.Empty;
                Rules = _authService.EvaluatePasswordRules(value);
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (SetProperty(ref _confirmPassword, value))
                ConfirmPasswordError = string.Empty;
        }
    }

    public DesktopPasswordRulesStatus Rules
    {
        get => _rules;
        private set
        {
            if (SetProperty(ref _rules, value))
            {
                OnPropertyChanged(nameof(RuleLengthText));
                OnPropertyChanged(nameof(RuleUpperText));
                OnPropertyChanged(nameof(RuleLowerText));
                OnPropertyChanged(nameof(RuleDigitText));
            }
        }
    }

    public string RuleLengthText => $"{(Rules.MinLength ? "✓" : "○")} Tối thiểu 8 ký tự";
    public string RuleUpperText => $"{(Rules.HasUppercase ? "✓" : "○")} Có chữ in hoa (A–Z)";
    public string RuleLowerText => $"{(Rules.HasLowercase ? "✓" : "○")} Có chữ thường (a–z)";
    public string RuleDigitText => $"{(Rules.HasDigit ? "✓" : "○")} Có chữ số (0–9)";

    public string TokenError
    {
        get => _tokenError;
        private set
        {
            if (SetProperty(ref _tokenError, value))
                OnPropertyChanged(nameof(HasTokenError));
        }
    }

    public bool HasTokenError => !string.IsNullOrWhiteSpace(TokenError);

    public string NewPasswordError
    {
        get => _newPasswordError;
        private set
        {
            if (SetProperty(ref _newPasswordError, value))
                OnPropertyChanged(nameof(HasNewPasswordError));
        }
    }

    public bool HasNewPasswordError => !string.IsNullOrWhiteSpace(NewPasswordError);

    public string ConfirmPasswordError
    {
        get => _confirmPasswordError;
        private set
        {
            if (SetProperty(ref _confirmPasswordError, value))
                OnPropertyChanged(nameof(HasConfirmPasswordError));
        }
    }

    public bool HasConfirmPasswordError => !string.IsNullOrWhiteSpace(ConfirmPasswordError);

    public bool IsCompleted
    {
        get => _isCompleted;
        private set
        {
            if (SetProperty(ref _isCompleted, value))
                SubmitResetCommand.RaiseCanExecuteChanged();
        }
    }

    public string SubmitButtonText => IsLoading
        ? "Đang cập nhật mật khẩu (Mô phỏng)..."
        : "Xác nhận đặt lại mật khẩu";

    public RelayCommand SubmitResetCommand { get; }
    public RelayCommand BackToOtpCommand { get; }
    public RelayCommand ReturnToLoginCommand { get; }

    public override void OnNavigatedTo()
    {
        Email = string.IsNullOrWhiteSpace(_navigation.FlowContext.PendingResetEmail)
            ? "manager@dpv.vn"
            : _navigation.FlowContext.PendingResetEmail;

        ResetToken = string.IsNullOrWhiteSpace(_navigation.FlowContext.VerifiedResetToken)
            ? _authService.GenerateMockResetToken(Email)
            : _navigation.FlowContext.VerifiedResetToken;

        NewPassword = string.Empty;
        ConfirmPassword = string.Empty;
        IsCompleted = false;
    }

    private async void ExecuteSubmitReset()
    {
        TokenError = string.Empty;
        NewPasswordError = string.Empty;
        ConfirmPasswordError = string.Empty;

        var valid = true;
        if (string.IsNullOrWhiteSpace(ResetToken))
        {
            TokenError = "Thiếu Token xác minh đặt lại mật khẩu một lần.";
            valid = false;
        }

        var evaluated = _authService.EvaluatePasswordRules(NewPassword);
        Rules = evaluated;

        if (string.IsNullOrEmpty(NewPassword))
        {
            NewPasswordError = "Vui lòng nhập mật khẩu mới.";
            valid = false;
        }
        else if (!evaluated.IsValid)
        {
            NewPasswordError = "Mật khẩu mới cần tối thiểu 8 ký tự, gồm chữ in hoa, chữ thường và chữ số.";
            valid = false;
        }

        if (string.IsNullOrEmpty(ConfirmPassword))
        {
            ConfirmPasswordError = "Vui lòng nhập lại mật khẩu mới để xác nhận.";
            valid = false;
        }
        else if (!string.Equals(NewPassword, ConfirmPassword, StringComparison.Ordinal))
        {
            ConfirmPasswordError = "Xác nhận mật khẩu mới không trùng khớp.";
            valid = false;
        }

        if (!valid)
            return;

        IsLoading = true;
        OnPropertyChanged(nameof(SubmitButtonText));
        SubmitResetCommand.RaiseCanExecuteChanged();
        BackToOtpCommand.RaiseCanExecuteChanged();

        try
        {
            await Task.Delay(320);

            // Hủy token một lần và xóa trắng mật khẩu khỏi bộ nhớ
            _navigation.FlowContext.VerifiedResetToken = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;
            IsCompleted = true;
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(SubmitButtonText));
            SubmitResetCommand.RaiseCanExecuteChanged();
            BackToOtpCommand.RaiseCanExecuteChanged();
        }
    }

    private void ExecuteReturnToLogin()
    {
        if (IsCompleted)
        {
            _navigation.FlowContext.StatusBannerTone = "SUCCESS";
            _navigation.FlowContext.StatusBannerMessage =
                $"Đặt lại mật khẩu mô phỏng thành công cho {Email}. Bạn có thể đăng nhập lại ngay bây giờ.";
        }
        _navigation.NavigateTo(DesktopAuthRoute.Login);
    }
}
