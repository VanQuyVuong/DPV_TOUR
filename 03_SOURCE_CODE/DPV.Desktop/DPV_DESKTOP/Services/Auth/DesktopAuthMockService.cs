using System.Text.RegularExpressions;
using DPV_DESKTOP.Models.Auth;

namespace DPV_DESKTOP.Services.Auth;

public interface IDesktopAuthService
{
    IReadOnlyList<DesktopAuthUser> GetDemoDesktopAccounts();
    bool IsValidEmail(string? email);
    DesktopPasswordRulesStatus EvaluatePasswordRules(string? password);
    DesktopLoginResult SimulateLogin(string email, string password, bool simulateInvalid);
    DesktopOtpValidationResult ValidateResetOtp(string otpCode, string email, bool forceExpired);
    string GenerateMockResetToken(string email);
}

/// <summary>
/// Dịch vụ xác thực mô phỏng cho WPF Desktop (UI Template).
/// Tham chiếu hợp đồng API:
/// - POST /api/auth/login
/// - POST /api/auth/forgot-password
/// - POST /api/auth/reset-password
/// Lưu ý: Không gọi Backend thật, không gửi Email thật, không lưu mật khẩu dạng văn bản.
/// </summary>
public sealed class DesktopAuthMockService : IDesktopAuthService
{
    public const int MockOtpLength = 6;
    public const string MockOtpValidCode = "123456";
    public const string MockOtpExpiredCode = "000000";
    public const int MockOtpCooldownSeconds = 60;
    public const int MockOtpTtlMinutes = 5;

    private static readonly Regex EmailRegex = new(
        @"^[^\s@]+@[^\s@]+\.[^\s@]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly IReadOnlyList<DesktopAuthUser> DemoAccounts = new List<DesktopAuthUser>
    {
        new(
            Id: "ADM-2026-01",
            FullName: "Nguyễn Quốc Bảo",
            Initials: "QB",
            Email: "admin@dpv.vn",
            Role: DesktopAuthRole.Admin,
            RoleCode: "ADMIN",
            RoleLabel: "Quản trị hệ thống (ADMIN)",
            WorkspaceTitle: "DPV Admin Desktop"),
        new(
            Id: "QLT-2026-01",
            FullName: "Lê Thị Lan Anh",
            Initials: "LA",
            Email: "manager@dpv.vn",
            Role: DesktopAuthRole.QuanLyTong,
            RoleCode: "QUAN_LY_TONG",
            RoleLabel: "Quản lý tổng (QUAN_LY_TONG)",
            WorkspaceTitle: "DPV Manager Desktop"),
        new(
            Id: "TB-2026-01",
            FullName: "Trần Minh Tuấn",
            Initials: "MT",
            Email: "truongban@dpv.vn",
            Role: DesktopAuthRole.TruongBan,
            RoleCode: "TRUONG_BAN",
            RoleLabel: "Trưởng ban (TRUONG_BAN)",
            WorkspaceTitle: "DPV Department Head Desktop",
            DepartmentName: "Ban Nội địa & Biển đảo")
    };

    private static readonly HashSet<string> WebOnlyEmails = new(StringComparer.OrdinalIgnoreCase)
    {
        "hoangnam.dev@gmail.com",
        "khachhang@dpv.vn",
        "tuananh.hdv@dpv.vn",
        "hdv@dpv.vn"
    };

    public IReadOnlyList<DesktopAuthUser> GetDemoDesktopAccounts() => DemoAccounts;

    public bool IsValidEmail(string? email)
        => !string.IsNullOrWhiteSpace(email) && EmailRegex.IsMatch(email.Trim());

    public DesktopPasswordRulesStatus EvaluatePasswordRules(string? password)
    {
        var value = password ?? string.Empty;
        var minLength = value.Length >= 8;
        var hasUppercase = value.Any(char.IsUpper);
        var hasLowercase = value.Any(char.IsLower);
        var hasDigit = value.Any(char.IsDigit);

        var score = (minLength ? 1 : 0)
                    + (hasUppercase ? 1 : 0)
                    + (hasLowercase ? 1 : 0)
                    + (hasDigit ? 1 : 0);

        var (label, tone) = value.Length == 0
            ? ("Chưa nhập", "NEUTRAL")
            : score <= 2
                ? ("Yếu", "ERROR")
                : score == 3
                    ? ("Trung bình", "WARNING")
                    : ("Đạt yêu cầu", "SUCCESS");

        return new DesktopPasswordRulesStatus(
            MinLength: minLength,
            HasUppercase: hasUppercase,
            HasLowercase: hasLowercase,
            HasDigit: hasDigit,
            IsValid: minLength && hasUppercase && hasLowercase && hasDigit,
            StrengthLabel: label,
            StrengthTone: tone);
    }

    public DesktopLoginResult SimulateLogin(string email, string password, bool simulateInvalid)
    {
        if (simulateInvalid)
        {
            return new DesktopLoginResult(
                DesktopLoginOutcome.InvalidCredentials,
                null,
                "Thông tin đăng nhập không chính xác",
                "Email hoặc mật khẩu không đúng (trạng thái lỗi mô phỏng). Vui lòng kiểm tra lại.");
        }

        var normalized = email.Trim();

        if (WebOnlyEmails.Contains(normalized)
            || normalized.Contains("hdv", StringComparison.OrdinalIgnoreCase)
            || normalized.Contains("khachhang", StringComparison.OrdinalIgnoreCase))
        {
            return new DesktopLoginResult(
                DesktopLoginOutcome.WebOnlyRole,
                null,
                "Vai trò sử dụng nền tảng Web / Mobile",
                "Tài khoản KHACH_HANG và HDV đăng nhập qua ứng dụng Web hoặc Mobile, không sử dụng ứng dụng nội bộ DPV Desktop.");
        }

        var matched = DemoAccounts.FirstOrDefault(a =>
            a.Email.Equals(normalized, StringComparison.OrdinalIgnoreCase));

        if (matched is not null)
        {
            return new DesktopLoginResult(
                DesktopLoginOutcome.Authenticated,
                matched,
                "Đăng nhập mô phỏng thành công",
                $"Chào mừng {matched.FullName} ({matched.RoleLabel}). Đang mở {matched.WorkspaceTitle}...");
        }

        // Mặc định nếu người dùng gõ email nội bộ khác chứa từ khóa vai trò
        if (normalized.Contains("admin", StringComparison.OrdinalIgnoreCase))
        {
            var admin = DemoAccounts[0] with { Email = normalized };
            return new DesktopLoginResult(DesktopLoginOutcome.Authenticated, admin, "Đăng nhập mô phỏng thành công", $"Đang mở {admin.WorkspaceTitle}...");
        }

        if (normalized.Contains("truongban", StringComparison.OrdinalIgnoreCase)
            || normalized.Contains("tb.", StringComparison.OrdinalIgnoreCase))
        {
            var tb = DemoAccounts[2] with { Email = normalized };
            return new DesktopLoginResult(DesktopLoginOutcome.Authenticated, tb, "Đăng nhập mô phỏng thành công", $"Đang mở {tb.WorkspaceTitle}...");
        }

        var defaultManager = DemoAccounts[1] with { Email = normalized };
        return new DesktopLoginResult(
            DesktopLoginOutcome.Authenticated,
            defaultManager,
            "Đăng nhập mô phỏng thành công",
            $"Đang mở {defaultManager.WorkspaceTitle} (vai trò nội bộ mặc định)...");
    }

    public DesktopOtpValidationResult ValidateResetOtp(string otpCode, string email, bool forceExpired)
    {
        var cleaned = (otpCode ?? string.Empty).Trim();
        if (forceExpired || cleaned == MockOtpExpiredCode)
        {
            return new DesktopOtpValidationResult(
                DesktopOtpStatus.Expired,
                $"Mã OTP đặt lại mật khẩu đã hết hạn (giá trị mô phỏng: {MockOtpTtlMinutes} phút). Vui lòng bấm Gửi lại mã.");
        }

        if (cleaned == MockOtpValidCode)
        {
            return new DesktopOtpValidationResult(
                DesktopOtpStatus.Verified,
                "Xác thực OTP đặt lại mật khẩu thành công (mô phỏng).",
                GenerateMockResetToken(email));
        }

        return new DesktopOtpValidationResult(
            DesktopOtpStatus.Invalid,
            $"Mã OTP không hợp lệ. Vui lòng kiểm tra lại (mã hợp lệ mô phỏng: {MockOtpValidCode}).");
    }

    public string GenerateMockResetToken(string email)
    {
        var letters = new string((email ?? string.Empty).Where(char.IsLetterOrDigit).Take(4).ToArray()).ToUpperInvariant();
        return $"DPV-DESK-RST-{(string.IsNullOrEmpty(letters) ? "USER" : letters)}-2026";
    }
}
