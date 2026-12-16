using System.Globalization;
using System.Text.Json;
using DPV.Application.Common.Exceptions;
using DPV_BACKEND.Common;

namespace DPV_BACKEND.Middleware;

public sealed class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            _logger.LogWarning(
                "Application error {ErrorCode} (HTTP {StatusCode}) on {Method} {Path}. TraceId={TraceId}",
                ex.ErrorCode,
                ex.StatusCode,
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            var lockedUntil = ex is LockedAppException lockedEx ? lockedEx.LockedUntilUtc : null;
            var retryAfter = ex is TooManyRequestsAppException rateLimitEx ? rateLimitEx.RetryAfterSeconds : null;

            if (retryAfter.HasValue && retryAfter.Value > 0 && !context.Response.HasStarted)
            {
                context.Response.Headers.RetryAfter = retryAfter.Value.ToString(CultureInfo.InvariantCulture);
            }

            var payload = new ApiError(
                Type: "about:blank",
                Title: ex.Message,
                Status: ex.StatusCode,
                Code: ex.ErrorCode,
                TraceId: context.TraceIdentifier,
                Errors: ex.Errors,
                LockedUntilUtc: lockedUntil,
                RetryAfterSeconds: retryAfter);

            await WriteErrorAsync(context, ex.StatusCode, payload);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception on {Method} {Path}. TraceId={TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            var payload = new ApiError(
                Type: "about:blank",
                Title: "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.",
                Status: StatusCodes.Status500InternalServerError,
                Code: "INTERNAL_SERVER_ERROR",
                TraceId: context.TraceIdentifier);

            await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, payload);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, ApiError error)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json; charset=utf-8";
        await context.Response.WriteAsync(JsonSerializer.Serialize(error, JsonOptions));
    }
}
