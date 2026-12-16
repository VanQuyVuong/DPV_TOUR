using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Identity.DTOs;
using DPV.Application.Features.Identity.Validators;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Identity.Commands;

public sealed record RequestRegisterOtpCommand(
    string Username,
    string Email,
    string Password);

/// <summary>
/// Initiates public KHACH_HANG registration by creating a pending record in DANG_KY_CHO_XAC_MINH
/// and dispatching a 6-digit OTP via email.
/// Implements Level A account enumeration protection: existing accounts or active pending records
/// receive the same generic 202 Accepted response without overwriting data or sending duplicate emails.
/// </summary>
public sealed class RequestRegisterOtpCommandHandler
{
    private const string GenericAcceptedMessage =
        "Nếu thông tin đăng ký hợp lệ và chưa được sử dụng, mã OTP xác minh đã được gửi đến email của bạn.";

    private readonly IAccountRepository _accountRepository;
    private readonly IPendingRegistrationRepository _pendingRegistrationRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RequestRegisterOtpCommandHandler(
        IAccountRepository accountRepository,
        IPendingRegistrationRepository pendingRegistrationRepository,
        IPasswordHasher passwordHasher,
        IOtpService otpService,
        IEmailService emailService,
        IDateTimeProvider dateTimeProvider)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _pendingRegistrationRepository = pendingRegistrationRepository ?? throw new ArgumentNullException(nameof(pendingRegistrationRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _otpService = otpService ?? throw new ArgumentNullException(nameof(otpService));
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<RequestRegisterOtpResultDto> HandleAsync(
        RequestRegisterOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        IdentityValidators.ValidateRequestRegisterOtp(command);

        var username = command.Username.Trim();
        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var utcNow = _dateTimeProvider.UtcNow;
        var policy = _otpService.Policy;

        var genericResult = new RequestRegisterOtpResultDto(
            Email: normalizedEmail,
            OtpExpiresInSeconds: policy.OtpExpiryMinutes * 60,
            ResendAfterSeconds: policy.ResendCooldownSeconds,
            RegistrationExpiresAtUtc: utcNow.AddMinutes(policy.PendingRegistrationExpiryMinutes),
            Message: GenericAcceptedMessage);

        // Level A anti-enumeration: check existing TAI_KHOAN without revealing which identifier matched.
        if (await _accountRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken) ||
            await _accountRepository.ExistsByUsernameAsync(username, cancellationToken))
        {
            return genericResult;
        }

        // Proactively remove an expired pending record for this email (do not rely solely on MongoDB TTL monitor).
        await _pendingRegistrationRepository.DeleteIfExpiredByEmailAsync(normalizedEmail, utcNow, cancellationToken);

        // If an unexpired pending registration already exists, do NOT overwrite username/password or bypass cooldown.
        var existingPending = await _pendingRegistrationRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingPending is not null && !existingPending.IsExpired(utcNow))
        {
            return genericResult;
        }

        var passwordHash = _passwordHasher.Hash(command.Password);
        var otpCode = _otpService.GenerateCode();
        var otpHash = _otpService.ComputeHash(normalizedEmail, otpCode);

        var pending = PendingRegistration.CreateInitial(
            id: _pendingRegistrationRepository.GenerateId(),
            username: username,
            normalizedEmail: normalizedEmail,
            passwordHash: passwordHash,
            otpHash: otpHash,
            utcNow: utcNow,
            otpTtl: TimeSpan.FromMinutes(policy.OtpExpiryMinutes),
            registrationTtl: TimeSpan.FromMinutes(policy.PendingRegistrationExpiryMinutes));

        // Save-Before-Send: persist pending record first so a post-SMTP crash still leaves the OTP verifiable.
        var created = await _pendingRegistrationRepository.TryCreateAsync(pending, cancellationToken);
        if (!created)
        {
            // A concurrent request for the same email won the unique index race; return generic 202 without duplicate email.
            return genericResult;
        }

        try
        {
            await _emailService.SendRegistrationOtpEmailAsync(
                recipientEmail: normalizedEmail,
                username: username,
                otpCode: otpCode,
                otpExpiryMinutes: policy.OtpExpiryMinutes,
                cancellationToken: cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Compensating delete: no OTP reached the user, so remove the pending record to allow clean retry.
            try
            {
                await _pendingRegistrationRepository.DeleteByIdAsync(pending.Id, CancellationToken.None);
            }
            catch
            {
                // Best-effort compensation; TTL will also clean up if DB is momentarily unavailable.
            }

            throw new ServiceUnavailableAppException(
                "EMAIL_DELIVERY_FAILED",
                "Không thể gửi email xác minh OTP lúc này. Vui lòng thử lại sau.");
        }

        var sentAtUtc = _dateTimeProvider.UtcNow;
        await _pendingRegistrationRepository.MarkInitialSendSucceededAsync(
            pending.Id,
            resendAvailableAtUtc: sentAtUtc.AddSeconds(policy.ResendCooldownSeconds),
            updatedAtUtc: sentAtUtc,
            cancellationToken: CancellationToken.None);

        return genericResult;
    }
}
