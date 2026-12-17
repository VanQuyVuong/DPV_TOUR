using DPV.Application.Common.Exceptions;
using DPV.Domain.Entities;

namespace DPV.Application.Features.RolesAndPermissions.Validators;

public static class AdminRoleValidators
{
    public const int DefaultHistoryLimit = 20;
    public const int MaxHistoryLimit = 100;
    public const int MaxReasonLength = 500;
    public const int MaxIdLength = 64;

    public static (string AccountId, int HistoryLimit) ValidateGetAccountRoles(
        string? accountId,
        int historyLimit)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedId = accountId?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalizedId) || normalizedId.Length > MaxIdLength)
        {
            AddError(errors, "accountId", "Mã tài khoản không hợp lệ.");
        }

        if (historyLimit < 1 || historyLimit > MaxHistoryLimit)
        {
            AddError(errors, "historyLimit", $"Giới hạn lịch sử vai trò phải nằm trong khoảng 1 đến {MaxHistoryLimit}.");
        }

        ThrowIfErrors(errors);
        return (normalizedId, historyLimit);
    }

    public static (string AccountId, string RoleCode, string? Reason, DateTime? EndsAtUtc) ValidateAssignRole(
        string? accountId,
        string? roleCode,
        string? reason,
        DateTime? endsAtUtc,
        DateTime utcNow)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedId = accountId?.Trim() ?? string.Empty;
        var normalizedRoleCode = roleCode?.Trim().ToUpperInvariant() ?? string.Empty;
        var normalizedReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

        if (string.IsNullOrWhiteSpace(normalizedId) || normalizedId.Length > MaxIdLength)
        {
            AddError(errors, "accountId", "Mã tài khoản không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(normalizedRoleCode))
        {
            AddError(errors, "roleCode", "Mã vai trò là bắt buộc.");
        }
        else if (!Role.IsOfficialRoleCode(normalizedRoleCode))
        {
            AddError(
                errors,
                "roleCode",
                $"Mã vai trò không hợp lệ. Chỉ chấp nhận: {string.Join(", ", Role.OfficialRoleCodes)}.");
        }

        if (normalizedReason is not null && normalizedReason.Length > MaxReasonLength)
        {
            AddError(errors, "reason", $"Lý do không được vượt quá {MaxReasonLength} ký tự.");
        }

        DateTime? normalizedEndsAtUtc = null;
        if (endsAtUtc.HasValue)
        {
            normalizedEndsAtUtc = endsAtUtc.Value.Kind == DateTimeKind.Utc
                ? endsAtUtc.Value
                : endsAtUtc.Value.ToUniversalTime();

            if (normalizedEndsAtUtc.Value <= utcNow)
            {
                AddError(errors, "endsAtUtc", "Thời điểm kết thúc hiệu lực phải lớn hơn thời điểm hiện tại (UTC).");
            }
        }

        ThrowIfErrors(errors);
        return (normalizedId, normalizedRoleCode, normalizedReason, normalizedEndsAtUtc);
    }

    public static (string AccountId, string RoleCode, string? Reason) ValidateRevokeRole(
        string? accountId,
        string? roleCode,
        string? reason)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedId = accountId?.Trim() ?? string.Empty;
        var normalizedRoleCode = roleCode?.Trim().ToUpperInvariant() ?? string.Empty;
        var normalizedReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

        if (string.IsNullOrWhiteSpace(normalizedId) || normalizedId.Length > MaxIdLength)
        {
            AddError(errors, "accountId", "Mã tài khoản không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(normalizedRoleCode))
        {
            AddError(errors, "roleCode", "Mã vai trò là bắt buộc.");
        }
        else if (!Role.IsOfficialRoleCode(normalizedRoleCode))
        {
            AddError(
                errors,
                "roleCode",
                $"Mã vai trò không hợp lệ. Chỉ chấp nhận: {string.Join(", ", Role.OfficialRoleCodes)}.");
        }

        if (normalizedReason is not null && normalizedReason.Length > MaxReasonLength)
        {
            AddError(errors, "reason", $"Lý do không được vượt quá {MaxReasonLength} ký tự.");
        }

        ThrowIfErrors(errors);
        return (normalizedId, normalizedRoleCode, normalizedReason);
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
