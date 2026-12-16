namespace DPV.Domain.Entities;

/// <summary>
/// Domain entity representing an entry in the official TAI_KHOAN collection.
/// Pure domain model — no MongoDB or transport dependencies.
/// </summary>
public sealed class Account
{
    public const string ActiveStatus = "HOAT_DONG";
    public const string LockedStatus = "DA_KHOA";

    public static readonly IReadOnlyList<string> AllowedStatuses =
    [
        ActiveStatus,
        LockedStatus
    ];

    public static bool IsValidStatus(string? status) =>
        string.Equals(status, ActiveStatus, StringComparison.Ordinal) ||
        string.Equals(status, LockedStatus, StringComparison.Ordinal);

    public string Id { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Status { get; private set; } = ActiveStatus;
    public bool IsEmailVerified { get; private set; }
    public string? PhoneNumber { get; private set; }
    public int FailedLoginCount { get; private set; }
    public DateTime? LockedUntilUtc { get; private set; }
    public DateTime? LastLoginAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; private set; }

    public Account(
        string id,
        string username,
        string email,
        string passwordHash,
        string status,
        bool isEmailVerified,
        string? phoneNumber,
        int failedLoginCount,
        DateTime? lockedUntilUtc,
        DateTime? lastLoginAtUtc,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
    {
        Id = id;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        Status = status;
        IsEmailVerified = isEmailVerified;
        PhoneNumber = phoneNumber;
        FailedLoginCount = failedLoginCount < 0 ? 0 : failedLoginCount;
        LockedUntilUtc = lockedUntilUtc;
        LastLoginAtUtc = lastLoginAtUtc;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = updatedAtUtc;
    }

    public static Account CreateVerifiedCustomerRegistration(
        string id,
        string username,
        string normalizedEmail,
        string passwordHash,
        DateTime utcNow)
    {
        return new Account(
            id: id,
            username: username,
            email: normalizedEmail,
            passwordHash: passwordHash,
            status: ActiveStatus,
            isEmailVerified: true,
            phoneNumber: null,
            failedLoginCount: 0,
            lockedUntilUtc: null,
            lastLoginAtUtc: null,
            createdAtUtc: utcNow,
            updatedAtUtc: utcNow);
    }

    public static Account CreateSeededAccount(
        string id,
        string username,
        string normalizedEmail,
        string passwordHash,
        DateTime utcNow)
    {
        return new Account(
            id: id,
            username: username,
            email: normalizedEmail,
            passwordHash: passwordHash,
            status: ActiveStatus,
            isEmailVerified: true,
            phoneNumber: null,
            failedLoginCount: 0,
            lockedUntilUtc: null,
            lastLoginAtUtc: null,
            createdAtUtc: utcNow,
            updatedAtUtc: utcNow);
    }

    public bool IsActive() =>
        string.Equals(Status, ActiveStatus, StringComparison.Ordinal);

    public bool IsAdministrativelyLocked() =>
        string.Equals(Status, LockedStatus, StringComparison.Ordinal);

    public bool CanTransitionAdministrativeStatusTo(string targetStatus) =>
        IsValidStatus(Status) &&
        IsValidStatus(targetStatus) &&
        !string.Equals(Status, targetStatus, StringComparison.Ordinal);

    public bool IsLocked(DateTime utcNow) =>
        LockedUntilUtc.HasValue && LockedUntilUtc.Value > utcNow;

    /// <summary>
    /// Applies an administrative status change strictly between HOAT_DONG and DA_KHOA.
    /// Locking (HOAT_DONG -> DA_KHOA) preserves temporary lockout telemetry (FailedLoginCount, LockedUntilUtc).
    /// Unlocking (DA_KHOA -> HOAT_DONG) also clears temporary brute-force lockout counters
    /// so the unlocked account can authenticate immediately without hitting a stale 423 lockout.
    /// </summary>
    public void ApplyAdministrativeStatus(string targetStatus, DateTime utcNow)
    {
        if (!IsValidStatus(Status))
        {
            throw new InvalidOperationException(
                $"Trạng thái nguồn hiện tại '{Status}' không hợp lệ cho thao tác khóa/mở khóa hành chính.");
        }

        if (!IsValidStatus(targetStatus))
        {
            throw new ArgumentException($"Trạng thái tài khoản không hợp lệ: '{targetStatus}'.", nameof(targetStatus));
        }

        var wasAdministrativelyLocked = IsAdministrativelyLocked();
        Status = targetStatus;
        UpdatedAtUtc = utcNow;

        if (wasAdministrativelyLocked && string.Equals(targetStatus, ActiveStatus, StringComparison.Ordinal))
        {
            FailedLoginCount = 0;
            LockedUntilUtc = null;
        }
    }

    /// <summary>
    /// Records a failed password login attempt. Temporary lockout uses FailedLoginCount and LockedUntilUtc
    /// without altering the business Status (trang_thai).
    /// </summary>
    public bool RecordFailedLogin(DateTime utcNow, int maxFailedAttempts, TimeSpan lockoutDuration)
    {
        if (LockedUntilUtc.HasValue && LockedUntilUtc.Value <= utcNow)
        {
            FailedLoginCount = 0;
            LockedUntilUtc = null;
        }

        FailedLoginCount++;
        UpdatedAtUtc = utcNow;

        if (FailedLoginCount >= maxFailedAttempts)
        {
            LockedUntilUtc = utcNow.Add(lockoutDuration);
            return true;
        }

        return false;
    }

    public void RecordSuccessfulLogin(DateTime utcNow)
    {
        FailedLoginCount = 0;
        LockedUntilUtc = null;
        LastLoginAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }
}
