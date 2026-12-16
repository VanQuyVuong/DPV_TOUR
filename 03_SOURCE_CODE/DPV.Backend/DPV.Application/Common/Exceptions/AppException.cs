namespace DPV.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }
    public IReadOnlyDictionary<string, string[]>? Errors { get; }

    protected AppException(
        int statusCode,
        string errorCode,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        Errors = errors;
    }
}

public sealed class ValidationAppException : AppException
{
    public ValidationAppException(
        IReadOnlyDictionary<string, string[]> errors,
        string message = "Dữ liệu đầu vào không hợp lệ.")
        : base(400, "VALIDATION_ERROR", message, errors)
    {
    }
}

public sealed class ConflictAppException : AppException
{
    public ConflictAppException(string errorCode, string message)
        : base(409, errorCode, message)
    {
    }
}

public sealed class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string errorCode, string message)
        : base(401, errorCode, message)
    {
    }
}

public sealed class ForbiddenAppException : AppException
{
    public ForbiddenAppException(string errorCode, string message)
        : base(403, errorCode, message)
    {
    }
}

public sealed class LockedAppException : AppException
{
    public DateTime? LockedUntilUtc { get; }

    public LockedAppException(string errorCode, string message, DateTime? lockedUntilUtc = null)
        : base(423, errorCode, message)
    {
        LockedUntilUtc = lockedUntilUtc;
    }
}

public sealed class NotFoundAppException : AppException
{
    public NotFoundAppException(string errorCode, string message)
        : base(404, errorCode, message)
    {
    }
}

public sealed class BadRequestAppException : AppException
{
    public BadRequestAppException(string errorCode, string message)
        : base(400, errorCode, message)
    {
    }
}

public sealed class TooManyRequestsAppException : AppException
{
    public int? RetryAfterSeconds { get; }

    public TooManyRequestsAppException(string errorCode, string message, int? retryAfterSeconds = null)
        : base(429, errorCode, message)
    {
        RetryAfterSeconds = retryAfterSeconds;
    }
}

public sealed class ServiceUnavailableAppException : AppException
{
    public ServiceUnavailableAppException(string errorCode, string message)
        : base(503, errorCode, message)
    {
    }
}
