namespace DPV.Infrastructure.Security;

public sealed class OtpOptions
{
    public const string SectionName = "Otp";

    public string SecretKey { get; set; } = string.Empty;
    public int CodeLength { get; set; } = 6;
    public int OtpExpiryMinutes { get; set; } = 5;
    public int MaxFailedAttempts { get; set; } = 5;
    public int ResendCooldownSeconds { get; set; } = 60;
    public int MaxSendsPerHour { get; set; } = 5;
    public int PendingRegistrationExpiryMinutes { get; set; } = 30;
}
