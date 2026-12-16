namespace DPV.Application.Common.Interfaces;

public sealed record OtpPolicySettings(
    int CodeLength,
    int OtpExpiryMinutes,
    int MaxFailedAttempts,
    int ResendCooldownSeconds,
    int MaxSendsPerHour,
    int PendingRegistrationExpiryMinutes);

public interface IOtpService
{
    OtpPolicySettings Policy { get; }

    string GenerateCode();

    string ComputeHash(string normalizedEmail, string otpCode);

    bool VerifyHash(string normalizedEmail, string otpCode, string expectedHash);
}
