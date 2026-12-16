namespace DPV.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendRegistrationOtpEmailAsync(
        string recipientEmail,
        string username,
        string otpCode,
        int otpExpiryMinutes,
        CancellationToken cancellationToken = default);
}
