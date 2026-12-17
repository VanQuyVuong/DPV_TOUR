namespace DPV.Application.Features.Reports.DTOs;

public sealed record AdminDashboardRoleBreakdownDto(
    string RoleCode,
    string RoleName,
    long ActiveAccountCount,
    long TotalAssignedCount);

public sealed record AdminDashboardAccountMetricsDto(
    long Total,
    long Active,
    long Locked,
    long TemporarilyLocked,
    IReadOnlyList<AdminDashboardRoleBreakdownDto> ByRole);

public sealed record AdminDashboardCatalogMetricsDto(
    long DepartmentsTotal,
    long DepartmentsActive,
    long TourTypesTotal,
    long TourTypesActive,
    long CountriesTotal,
    long ProvincesTotal,
    long PlacesTotal,
    long LanguagesTotal);

public sealed record AdminDashboardOperationMetricsDto(
    long ToursTotal,
    IReadOnlyDictionary<string, long> ToursByStatus,
    long DeparturesTotal,
    IReadOnlyDictionary<string, long> DeparturesByStatus,
    long BookingsTotal,
    IReadOnlyDictionary<string, long> BookingsByStatus);

public sealed record AdminDashboardSummaryDto(
    DateTime GeneratedAtUtc,
    AdminDashboardAccountMetricsDto Accounts,
    AdminDashboardCatalogMetricsDto OrganizationAndCatalogs,
    AdminDashboardOperationMetricsDto Operations,
    long TotalAuditLogs,
    IReadOnlyList<AdminAuditLogSummaryDto> RecentAuditLogs);

public sealed record AdminCatalogQueryCriteria(
    string CatalogType,
    string CollectionName,
    string? Search,
    string? Status,
    int Page,
    int PageSize);

public sealed record AdminCatalogItemDto(
    string Id,
    string? Code,
    string Name,
    string Status,
    string? Description,
    string? Category,
    string? ParentId,
    string? ParentName,
    string? Address,
    DateTime? CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record AdminCatalogPageDto(
    string CatalogType,
    string CollectionName,
    IReadOnlyList<AdminCatalogItemDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
