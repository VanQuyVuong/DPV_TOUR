using DPV.Application.Common.Exceptions;
using DPV.Domain.Common;

namespace DPV.Application.Features.Guides.Validators;

public static class GuideQueryValidators
{
    public const int DefaultSchedulePage = 1;
    public const int DefaultSchedulePageSize = 20;
    public const int MaxSchedulePageSize = 100;

    public const int DefaultPassengersPage = 1;
    public const int DefaultPassengersPageSize = 50;
    public const int MaxPassengersPageSize = 200;

    public const int MaxSearchLength = 100;
    public const int MaxPassengerTypeLength = 50;

    public static (
        string Scope,
        string? DepartureStatus,
        string? GuideRole,
        string? Search,
        DateTime? FromDateUtc,
        DateTime? ToDateUtc) ValidateScheduleQuery(
        string? scope,
        string? departureStatus,
        string? guideRole,
        string? search,
        DateTime? fromDateUtc,
        DateTime? toDateUtc,
        int page,
        int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        if (page < 1)
        {
            AddError(errors, "page", "Trang phải lớn hơn hoặc bằng 1.");
        }

        if (pageSize < 1 || pageSize > MaxSchedulePageSize)
        {
            AddError(errors, "pageSize", $"Số bản ghi mỗi trang phải nằm trong khoảng 1 đến {MaxSchedulePageSize}.");
        }

        var normalizedScope = string.IsNullOrWhiteSpace(scope)
            ? GuideScheduleRules.ScopeActiveUpcoming
            : scope.Trim().ToUpperInvariant();

        if (!GuideScheduleRules.IsValidScope(normalizedScope))
        {
            AddError(
                errors,
                "scope",
                $"Phạm vi lọc không hợp lệ. Chỉ chấp nhận: {string.Join(", ", GuideScheduleRules.AllowedScopes)}.");
        }

        var normalizedDepartureStatus = string.IsNullOrWhiteSpace(departureStatus)
            ? null
            : departureStatus.Trim().ToUpperInvariant();

        if (normalizedDepartureStatus is not null &&
            !GuideScheduleRules.IsOfficialDepartureStatus(normalizedDepartureStatus))
        {
            AddError(
                errors,
                "departureStatus",
                $"Trạng thái đợt khởi hành không hợp lệ. Chỉ chấp nhận: {string.Join(", ", GuideScheduleRules.OfficialDepartureStatuses)}.");
        }

        var normalizedGuideRole = string.IsNullOrWhiteSpace(guideRole)
            ? null
            : guideRole.Trim().ToUpperInvariant();

        if (normalizedGuideRole is not null &&
            !GuideScheduleRules.IsValidGuideRole(normalizedGuideRole))
        {
            AddError(
                errors,
                "guideRole",
                $"Vai trò phân công không hợp lệ. Chỉ chấp nhận: {string.Join(", ", GuideScheduleRules.OfficialGuideRoles)}.");
        }

        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (normalizedSearch is not null && normalizedSearch.Length > MaxSearchLength)
        {
            AddError(errors, "search", $"Từ khóa tìm kiếm không được vượt quá {MaxSearchLength} ký tự.");
        }

        var normalizedFrom = NormalizeToUtc(fromDateUtc);
        var normalizedTo = NormalizeToUtc(toDateUtc);
        if (normalizedFrom.HasValue && normalizedTo.HasValue && normalizedFrom.Value > normalizedTo.Value)
        {
            AddError(errors, "fromDateUtc", "Ngày bắt đầu không được lớn hơn ngày kết thúc.");
        }

        ThrowIfErrors(errors);

        return (
            normalizedScope,
            normalizedDepartureStatus,
            normalizedGuideRole,
            normalizedSearch,
            normalizedFrom,
            normalizedTo);
    }

    public static string ValidateDepartureId(string? departureId)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalized = departureId?.Trim() ?? string.Empty;

        if (!IsValidObjectIdHex(normalized))
        {
            AddError(errors, "departureId", "Mã đợt khởi hành không hợp lệ.");
        }

        ThrowIfErrors(errors);
        return normalized.ToLowerInvariant();
    }

    public static (string DepartureId, string? Search, string? PassengerType) ValidatePassengersQuery(
        string? departureId,
        string? search,
        string? passengerType,
        int page,
        int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedId = departureId?.Trim() ?? string.Empty;

        if (!IsValidObjectIdHex(normalizedId))
        {
            AddError(errors, "departureId", "Mã đợt khởi hành không hợp lệ.");
        }

        if (page < 1)
        {
            AddError(errors, "page", "Trang phải lớn hơn hoặc bằng 1.");
        }

        if (pageSize < 1 || pageSize > MaxPassengersPageSize)
        {
            AddError(errors, "pageSize", $"Số hành khách mỗi trang phải nằm trong khoảng 1 đến {MaxPassengersPageSize}.");
        }

        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (normalizedSearch is not null && normalizedSearch.Length > MaxSearchLength)
        {
            AddError(errors, "search", $"Từ khóa tìm kiếm không được vượt quá {MaxSearchLength} ký tự.");
        }

        var normalizedPassengerType = string.IsNullOrWhiteSpace(passengerType)
            ? null
            : passengerType.Trim().ToUpperInvariant();

        if (normalizedPassengerType is not null && normalizedPassengerType.Length > MaxPassengerTypeLength)
        {
            AddError(errors, "passengerType", $"Loại hành khách không được vượt quá {MaxPassengerTypeLength} ký tự.");
        }

        ThrowIfErrors(errors);

        return (normalizedId.ToLowerInvariant(), normalizedSearch, normalizedPassengerType);
    }

    private static bool IsValidObjectIdHex(string value) =>
        value.Length == 24 && value.All(static c =>
            (c >= '0' && c <= '9') ||
            (c >= 'a' && c <= 'f') ||
            (c >= 'A' && c <= 'F'));

    private static DateTime? NormalizeToUtc(DateTime? value)
    {
        if (!value.HasValue)
        {
            return null;
        }

        return value.Value.Kind switch
        {
            DateTimeKind.Utc => value.Value,
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
        };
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
