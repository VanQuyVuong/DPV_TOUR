using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using DPV.Application.Common.Interfaces;

namespace DPV.Infrastructure.Security;

/// <summary>
/// Cryptographically secure OTP generator and HMAC-SHA256 verifier using constant-time comparison.
/// </summary>
public sealed class SecureOtpService : IOtpService
{
    private readonly byte[] _secretKeyBytes;

    public OtpPolicySettings Policy { get; }

    public SecureOtpService(OtpOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _secretKeyBytes = Encoding.UTF8.GetBytes(options.SecretKey ?? string.Empty);
        if (_secretKeyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "Thiếu hoặc không hợp lệ cấu hình 'Otp:SecretKey' (tối thiểu 32 byte).");
        }

        if (options.CodeLength < 6 || options.CodeLength > 8)
        {
            throw new InvalidOperationException("Cấu hình 'Otp:CodeLength' phải từ 6 đến 8 chữ số.");
        }

        Policy = new OtpPolicySettings(
            CodeLength: options.CodeLength,
            OtpExpiryMinutes: options.OtpExpiryMinutes > 0 ? options.OtpExpiryMinutes : 5,
            MaxFailedAttempts: options.MaxFailedAttempts > 0 ? options.MaxFailedAttempts : 5,
            ResendCooldownSeconds: options.ResendCooldownSeconds > 0 ? options.ResendCooldownSeconds : 60,
            MaxSendsPerHour: options.MaxSendsPerHour > 0 ? options.MaxSendsPerHour : 5,
            PendingRegistrationExpiryMinutes: options.PendingRegistrationExpiryMinutes > 0
                ? options.PendingRegistrationExpiryMinutes
                : 30);
    }

    public string GenerateCode()
    {
        var maxExclusive = (int)Math.Pow(10, Policy.CodeLength);
        var value = RandomNumberGenerator.GetInt32(0, maxExclusive);
        return value.ToString($"D{Policy.CodeLength}", CultureInfo.InvariantCulture);
    }

    public string ComputeHash(string normalizedEmail, string otpCode)
    {
        var email = (normalizedEmail ?? string.Empty).Trim().ToLowerInvariant();
        var code = (otpCode ?? string.Empty).Trim();
        var payloadBytes = Encoding.UTF8.GetBytes($"{email}|{code}");

        using var hmac = new HMACSHA256(_secretKeyBytes);
        var hashBytes = hmac.ComputeHash(payloadBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    public bool VerifyHash(string normalizedEmail, string otpCode, string expectedHash)
    {
        if (string.IsNullOrWhiteSpace(otpCode) || string.IsNullOrWhiteSpace(expectedHash))
        {
            return false;
        }

        byte[] expectedBytes;
        try
        {
            expectedBytes = Convert.FromHexString(expectedHash.Trim());
        }
        catch (FormatException)
        {
            return false;
        }

        var email = (normalizedEmail ?? string.Empty).Trim().ToLowerInvariant();
        var code = otpCode.Trim();
        var payloadBytes = Encoding.UTF8.GetBytes($"{email}|{code}");

        using var hmac = new HMACSHA256(_secretKeyBytes);
        var actualBytes = hmac.ComputeHash(payloadBytes);

        return CryptographicOperations.FixedTimeEquals(actualBytes, expectedBytes);
    }
}
