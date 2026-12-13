namespace DPV_DESKTOP.Models.Auth;

public enum DesktopAuthRole
{
    Admin,
    QuanLyTong,
    TruongBan
}

public enum DesktopAuthRoute
{
    Login,
    ForgotPassword,
    VerifyOtp,
    ResetPassword
}

public enum DesktopLoginOutcome
{
    Authenticated,
    WebOnlyRole,
    InvalidCredentials
}

public enum DesktopOtpStatus
{
    Idle,
    Sent,
    Verified,
    Invalid,
    Expired
}

/// <summary>
/// Thông tin người dùng mô phỏng trên WPF Desktop.
/// TUYỆT ĐỐI KHÔNG lưu mật khẩu dạng văn bản trong model hoặc cấu hình.
/// </summary>
public sealed record DesktopAuthUser(
    string Id,
    string FullName,
    string Initials,
    string Email,
    DesktopAuthRole Role,
    string RoleCode,
    string RoleLabel,
    string WorkspaceTitle,
    string? DepartmentName = null);

public sealed record DesktopLoginResult(
    DesktopLoginOutcome Outcome,
    DesktopAuthUser? User,
    string Title,
    string Message);

public sealed record DesktopPasswordRulesStatus(
    bool MinLength,
    bool HasUppercase,
    bool HasLowercase,
    bool HasDigit,
    bool IsValid,
    string StrengthLabel,
    string StrengthTone);

public sealed record DesktopOtpValidationResult(
    DesktopOtpStatus Status,
    string Message,
    string? MockResetToken = null);

/// <summary>
/// Ngữ cảnh phiên xác thực tạm thời giữa các màn hình Quên mật khẩu → OTP → Đặt lại mật khẩu.
/// Không lưu trữ mật khẩu người dùng.
/// </summary>
public sealed class DesktopAuthFlowContext
{
    public string RememberedEmail { get; set; } = string.Empty;
    public string PendingResetEmail { get; set; } = string.Empty;
    public string VerifiedResetToken { get; set; } = string.Empty;
    public string StatusBannerMessage { get; set; } = string.Empty;
    public string StatusBannerTone { get; set; } = "INFO";
}
