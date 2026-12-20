using System.Text.RegularExpressions;
using DPV.Application.Common.Exceptions;
using DPV.Application.Features.Reports.DTOs;

namespace DPV.Application.Features.Reports.Validators;

public static partial class AdminAuditLogValidators
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxFilterLength = 100;
    public const int MaxIdLength = 64;

    private static readonly string[] SensitiveKeyMarkers =
    [
        "password",
        "passwd",
        "pwd",
        "token",
        "otp",
        "secret",
        "apikey",
        "api_key",
        "privatekey",
        "private_key",
        "credential"
    ];

    public static AdminAuditLogQueryCriteria ValidateListQuery(
        string? action,
        string? resourceType,
        string? tableName,
        string? actorAccountId,
        string? resourceId,
        string? result,
        DateTime? fromUtc,
        DateTime? toUtc,
        string? search,
        int page,
        int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        if (page < 1)
        {
            AddError(errors, "page", "Trang phải lớn hơn hoặc bằng 1.");
        }

        if (pageSize < 1 || pageSize > MaxPageSize)
        {
            AddError(errors, "pageSize", $"Số bản ghi mỗi trang phải nằm trong khoảng 1 đến {MaxPageSize}.");
        }

        var normalizedAction = NormalizeUpper(action);
        if (normalizedAction is not null && normalizedAction.Length > MaxFilterLength)
        {
            AddError(errors, "action", $"Mã hành động không được vượt quá {MaxFilterLength} ký tự.");
        }

        var normalizedResourceType = NormalizeUpper(resourceType);
        if (normalizedResourceType is not null && normalizedResourceType.Length > MaxFilterLength)
        {
            AddError(errors, "resourceType", $"Loại tài nguyên không được vượt quá {MaxFilterLength} ký tự.");
        }

        var normalizedTableName = NormalizeUpper(tableName);
        if (normalizedTableName is not null && normalizedTableName.Length > MaxFilterLength)
        {
            AddError(errors, "tableName", $"Tên bảng không được vượt quá {MaxFilterLength} ký tự.");
        }

        var normalizedActorId = NormalizeTrim(actorAccountId);
        if (normalizedActorId is not null && !IsHexObjectId(normalizedActorId))
        {
            AddError(errors, "actorAccountId", "Mã tài khoản thao tác phải là ObjectId 24 ký tự hex hợp lệ.");
        }

        var normalizedResourceId = NormalizeTrim(resourceId);
        if (normalizedResourceId is not null && !IsHexObjectId(normalizedResourceId))
        {
            AddError(errors, "resourceId", "Mã tài nguyên phải là ObjectId 24 ký tự hex hợp lệ.");
        }

        var normalizedResult = NormalizeUpper(result);
        if (normalizedResult is not null && normalizedResult.Length > MaxFilterLength)
        {
            AddError(errors, "result", $"Kết quả không được vượt quá {MaxFilterLength} ký tự.");
        }

        var normalizedSearch = NormalizeTrim(search);
        if (normalizedSearch is not null && normalizedSearch.Length > MaxFilterLength)
        {
            AddError(errors, "search", $"Từ khóa tìm kiếm không được vượt quá {MaxFilterLength} ký tự.");
        }

        var utcFrom = NormalizeUtc(fromUtc);
        var utcTo = NormalizeUtc(toUtc);
        if (utcFrom.HasValue && utcTo.HasValue && utcFrom.Value > utcTo.Value)
        {
            AddError(errors, "fromUtc", "Thời điểm bắt đầu (fromUtc) không được lớn hơn thời điểm kết thúc (toUtc).");
        }

        ThrowIfErrors(errors);

        return new AdminAuditLogQueryCriteria(
            Action: normalizedAction,
            ResourceType: normalizedResourceType,
            TableName: normalizedTableName,
            ActorAccountId: normalizedActorId,
            ResourceId: normalizedResourceId,
            Result: normalizedResult,
            FromUtc: utcFrom,
            ToUtc: utcTo,
            Search: normalizedSearch,
            Page: page,
            PageSize: pageSize);
    }

    public static string ValidateAuditLogId(string? auditLogId)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalized = auditLogId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalized) || normalized.Length > MaxIdLength || !IsHexObjectId(normalized))
        {
            AddError(errors, "auditLogId", "Mã nhật ký hệ thống không hợp lệ.");
        }

        ThrowIfErrors(errors);
        return normalized;
    }

    /// <summary>
    /// Defensive redaction filter ensuring sensitive keys (password*, token*, otp*, secret*, etc.)
    /// are stripped from audit payload dictionaries before leaving the Application layer.
    /// </summary>
    public static IReadOnlyDictionary<string, string?>? SanitizeAuditPayload(
        IReadOnlyDictionary<string, string?>? payload)
    {
        if (payload is null || payload.Count == 0)
        {
            return null;
        }

        var sanitized = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var kvp in payload)
        {
            if (IsSensitiveKey(kvp.Key))
            {
                continue;
            }

            sanitized[kvp.Key] = kvp.Value;
        }

        return sanitized.Count == 0 ? null : sanitized;
    }

    public static bool IsSensitiveKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        var lowered = key.Trim().ToLowerInvariant();
        foreach (var marker in SensitiveKeyMarkers)
        {
            if (lowered.Contains(marker, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsHexObjectId(string value) => HexObjectIdRegex().IsMatch(value);

    [GeneratedRegex("^[0-9a-fA-F]{24}$", RegexOptions.CultureInvariant)]
    private static partial Regex HexObjectIdRegex();

    private static string? NormalizeTrim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeUpper(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

    private static DateTime? NormalizeUtc(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return value.Value.Kind == DateTimeKind.Utc
            ? value.Value
            : value.Value.ToUniversalTime();
    }

    private static void AddError(Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list))
        {
            list = [];
            errors[key] = list;
        }

        list.Add(message);
    }

    private static void ThrowIfErrors(Dictionary<string, List<string>> errors)
    {
        if (errors.Count == 0)
        {
            return;
        }

        var mapped = errors.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.ToArray(),
            StringComparer.Ordinal);

        throw new ValidationAppException(mapped);
    }
}
