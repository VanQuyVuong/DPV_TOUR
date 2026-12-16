using System.Text;
using System.Text.Json;

namespace DPV_BACKEND.Middleware;

/// <summary>
/// Buffers small JSON payloads on OTP send routes so ASP.NET Core Rate Limiter can inspect
/// the normalized email key synchronously without interfering with MVC model binding.
/// Never logs request body contents (passwords/OTPs).
/// </summary>
public sealed class OtpEmailPartitionMiddleware
{
    public const string NormalizedEmailItemKey = "Dpv.OtpNormalizedEmail";
    private const int MaxInspectBytes = 8 * 1024;

    private readonly RequestDelegate _next;

    public OtpEmailPartitionMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (HttpMethods.IsPost(context.Request.Method) &&
            IsOtpSendPath(context.Request.Path) &&
            context.Request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true &&
            (context.Request.ContentLength is null or <= MaxInspectBytes))
        {
            context.Request.EnableBuffering();

            try
            {
                using var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    bufferSize: 1024,
                    leaveOpen: true);

                var rawBody = await reader.ReadToEndAsync();
                if (!string.IsNullOrWhiteSpace(rawBody))
                {
                    using var document = JsonDocument.Parse(rawBody);
                    if (document.RootElement.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in document.RootElement.EnumerateObject())
                        {
                            if (string.Equals(prop.Name, "email", StringComparison.OrdinalIgnoreCase) &&
                                prop.Value.ValueKind == JsonValueKind.String)
                            {
                                var email = prop.Value.GetString()?.Trim().ToLowerInvariant();
                                if (!string.IsNullOrWhiteSpace(email))
                                {
                                    context.Items[NormalizedEmailItemKey] = email;
                                }

                                break;
                            }
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // Invalid JSON will be rejected cleanly by MVC model binding.
            }
            finally
            {
                context.Request.Body.Position = 0;
            }
        }

        await _next(context);
    }

    private static bool IsOtpSendPath(PathString path) =>
        path.Equals("/api/v1/auth/register/request-otp", StringComparison.OrdinalIgnoreCase) ||
        path.Equals("/api/v1/auth/register/resend-otp", StringComparison.OrdinalIgnoreCase);
}
