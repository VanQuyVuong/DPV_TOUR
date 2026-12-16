namespace DPV.Domain.Entities;

/// <summary>
/// Domain entity representing an entry in the official DANG_KY_CHO_XAC_MINH collection (Schema V2 - 57 collections).
/// Pure domain model with no MongoDB or transport dependencies.
/// </summary>
public sealed class PendingRegistration
{
    public const string DeliveryStatusSending = "DANG_GUI";
    public const string DeliveryStatusSent = "DA_GUI";
    public const string DeliveryStatusFailed = "GUI_THAT_BAI";

    public string Id { get; init; }
    public string Username { get; init; }
    public string Email { get; init; }
    public string PasswordHash { get; init; }
    public string OtpHash { get; private set; }
    public DateTime OtpExpiresAtUtc { get; private set; }
    public int FailedAttempts { get; private set; }
    public int SendCount { get; private set; }
    public DateTime ResendAvailableAtUtc { get; private set; }
    public string DeliveryStatus { get; private set; }
    public string? PreviousOtpHash { get; private set; }
    public DateTime? PreviousOtpExpiresAtUtc { get; private set; }
    public int? PreviousFailedAttempts { get; private set; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; private set; }
    public DateTime ExpiresAtUtc { get; init; }

    public PendingRegistration(
        string id,
        string username,
        string email,
        string passwordHash,
        string otpHash,
        DateTime otpExpiresAtUtc,
        int failedAttempts,
        int sendCount,
        DateTime resendAvailableAtUtc,
        string deliveryStatus,
        string? previousOtpHash,
        DateTime? previousOtpExpiresAtUtc,
        int? previousFailedAttempts,
        DateTime createdAtUtc,
        DateTime updatedAtUtc,
        DateTime expiresAtUtc)
    {
        Id = id;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        OtpHash = otpHash;
        OtpExpiresAtUtc = otpExpiresAtUtc;
        FailedAttempts = failedAttempts < 0 ? 0 : failedAttempts;
        SendCount = sendCount < 0 ? 0 : sendCount;
        ResendAvailableAtUtc = resendAvailableAtUtc;
        DeliveryStatus = deliveryStatus;
        PreviousOtpHash = previousOtpHash;
        PreviousOtpExpiresAtUtc = previousOtpExpiresAtUtc;
        PreviousFailedAttempts = previousFailedAttempts;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public static PendingRegistration CreateInitial(
        string id,
        string username,
        string normalizedEmail,
        string passwordHash,
        string otpHash,
        DateTime utcNow,
        TimeSpan otpTtl,
        TimeSpan registrationTtl)
    {
        return new PendingRegistration(
            id: id,
            username: username,
            email: normalizedEmail,
            passwordHash: passwordHash,
            otpHash: otpHash,
            otpExpiresAtUtc: utcNow.Add(otpTtl),
            failedAttempts: 0,
            sendCount: 0,
            resendAvailableAtUtc: utcNow,
            deliveryStatus: DeliveryStatusSending,
            previousOtpHash: null,
            previousOtpExpiresAtUtc: null,
            previousFailedAttempts: null,
            createdAtUtc: utcNow,
            updatedAtUtc: utcNow,
            expiresAtUtc: utcNow.Add(registrationTtl));
    }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAtUtc;

    public bool IsOtpExpired(DateTime utcNow) => utcNow >= OtpExpiresAtUtc;

    public bool HasExceededMaxAttempts(int maxAttempts) => FailedAttempts >= maxAttempts;

    public bool CanResend(DateTime utcNow) => utcNow >= ResendAvailableAtUtc;

    public int GetRemainingCooldownSeconds(DateTime utcNow)
    {
        if (utcNow >= ResendAvailableAtUtc)
        {
            return 0;
        }

        return (int)Math.Ceiling((ResendAvailableAtUtc - utcNow).TotalSeconds);
    }

    public bool IsResendInProgress(DateTime utcNow, TimeSpan staleLockTimeout) =>
        string.Equals(DeliveryStatus, DeliveryStatusSending, StringComparison.Ordinal) &&
        UpdatedAtUtc > utcNow.Subtract(staleLockTimeout);

    /// <summary>
    /// Determines whether the current OTP can be backed up in Option 6.A (Save-Before-Send + Dual-Slot)
    /// so that if the resend SMTP delivery fails, the still-valid previous OTP can be cleanly restored.
    /// </summary>
    public bool CanBackupCurrentOtpForResend(DateTime utcNow, int maxAttempts) =>
        !string.IsNullOrWhiteSpace(OtpHash) &&
        !IsOtpExpired(utcNow) &&
        !HasExceededMaxAttempts(maxAttempts) &&
        (string.Equals(DeliveryStatus, DeliveryStatusSent, StringComparison.Ordinal) ||
         string.Equals(DeliveryStatus, DeliveryStatusFailed, StringComparison.Ordinal));
}
