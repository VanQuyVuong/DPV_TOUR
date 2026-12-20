using DPV.Application.Common.Exceptions;
using DPV.Application.Features.Reports.DTOs;

namespace DPV.Application.Features.Reports.Validators;

public static class AdminCatalogValidators
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxSearchLength = 100;
    public const int MaxStatusLength = 50;
    public const int DefaultRecentAuditLimit = 8;

    public const string CatalogTourTypes = "tour-types";
    public const string CatalogDepartments = "departments";
    public const string CatalogCountries = "countries";
    public const string CatalogProvinces = "provinces";
    public const string CatalogPlaces = "places";
    public const string CatalogLanguages = "languages";

    public static readonly IReadOnlyDictionary<string, string> AllowedCatalogCollections =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [CatalogTourTypes] = "LOAI_TOUR",
            [CatalogDepartments] = "BAN",
            [CatalogCountries] = "QUOC_GIA",
            [CatalogProvinces] = "TINH_THANH",
            [CatalogPlaces] = "DIA_DIEM",
            [CatalogLanguages] = "NGON_NGU"
        };

    public static AdminCatalogQueryCriteria ValidateCatalogQuery(
        string? catalogType,
        string? search,
        string? status,
        int page,
        int pageSize)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var normalizedType = catalogType?.Trim().ToLowerInvariant() ?? string.Empty;

        string collectionName = string.Empty;
        if (string.IsNullOrWhiteSpace(normalizedType) ||
            !AllowedCatalogCollections.TryGetValue(normalizedType, out collectionName!))
        {
            AddError(
                errors,
                "catalogType",
                $"Loại danh mục không hợp lệ. Chỉ hỗ trợ: {string.Join(", ", AllowedCatalogCollections.Keys)}.");
        }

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

        var normalizedStatus = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToUpperInvariant();
        if (normalizedStatus is not null && normalizedStatus.Length > MaxStatusLength)
        {
            AddError(errors, "status", $"Trạng thái lọc không được vượt quá {MaxStatusLength} ký tự.");
        }

        ThrowIfErrors(errors);

        return new AdminCatalogQueryCriteria(
            CatalogType: normalizedType,
            CollectionName: collectionName,
            Search: normalizedSearch,
            Status: normalizedStatus,
            Page: page,
            PageSize: pageSize);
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
