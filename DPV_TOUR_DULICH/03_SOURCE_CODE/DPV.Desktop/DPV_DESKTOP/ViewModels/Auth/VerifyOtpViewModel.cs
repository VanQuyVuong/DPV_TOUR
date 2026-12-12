using System.Windows.Threading;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services.Auth;

namespace DPV_DESKTOP.ViewModels.Auth;

public sealed class VerifyOtpViewModel : ViewModelBase
{
    private readonly IDesktopAuthService _authService;
    private readonly IDesktopAuthNavigationService _navigation;
    private readonly DispatcherTimer _cooldownTimer;

    private string _email = string.Empty;
    private string _otpCode = string.Empty;
    private int _cooldownSeconds;
    private bool _forceExpired;
    private DesktopOtpStatus _otpStatus = DesktopOtpStatus.Sent;
    private string _statusTitle = "Đã gửi mã OTP đặt lại mật khẩu (Mô phỏng)";
    private string _statusMessage = string.Empty;
    private string _statusTone = "INFO";

    public VerifyOtpViewModel(IDesktopAuthService authService, IDesktopAuthNavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;

        PageTitle = "Xác thực OTP đặt lại mật khẩu";
        PageSubtitle = "DPVDESKAuthXacThucOTP • Xác minh yêu cầu khôi phục mật khẩu nội bộ";

        _cooldownTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _cooldownTimer.Tick += (_, _) =>
        {
            if (_cooldownSeconds <= 1)
            {
                CooldownSeconds = 0;
                _cooldownTimer.Stop();
            }
            else
            {
                CooldownSeconds--;
            }
        };

        VerifyOtpCommand = new RelayCommand(ExecuteVerifyOtp, () => CanVerify);
        ResendOtpCommand = new RelayCommand(ExecuteResendOtp, () => CanResend);
        FillValidOtpCommand = new RelayCommand(() =>
        {
            _forceExpired = false;
            OtpCode = DesktopAuthMockService.MockOtpValidCode;
        });
        FillInvalidOtpCommand = new RelayCommand(() =>
        {
            _forceExpired = false;
            OtpCode = "999999";
        });
        SimulateExpireCommand = new RelayCommand(ExecuteSimulateExpire);
        BackToForgotCommand = new RelayCommand(() =>
        {
            _cooldownTimer.Stop();
            _navigation.NavigateTo(DesktopAuthRoute.ForgotPassword);
        });
        BackToLoginCommand = new RelayCommand(() =>
        {
            _cooldownTimer.Stop();
            _navigation.NavigateTo(DesktopAuthRoute.Login);
        });
    }

    public string Email
    {
        get => _email;
        private set => SetProperty(ref _email, value);
    }

    public string OtpCode
    {
        get => _otpCode;
        set
        {
            var sanitized = new string((value ?? string.Empty).Where(char.IsDigit).Take(DesktopAuthMockService.MockOtpLength).ToArray());
            if (SetProperty(ref _otpCode, sanitized))
            {
                OnPropertyChanged(nameof(CanVerify));
                VerifyOtpCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public int CooldownSeconds
    {
        get => _cooldownSeconds;
        private set
        {
            if (SetProperty(ref _cooldownSeconds, value))
            {
                OnPropertyChanged(nameof(CanResend));
                OnPropertyChanged(nameof(ResendButtonText));
                ResendOtpCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool CanVerify => !IsLoading && OtpCode.Length == DesktopAuthMockService.MockOtpLength;

    public bool CanResend => !IsLoading && CooldownSeconds == 0;

    public string ResendButtonText => CooldownSeconds > 0
        ? $"Gửi lại mã sau {CooldownSeconds}s (mô phỏng)"
        : "Gửi lại mã OTP";

    public string VerifyButtonText => IsLoading
        ? "Đang xác minh OTP (Mô phỏng)..."
        : "Xác nhận OTP & Tiếp tục";

    public DesktopOtpStatus OtpStatus
    {
        get => _otpStatus;
        private set => SetProperty(ref _otpStatus, value);
    }

    public string StatusTitle
    {
        get => _statusTitle;
        private set => SetProperty(ref _statusTitle, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string StatusTone
    {
        get => _statusTone;
        private set => SetProperty(ref _statusTone, value);
    }

    public RelayCommand VerifyOtpCommand { get; }
    public RelayCommand ResendOtpCommand { get; }
    public RelayCommand FillValidOtpCommand { get; }
    public RelayCommand FillInvalidOtpCommand { get; }
    public RelayCommand SimulateExpireCommand { get; }
    public RelayCommand BackToForgotCommand { get; }
    public RelayCommand BackToLoginCommand { get; }

    public override void OnNavigatedTo()
    {
        Email = string.IsNullOrWhiteSpace(_navigation.FlowContext.PendingResetEmail)
            ? "manager@dpv.vn"
            : _navigation.FlowContext.PendingResetEmail;

        _navigation.FlowContext.PendingResetEmail = Email;
        _forceExpired = false;
        OtpCode = string.Empty;
        OtpStatus = DesktopOtpStatus.Sent;
        StatusTone = "INFO";
        StatusTitle = "Đã gửi mã OTP đặt lại mật khẩu (Mô phỏng)";
        StatusMessage =
            $"Mã OTP {DesktopAuthMockService.MockOtpLength} chữ số (giá trị mô phỏng) đã được khởi tạo cho {Email}. Không gửi Email thật trong giai đoạn Template.";

        StartCooldown();
    }

    private void StartCooldown()
    {
        CooldownSeconds = DesktopAuthMockService.MockOtpCooldownSeconds;
        _cooldownTimer.Stop();
        _cooldownTimer.Start();
    }

    private void ExecuteResendOtp()
    {
        _forceExpired = false;
        OtpCode = string.Empty;
        OtpStatus = DesktopOtpStatus.Sent;
        StatusTone = "INFO";
        StatusTitle = "Đã gửi lại mã OTP mới (Mô phỏng)";
        StatusMessage =
            $"Mã xác thực OTP mới đã được cấp cho {Email} (mã hợp lệ mô phỏng: {DesktopAuthMockService.MockOtpValidCode}).";
        StartCooldown();
    }

    private void ExecuteSimulateExpire()
    {
        _forceExpired = true;
        _cooldownTimer.Stop();
        CooldownSeconds = 0;
        OtpStatus = DesktopOtpStatus.Expired;
        StatusTone = "ERROR";
        StatusTitle = "Mã OTP đã hết hạn (Mô phỏng)";
        StatusMessage =
            $"Mã OTP hiện tại đã hết hiệu lực ({DesktopAuthMockService.MockOtpTtlMinutes} phút mô phỏng). Bấm \"Gửi lại mã OTP\" để nhận mã mới.";
    }

    private async void ExecuteVerifyOtp()
    {
        if (!CanVerify)
            return;

        IsLoading = true;
        OnPropertyChanged(nameof(CanVerify));
        OnPropertyChanged(nameof(CanResend));
        OnPropertyChanged(nameof(VerifyButtonText));
        VerifyOtpCommand.RaiseCanExecuteChanged();
        ResendOtpCommand.RaiseCanExecuteChanged();

        try
        {
            await Task.Delay(300);

            var result = _authService.ValidateResetOtp(OtpCode, Email, _forceExpired);
            OtpStatus = result.Status;

            if (result.Status == DesktopOtpStatus.Verified)
            {
                _cooldownTimer.Stop();
                StatusTone = "SUCCESS";
                StatusTitle = "Xác thực OTP thành công (Mô phỏng)";
                StatusMessage = $"{result.Message} Token một lần: {result.MockResetToken}";

                _navigation.FlowContext.VerifiedResetToken = result.MockResetToken ?? _authService.GenerateMockResetToken(Email);

                await Task.Delay(250);
                _navigation.NavigateTo(DesktopAuthRoute.ResetPassword);
                return;
            }

            StatusTone = "ERROR";
            StatusTitle = result.Status == DesktopOtpStatus.Expired
                ? "Mã OTP đã hết hạn"
                : "Mã OTP không hợp lệ";
            StatusMessage = result.Message;
        }
        finally
        {
            IsLoading = false;
            OnPropertyChanged(nameof(CanVerify));
            OnPropertyChanged(nameof(CanResend));
            OnPropertyChanged(nameof(VerifyButtonText));
            VerifyOtpCommand.RaiseCanExecuteChanged();
            ResendOtpCommand.RaiseCanExecuteChanged();
        }
    }
}
