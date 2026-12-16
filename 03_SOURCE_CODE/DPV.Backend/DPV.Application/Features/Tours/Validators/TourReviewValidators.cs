using System.Globalization;
using DPV.Application.Common.Exceptions;
using DPV.Domain.Common;

namespace DPV.Application.Features.Tours.Validators;

public static class TourReviewValidators
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxSearchLength = 100;
    public const int MinRejectionReasonLength = 10;
    public const int MaxRejectionReasonLength = 1000;

    public static string ValidateObjectId(string? id, string fieldName)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalized = id?.Trim() ?? string.Empty;

        if (!IsHexObjectId(normalized))
        {
            AddError(errors, fieldName, $"Mã '{fieldName}' không hợp lệ (yêu cầu ObjectId 24 ký tự hex).");
        }

        ThrowIfErrors(errors);
        return normalized;
    }

    public static (string? Search, string? DepartmentId, int Page, int PageSize) ValidateReviewQueueQuery(
        string? search,
        string? departmentId,
        int page,
        int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        ValidatePaging(page, pageSize, errors);
        var normalizedSearch = ValidateSearch(search, errors);
        var normalizedDepartmentId = ValidateOptionalObjectId(departmentId, "departmentId", errors);

        ThrowIfErrors(errors);
        return (normalizedSearch, normalizedDepartmentId, page, pageSize);
    }

    public static (string? Status, string? Search, string? DepartmentId, int Page, int PageSize) ValidateDepartmentToursQuery(
        string? status,
        string? search,
        string? departmentId,
        int page,
        int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        ValidatePaging(page, pageSize, errors);
        var normalizedSearch = ValidateSearch(search, errors);
        var normalizedDepartmentId = ValidateOptionalObjectId(departmentId, "departmentId", errors);

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToUpperInvariant();
        if (normalizedStatus is not null && !TourReviewRules.IsValidTourStatus(normalizedStatus))
        {
            AddError(
                errors,
                "status",
                $"Trạng thái tour không hợp lệ. Chỉ chấp nhận: {string.Join(", ", TourReviewRules.AllTourStatuses)}.");
        }

        ThrowIfErrors(errors);
        return (normalizedStatus, normalizedSearch, normalizedDepartmentId, page, pageSize);
    }

    public static (DateTime? FromDateUtc, DateTime? ToDateUtc, string? Status, string? TourId, int Page, int PageSize)
        ValidateDeparturesQuery(
            DateTime? fromDate,
            DateTime? toDate,
            string? status,
            string? tourId,
            int page,
            int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        ValidatePaging(page, pageSize, errors);

        DateTime? fromUtc = fromDate?.ToUniversalTime();
        DateTime? toUtc = toDate?.ToUniversalTime();

        if (fromUtc.HasValue && toUtc.HasValue && fromUtc.Value > toUtc.Value)
        {
            AddError(errors, "toDate", "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
        }

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToUpperInvariant();
        if (normalizedStatus is not null && !TourReviewRules.IsValidDepartureStatus(normalizedStatus))
        {
            AddError(
                errors,
                "status",
                $"Trạng thái đợt khởi hành không hợp lệ. Chỉ chấp nhận: {string.Join(", ", TourReviewRules.AllDepartureStatuses)}.");
        }

        var normalizedTourId = ValidateOptionalObjectId(tourId, "tourId", errors);

        ThrowIfErrors(errors);
        return (fromUtc, toUtc, normalizedStatus, normalizedTourId, page, pageSize);
    }

    public static (string TourId, string Reason) ValidateRequestChanges(string? tourId, string? reason)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedTourId = tourId?.Trim() ?? string.Empty;
        var normalizedReason = reason?.Trim() ?? string.Empty;

        if (!IsHexObjectId(normalizedTourId))
        {
            AddError(errors, "tourId", "Mã tour không hợp lệ (yêu cầu ObjectId 24 ký tự hex).");
        }

        if (string.IsNullOrWhiteSpace(normalizedReason))
        {
            AddError(errors, "reason", "Vui lòng nhập lý do yêu cầu chỉnh sửa tour.");
        }
        else if (normalizedReason.Length < MinRejectionReasonLength)
        {
            AddError(errors, "reason", $"Lý do yêu cầu chỉnh sửa phải có ít nhất {MinRejectionReasonLength} ký tự.");
        }
        else if (normalizedReason.Length > MaxRejectionReasonLength)
        {
            AddError(errors, "reason", $"Lý do yêu cầu chỉnh sửa không được vượt quá {MaxRejectionReasonLength} ký tự.");
        }

        ThrowIfErrors(errors);
        return (normalizedTourId, normalizedReason);
    }

    private static void ValidatePaging(int page, int pageSize, Dictionary<string, List<string>> errors)
    {
        if (page < 1)
        {
            AddError(errors, "page", "Trang phải lớn hơn hoặc bằng 1.");
        }

        if (pageSize < 1 || pageSize > MaxPageSize)
        {
            AddError(errors, "pageSize", $"Số bản ghi mỗi trang phải nằm trong khoảng 1 đến {MaxPageSize}.");
        }
    }

    private static string? ValidateSearch(string? search, Dictionary<string, List<string>> errors)
    {
        var normalized = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (normalized is not null && normalized.Length > MaxSearchLength)
        {
            AddError(errors, "search", $"Từ khóa tìm kiếm không được vượt quá {MaxSearchLength} ký tự.");
        }

        return normalized;
    }

    private static string? ValidateOptionalObjectId(
        string? value,
        string fieldName,
        Dictionary<string, List<string>> errors)
    {
        var normalized = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (normalized is not null && !IsHexObjectId(normalized))
        {
            AddError(errors, fieldName, $"Mã '{fieldName}' không hợp lệ (yêu cầu ObjectId 24 ký tự hex).");
        }

        return normalized;
    }

    private static bool IsHexObjectId(string value)
    {
        if (value.Length != 24)
        {
            return false;
        }

        foreach (var ch in value)
        {
            var isHex = (ch >= '0' && ch <= '9')
                || (ch >= 'a' && ch <= 'f')
                || (ch >= 'A' && ch <= 'F');
            if (!isHex)
            {
                return false;
            }
        }

        return true;
    }

    private static void AddError(Dictionary<string, List<string>> errors, string field, string message)
    {
        if (!errors.TryGetValue(field, out var list))
        {
            list = new List<string>();
            errors[field] = list;
        }

        list.Add(message);
    }

    private static void ThrowIfErrors(Dictionary<string, List<string>> errors)
    {
        if (errors.Count > 0)
        {
            throw new ValidationAppException(
                errors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToArray(), StringComparer.Ordinal));
        }
    }
}
