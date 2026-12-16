using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.DTOs;
using DPV.Application.Features.Identity.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Identity.Commands;

public sealed record ResendRegisterOtpCommand(string Email);

/// <summary>
/// Resends a fresh 6-digit registration OTP using approved Option 6.A (Save-Before-Send + Backup previous OTP):
/// 1. Atomically acquires DANG_GUI lock, backs up the previous still-valid OTP (hash, expiry, failed attempts),
///    and stores the new OTP hash with reset failed attempts.
/// 2. Sends SMTP outside any MongoDB transaction.
/// 3. On SMTP success: marks DA_GUI, increments send count, sets 60s cooldown, clears backup.
/// 4. On SMTP failure: restores the backed-up previous OTP (or expires the undelivered new OTP if no valid backup),
///    marks GUI_THAT_BAI, and does NOT penalize cooldown or send count.
/// Old and new OTP can NEVER both be valid simultaneously because verification checks ONLY otp_hash.
/// </summary>
public sealed class ResendRegisterOtpCommandHandler
{
    private static readonly TimeSpan StaleSendLockTimeout = TimeSpan.FromSeconds(30);

    private const string GenericResendMessage =
        "Nếu email đang có yêu cầu đăng ký chờ xác minh hợp lệ, mã OTP mới đã được gửi.";

    private readonly IPendingRegistrationRepository _pendingRegistrationRepository;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ResendRegisterOtpCommandHandler(
        IPendingRegistrationRepository pendingRegistrationRepository,
        IOtpService otpService,
        IEmailService emailService,
        IDateTimeProvider dateTimeProvider)
    {
        _pendingRegistrationRepository = pendingRegistrationRepository ?? throw new ArgumentNullException(nameof(pendingRegistrationRepository));
        _otpService = otpService ?? throw new ArgumentNullException(nameof(otpService));
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<ResendRegisterOtpResultDto> HandleAsync(
        ResendRegisterOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        IdentityValidators.ValidateResendRegisterOtp(command);

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var utcNow = _dateTimeProvider.UtcNow;
        var policy = _otpService.Policy;

        var pending = await _pendingRegistrationRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (pending is null)
        {
            // Level A anti-enumeration: do not reveal whether an email has an active pending registration.
            return new ResendRegisterOtpResultDto(
                Email: normalizedEmail,
                OtpExpiresInSeconds: policy.OtpExpiryMinutes * 60,
                ResendAfterSeconds: policy.ResendCooldownSeconds,
                RemainingResends: null,
                Message: GenericResendMessage);
        }

        if (pending.IsExpired(utcNow))
        {
            await _pendingRegistrationRepository.DeleteByIdAsync(pending.Id, cancellationToken);
            throw new BadRequestAppException(
                "REGISTRATION_EXPIRED",
                "Phiên đăng ký đã hết hạn sau 30 phút. Vui lòng đăng ký lại từ đầu.");
        }

        if (pending.IsResendInProgress(utcNow, StaleSendLockTimeout))
        {
            throw new TooManyRequestsAppException(
                "OTP_RESEND_IN_PROGRESS",
                "Yêu cầu gửi lại OTP đang được xử lý. Vui lòng thử lại sau giây lát.",
                retryAfterSeconds: 5);
        }

        if (!pending.CanResend(utcNow))
        {
            var retryAfter = pending.GetRemainingCooldownSeconds(utcNow);
            throw new TooManyRequestsAppException(
                "OTP_COOLDOWN_ACTIVE",
                $"Vui lòng đợi {retryAfter} giây trước khi yêu cầu gửi lại mã OTP.",
                retryAfterSeconds: retryAfter);
        }

        if (pending.SendCount >= policy.MaxSendsPerHour)
        {
            throw new TooManyRequestsAppException(
                "OTP_RATE_LIMIT_EXCEEDED",
                $"Bạn đã đạt giới hạn tối đa {policy.MaxSendsPerHour} lần gửi OTP trong 1 giờ. Vui lòng thử lại sau.",
                retryAfterSeconds: 3600);
        }

        var newOtpCode = _otpService.GenerateCode();
        var newOtpHash = _otpService.ComputeHash(normalizedEmail, newOtpCode);
        var newOtpExpiresAtUtc = utcNow.AddMinutes(policy.OtpExpiryMinutes);

        var canBackup = pending.CanBackupCurrentOtpForResend(utcNow, policy.MaxFailedAttempts);
        var backupOtpHash = canBackup ? pending.OtpHash : null;
        var backupOtpExpiresAtUtc = canBackup ? pending.OtpExpiresAtUtc : (DateTime?)null;
        var backupFailedAttempts = canBackup ? pending.FailedAttempts : (int?)null;

        var lockedPending = await _pendingRegistrationRepository.TryBeginResendAsync(
            pendingId: pending.Id,
            expectedOtpHash: pending.OtpHash,
            expectedUpdatedAtUtc: pending.UpdatedAtUtc,
            newOtpHash: newOtpHash,
            newOtpExpiresAtUtc: newOtpExpiresAtUtc,
            backupOtpHash: backupOtpHash,
            backupOtpExpiresAtUtc: backupOtpExpiresAtUtc,
            backupFailedAttempts: backupFailedAttempts,
            maxSendsPerHour: policy.MaxSendsPerHour,
            utcNow: utcNow,
            staleLockCutoffUtc: utcNow.Subtract(StaleSendLockTimeout),
            cancellationToken: cancellationToken);

        if (lockedPending is null)
        {
            throw new TooManyRequestsAppException(
                "OTP_RESEND_IN_PROGRESS",
                "Yêu cầu gửi lại OTP đang được xử lý bởi một yêu cầu khác. Vui lòng thử lại sau giây lát.",
                retryAfterSeconds: 5);
        }

        try
        {
            await _emailService.SendRegistrationOtpEmailAsync(
                recipientEmail: lockedPending.Email,
                username: lockedPending.Username,
                otpCode: newOtpCode,
                otpExpiryMinutes: policy.OtpExpiryMinutes,
                cancellationToken: cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            var rollbackAtUtc = _dateTimeProvider.UtcNow;
            try
            {
                await _pendingRegistrationRepository.RollbackResendFailureAsync(
                    pendingId: lockedPending.Id,
                    expectedNewOtpHash: newOtpHash,
                    restoredOtpHash: backupOtpHash,
                    restoredOtpExpiresAtUtc: backupOtpExpiresAtUtc,
                    restoredFailedAttempts: backupFailedAttempts,
                    updatedAtUtc: rollbackAtUtc,
                    cancellationToken: CancellationToken.None);
            }
            catch
            {
                // Best-effort restore; stale lock expires cleanly if DB is momentarily unavailable.
            }

            throw new ServiceUnavailableAppException(
                "EMAIL_DELIVERY_FAILED",
                "Không thể gửi lại mã OTP lúc này. Nếu mã OTP trước đó còn hiệu lực, bạn vẫn có thể sử dụng hoặc thử gửi lại.");
        }

        var completedAtUtc = _dateTimeProvider.UtcNow;
        await _pendingRegistrationRepository.CompleteResendSuccessAsync(
            pendingId: lockedPending.Id,
            expectedNewOtpHash: newOtpHash,
            resendAvailableAtUtc: completedAtUtc.AddSeconds(policy.ResendCooldownSeconds),
            updatedAtUtc: completedAtUtc,
            cancellationToken: CancellationToken.None);

        var remainingResends = Math.Max(0, policy.MaxSendsPerHour - (lockedPending.SendCount + 1));

        return new ResendRegisterOtpResultDto(
            Email: normalizedEmail,
            OtpExpiresInSeconds: policy.OtpExpiryMinutes * 60,
            ResendAfterSeconds: policy.ResendCooldownSeconds,
            RemainingResends: remainingResends,
            Message: GenericResendMessage);
    }
}
