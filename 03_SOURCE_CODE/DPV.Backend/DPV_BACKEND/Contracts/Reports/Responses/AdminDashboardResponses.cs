namespace DPV_BACKEND.Contracts.Reports.Responses;

public sealed record AdminDashboardRoleBreakdownResponse(
    string RoleCode,
    string RoleName,
    long ActiveAccountCount,
    long TotalAssignedCount);

public sealed record AdminDashboardAccountMetricsResponse(
    long Total,
    long Active,
    long Locked,
    long TemporarilyLocked,
    IReadOnlyList<AdminDashboardRoleBreakdownResponse> ByRole);

public sealed record AdminDashboardCatalogMetricsResponse(
    long DepartmentsTotal,
    long DepartmentsActive,
    long TourTypesTotal,
    long TourTypesActive,
    long CountriesTotal,
    long ProvincesTotal,
    long PlacesTotal,
    long LanguagesTotal);

public sealed record AdminDashboardOperationMetricsResponse(
    long ToursTotal,
    IReadOnlyDictionary<string, long> ToursByStatus,
    long DeparturesTotal,
    IReadOnlyDictionary<string, long> DeparturesByStatus,
    long BookingsTotal,
    IReadOnlyDictionary<string, long> BookingsByStatus);

public sealed record AdminDashboardSummaryResponse(
    DateTime GeneratedAtUtc,
    AdminDashboardAccountMetricsResponse Accounts,
    AdminDashboardCatalogMetricsResponse OrganizationAndCatalogs,
    AdminDashboardOperationMetricsResponse Operations,
    long TotalAuditLogs,
    IReadOnlyList<AdminAuditLogSummaryResponse> RecentAuditLogs);

public sealed record AdminCatalogItemResponse(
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

public sealed record PagedAdminCatalogResponse(
    string CatalogType,
    string CollectionName,
    IReadOnlyList<AdminCatalogItemResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
