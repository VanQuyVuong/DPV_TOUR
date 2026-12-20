using DPV.Application.Common.Exceptions;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Users.Validators;

public static class AdminAccountValidators
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxSearchLength = 100;
    public const int MaxReasonLength = 500;

    public static (string? Search, string? RoleCode, string? Status) ValidateListQuery(
        string? search,
        string? roleCode,
        string? status,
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

        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (normalizedSearch is not null && normalizedSearch.Length > MaxSearchLength)
        {
            AddError(errors, "search", $"Từ khóa tìm kiếm không được vượt quá {MaxSearchLength} ký tự.");
        }

        var normalizedRole = string.IsNullOrWhiteSpace(roleCode) ? null : roleCode.Trim().ToUpperInvariant();
        if (normalizedRole is not null && !Role.OfficialRoleCodes.Contains(normalizedRole, StringComparer.Ordinal))
        {
            AddError(
                errors,
                "role",
                $"Mã vai trò không hợp lệ. Chỉ chấp nhận: {string.Join(", ", Role.OfficialRoleCodes)}.");
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToUpperInvariant();
        if (normalizedStatus is not null && !Account.IsValidStatus(normalizedStatus))
        {
            AddError(
                errors,
                "status",
                $"Trạng thái tài khoản không hợp lệ. Chỉ chấp nhận: {string.Join(", ", Account.AllowedStatuses)}.");
        }

        ThrowIfErrors(errors);
        return (normalizedSearch, normalizedRole, normalizedStatus);
    }

    public static string ValidateAccountId(string? accountId)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalized = accountId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalized))
        {
            AddError(errors, "accountId", "Mã tài khoản là bắt buộc.");
        }
        else if (normalized.Length > 64)
        {
            AddError(errors, "accountId", "Mã tài khoản không hợp lệ.");
        }

        ThrowIfErrors(errors);
        return normalized;
    }

    public static (string AccountId, string Status, string? Reason) ValidateUpdateStatus(
        string? accountId,
        string? status,
        string? reason)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedId = accountId?.Trim() ?? string.Empty;
        var normalizedStatus = status?.Trim().ToUpperInvariant() ?? string.Empty;
        var normalizedReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

        if (string.IsNullOrWhiteSpace(normalizedId) || normalizedId.Length > 64)
        {
            AddError(errors, "accountId", "Mã tài khoản không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(normalizedStatus))
        {
            AddError(errors, "status", "Trạng thái tài khoản mới là bắt buộc.");
        }
        else if (!Account.IsValidStatus(normalizedStatus))
        {
            AddError(
                errors,
                "status",
                $"Trạng thái tài khoản không hợp lệ. Chỉ chấp nhận: {string.Join(", ", Account.AllowedStatuses)}.");
        }

        if (normalizedReason is not null && normalizedReason.Length > MaxReasonLength)
        {
            AddError(errors, "reason", $"Lý do không được vượt quá {MaxReasonLength} ký tự.");
        }

        ThrowIfErrors(errors);
        return (normalizedId, normalizedStatus, normalizedReason);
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
