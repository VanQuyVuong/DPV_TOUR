using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IPendingRegistrationRepository
{
    string GenerateId();

    Task<PendingRegistration?> GetByEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Attempts to insert a new pending registration. Returns false when a concurrent request
    /// has already inserted a pending record for the same normalized email (unique index 11000).
    /// </summary>
    Task<bool> TryCreateAsync(
        PendingRegistration pendingRegistration,
        CancellationToken cancellationToken = default);

    Task MarkInitialSendSucceededAsync(
        string pendingId,
        DateTime resendAvailableAtUtc,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default);

    Task DeleteByIdAsync(
        string pendingId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteIfExpiredByEmailAsync(
        string normalizedEmail,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Option 6.A (Save-Before-Send + Backup OTP): Atomically transitions an eligible pending record
    /// into DANG_GUI with the new OTP hash while parking the previous valid OTP in backup fields.
    /// Returns null if a concurrent request modified or locked the record.
    /// </summary>
    Task<PendingRegistration?> TryBeginResendAsync(
        string pendingId,
        string expectedOtpHash,
        DateTime expectedUpdatedAtUtc,
        string newOtpHash,
        DateTime newOtpExpiresAtUtc,
        string? backupOtpHash,
        DateTime? backupOtpExpiresAtUtc,
        int? backupFailedAttempts,
        int maxSendsPerHour,
        DateTime utcNow,
        DateTime staleLockCutoffUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Completes Option 6.A resend after SMTP succeeds: sets DA_GUI, increments send count,
    /// applies cooldown, and clears backup fields.
    /// </summary>
    Task CompleteResendSuccessAsync(
        string pendingId,
        string expectedNewOtpHash,
        DateTime resendAvailableAtUtc,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Compensates Option 6.A resend after SMTP fails: restores the valid previous OTP (if backed up)
    /// or invalidates the undelivered new OTP, sets GUI_THAT_BAI, and does NOT penalize cooldown/send count.
    /// </summary>
    Task RollbackResendFailureAsync(
        string pendingId,
        string expectedNewOtpHash,
        string? restoredOtpHash,
        DateTime? restoredOtpExpiresAtUtc,
        int? restoredFailedAttempts,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically increments failed OTP verification attempts for the current OTP hash only.
    /// </summary>
    Task<int> IncrementFailedAttemptsAsync(
        string pendingId,
        string expectedOtpHash,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically deletes and returns the pending registration inside the active MongoDB transaction
    /// only if the OTP hash still matches, the registration/OTP has not expired, and attempts are below limit.
    /// </summary>
    Task<PendingRegistration?> FindOneAndDeleteForVerificationAsync(
        string pendingId,
        string expectedOtpHash,
        DateTime utcNow,
        int maxFailedAttempts,
        CancellationToken cancellationToken = default);
}
