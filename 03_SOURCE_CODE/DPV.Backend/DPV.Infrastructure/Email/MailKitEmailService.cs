using System.Net;
using DPV.Application.Common.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace DPV.Infrastructure.Email;

/// <summary>
/// MailKit SMTP implementation of IEmailService.
/// Supports local Mailpit (no TLS/no auth), Gmail SMTP (STARTTLS + App Password),
/// and Production SMTP purely through configuration / secret store.
/// Never logs OTP codes or SMTP credentials.
/// </summary>
public sealed class MailKitEmailService : IEmailService
{
    private readonly SmtpOptions _options;
    private readonly ILogger<MailKitEmailService> _logger;

    public MailKitEmailService(SmtpOptions options, ILogger<MailKitEmailService> logger)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SendRegistrationOtpEmailAsync(
        string recipientEmail,
        string username,
        string otpCode,
        int otpExpiryMinutes,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Host))
        {
            throw new InvalidOperationException("Thiếu cấu hình 'Smtp:Host'.");
        }

        if (string.IsNullOrWhiteSpace(_options.FromAddress))
        {
            throw new InvalidOperationException("Thiếu cấu hình 'Smtp:FromAddress'.");
        }

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
        message.To.Add(MailboxAddress.Parse(recipientEmail));
        message.Subject = "[DPV TOUR] Mã OTP xác minh đăng ký tài khoản";

        var safeUsername = WebUtility.HtmlEncode(username);
        var safeOtp = WebUtility.HtmlEncode(otpCode);

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"""
                Xin chào {username},

                Mã OTP xác minh đăng ký tài khoản DPV TOUR của bạn là: {otpCode}

                Mã có hiệu lực trong {otpExpiryMinutes} phút và chỉ sử dụng một lần.
                Nếu bạn không thực hiện yêu cầu đăng ký này, vui lòng bỏ qua email này và không chia sẻ mã cho bất kỳ ai.

                Trân trọng,
                DPV TOUR
                """,
            HtmlBody = $"""
                <div style="font-family: Arial, sans-serif; line-height: 1.6; color: #1f2937; max-width: 520px; margin: 0 auto;">
                  <h2 style="color: #0f766e; margin-bottom: 12px;">DPV TOUR — Xác minh đăng ký tài khoản</h2>
                  <p>Xin chào <strong>{safeUsername}</strong>,</p>
                  <p>Mã OTP xác minh email đăng ký tài khoản của bạn là:</p>
                  <div style="font-size: 32px; font-weight: 700; letter-spacing: 8px; padding: 16px 24px; background: #f0fdfa; border: 1px solid #99f6e4; border-radius: 8px; text-align: center; color: #0f172a; margin: 16px 0;">
                    {safeOtp}
                  </div>
                  <p>Mã có hiệu lực trong <strong>{otpExpiryMinutes} phút</strong> và chỉ sử dụng một lần.</p>
                  <p style="font-size: 13px; color: #64748b;">Nếu bạn không thực hiện yêu cầu đăng ký này, vui lòng bỏ qua email này và tuyệt đối không chia sẻ mã OTP cho bất kỳ ai.</p>
                </div>
                """
        };

        message.Body = bodyBuilder.ToMessageBody();

        var socketOptions = ResolveSocketOptions(_options);

        using var client = new SmtpClient();
        client.Timeout = Math.Clamp(_options.TimeoutSeconds, 5, 60) * 1000;

        try
        {
            await client.ConnectAsync(_options.Host, _options.Port, socketOptions, cancellationToken);

            if (!string.IsNullOrWhiteSpace(_options.Username))
            {
                await client.AuthenticateAsync(_options.Username, _options.Password, cancellationToken);
            }

            await client.SendAsync(new SendRequest(message), cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            _logger.LogInformation(
                "Dispatched registration OTP email via SMTP host {SmtpHost}:{SmtpPort}.",
                _options.Host,
                _options.Port);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(
                ex,
                "Failed to send registration OTP email via SMTP host {SmtpHost}:{SmtpPort}.",
                _options.Host,
                _options.Port);
            throw;
        }
    }

    private static SecureSocketOptions ResolveSocketOptions(SmtpOptions options)
    {
        if (options.UseSsl)
        {
            return SecureSocketOptions.SslOnConnect;
        }

        if (options.UseStartTls)
        {
            return SecureSocketOptions.StartTls;
        }

        return SecureSocketOptions.None;
    }
}
