using DPV_DESKTOP.Models.Api;

namespace DPV_DESKTOP.Services.Api;

public interface IDesktopAuthApiService
{
    string ApiBaseUrl { get; }
    DesktopSessionState? CurrentSession { get; }
    void ConfigureApiBaseUrl(string baseUrl);
    Task<LoginApiResponse> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
    Task<CurrentUserApiResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default);
    Task<RoleWorkspaceAccessApiResponse> VerifyWorkspaceAccessAsync(string roleCode, CancellationToken cancellationToken = default);
    void SetSelectedRole(string roleCode);
    void SignOut();
}

public sealed class DesktopAuthApiService : IDesktopAuthApiService
{
    private readonly IDesktopApiClient _apiClient;
    private DesktopSessionState? _currentSession;

    public DesktopAuthApiService(IDesktopApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public string ApiBaseUrl => _apiClient.BaseUrl;
    public DesktopSessionState? CurrentSession => _currentSession;

    public void ConfigureApiBaseUrl(string baseUrl) => _apiClient.ConfigureBaseUrl(baseUrl);

    public async Task<LoginApiResponse> LoginAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.PostAsync<LoginApiRequest, LoginApiResponse>(
            "/api/v1/auth/login",
            new LoginApiRequest(username.Trim(), password),
            cancellationToken).ConfigureAwait(false);

        _apiClient.SetAccessToken(response.AccessToken);
        var defaultRole = response.User.Roles.FirstOrDefault() ?? string.Empty;
        _currentSession = new DesktopSessionState(
            AccessToken: response.AccessToken,
            ExpiresAtUtc: DateTime.UtcNow.AddSeconds(Math.Max(60, response.ExpiresInSeconds)),
            User: response.User,
            SelectedRoleCode: defaultRole,
            ApiBaseUrl: _apiClient.BaseUrl);

        return response;
    }

    public Task<CurrentUserApiResponse> GetCurrentUserAsync(CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<CurrentUserApiResponse>("/api/v1/auth/me", cancellationToken);

    public Task<RoleWorkspaceAccessApiResponse> VerifyWorkspaceAccessAsync(
        string roleCode,
        CancellationToken cancellationToken = default)
    {
        var slug = MapRoleCodeToWorkspaceSlug(roleCode);
        return _apiClient.GetAsync<RoleWorkspaceAccessApiResponse>($"/api/v1/workspaces/{slug}", cancellationToken);
    }

    public void SetSelectedRole(string roleCode)
    {
        if (_currentSession is not null)
        {
            _currentSession = _currentSession with { SelectedRoleCode = roleCode };
        }
    }

    public void SignOut()
    {
        _currentSession = null;
        _apiClient.SetAccessToken(null);
    }

    public static string MapRoleCodeToWorkspaceSlug(string roleCode) =>
        roleCode.Trim().ToUpperInvariant() switch
        {
            "ADMIN" => "admin",
            "QUAN_LY_TONG" => "quan-ly-tong",
            "TRUONG_BAN" => "truong-ban",
            "HDV" => "hdv",
            "KHACH_HANG" => "khach-hang",
            _ => throw new ArgumentOutOfRangeException(nameof(roleCode), $"Mã vai trò không hợp lệ: '{roleCode}'.")
        };

    public static string GetRoleDisplayName(string roleCode) =>
        roleCode.Trim().ToUpperInvariant() switch
        {
            "ADMIN" => "Quản trị viên (ADMIN)",
            "QUAN_LY_TONG" => "Quản lý tổng (QUAN_LY_TONG)",
            "TRUONG_BAN" => "Trưởng ban (TRUONG_BAN)",
            "HDV" => "Hướng dẫn viên (HDV)",
            "KHACH_HANG" => "Khách hàng (KHACH_HANG)",
            _ => roleCode
        };
}

// ============================================================================
// ADMIN API SERVICE (ADM-01..ADM-05)
// ============================================================================

public interface IAdminApiService
{
    Task<AdminDashboardSummaryApiResponse> GetDashboardAsync(int recentAuditLimit = 10, CancellationToken cancellationToken = default);
    Task<PagedAccountsApiResponse> GetAccountsAsync(string? search, string? role, string? status, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<AdminAccountDetailApiResponse> GetAccountDetailAsync(string accountId, CancellationToken cancellationToken = default);
    Task<UpdateAccountStatusApiResponse> UpdateAccountStatusAsync(string accountId, string status, string? reason, CancellationToken cancellationToken = default);
    Task<AdminRoleCatalogApiResponse> GetRolesAsync(bool includePermissions = true, CancellationToken cancellationToken = default);
    Task<AccountRoleAssignmentsApiResponse> GetAccountRolesAsync(string accountId, int historyLimit = 30, CancellationToken cancellationToken = default);
    Task<AssignAccountRoleApiResponse> AssignAccountRoleAsync(string accountId, string roleCode, string? reason = null, DateTime? endsAtUtc = null, CancellationToken cancellationToken = default);
    Task<RevokeAccountRoleApiResponse> RevokeAccountRoleAsync(string accountId, string roleCode, string? reason = null, CancellationToken cancellationToken = default);
    Task<PagedAuditLogsApiResponse> GetAuditLogsAsync(string? action, string? resourceType, string? result, string? search, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<AdminAuditLogDetailApiResponse> GetAuditLogDetailAsync(string auditLogId, CancellationToken cancellationToken = default);
    Task<AdminSelfProfileApiResponse> GetMyProfileAsync(CancellationToken cancellationToken = default);
    Task<UpdateAdminSelfProfileApiResponse> UpdateMyProfileAsync(UpdateAdminSelfProfileApiRequest request, CancellationToken cancellationToken = default);
    Task<PagedAdminCatalogApiResponse> GetCatalogAsync(string catalogType, string? search = null, string? status = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}

public sealed class AdminApiService : IAdminApiService
{
    private readonly IDesktopApiClient _apiClient;

    public AdminApiService(IDesktopApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public Task<AdminDashboardSummaryApiResponse> GetDashboardAsync(int recentAuditLimit = 10, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<AdminDashboardSummaryApiResponse>($"/api/v1/admin/dashboard?recentAuditLimit={recentAuditLimit}", cancellationToken);

    public Task<PagedAccountsApiResponse> GetAccountsAsync(
        string? search,
        string? role,
        string? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("search", search),
            ("role", role),
            ("status", status),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedAccountsApiResponse>($"/api/v1/admin/accounts{query}", cancellationToken);
    }

    public Task<AdminAccountDetailApiResponse> GetAccountDetailAsync(string accountId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<AdminAccountDetailApiResponse>($"/api/v1/admin/accounts/{Uri.EscapeDataString(accountId)}", cancellationToken);

    public Task<UpdateAccountStatusApiResponse> UpdateAccountStatusAsync(
        string accountId,
        string status,
        string? reason,
        CancellationToken cancellationToken = default) =>
        _apiClient.PatchAsync<UpdateAccountStatusApiRequest, UpdateAccountStatusApiResponse>(
            $"/api/v1/admin/accounts/{Uri.EscapeDataString(accountId)}/status",
            new UpdateAccountStatusApiRequest(status, string.IsNullOrWhiteSpace(reason) ? null : reason.Trim()),
            cancellationToken);

    public Task<AdminRoleCatalogApiResponse> GetRolesAsync(bool includePermissions = true, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<AdminRoleCatalogApiResponse>($"/api/v1/admin/roles?includePermissions={includePermissions.ToString().ToLowerInvariant()}", cancellationToken);

    public Task<AccountRoleAssignmentsApiResponse> GetAccountRolesAsync(string accountId, int historyLimit = 30, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<AccountRoleAssignmentsApiResponse>(
            $"/api/v1/admin/accounts/{Uri.EscapeDataString(accountId)}/roles?historyLimit={historyLimit}",
            cancellationToken);

    public Task<AssignAccountRoleApiResponse> AssignAccountRoleAsync(
        string accountId,
        string roleCode,
        string? reason = null,
        DateTime? endsAtUtc = null,
        CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<AssignAccountRoleApiRequest, AssignAccountRoleApiResponse>(
            $"/api/v1/admin/accounts/{Uri.EscapeDataString(accountId)}/roles",
            new AssignAccountRoleApiRequest(roleCode, string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(), endsAtUtc),
            cancellationToken);

    public Task<RevokeAccountRoleApiResponse> RevokeAccountRoleAsync(
        string accountId,
        string roleCode,
        string? reason = null,
        CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<RevokeAccountRoleApiRequest, RevokeAccountRoleApiResponse>(
            $"/api/v1/admin/accounts/{Uri.EscapeDataString(accountId)}/roles/{Uri.EscapeDataString(roleCode)}/revoke",
            new RevokeAccountRoleApiRequest(string.IsNullOrWhiteSpace(reason) ? null : reason.Trim()),
            cancellationToken);

    public Task<PagedAuditLogsApiResponse> GetAuditLogsAsync(
        string? action,
        string? resourceType,
        string? result,
        string? search,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("action", action),
            ("resourceType", resourceType),
            ("result", result),
            ("search", search),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedAuditLogsApiResponse>($"/api/v1/admin/audit-logs{query}", cancellationToken);
    }

    public Task<AdminAuditLogDetailApiResponse> GetAuditLogDetailAsync(string auditLogId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<AdminAuditLogDetailApiResponse>($"/api/v1/admin/audit-logs/{Uri.EscapeDataString(auditLogId)}", cancellationToken);

    public Task<AdminSelfProfileApiResponse> GetMyProfileAsync(CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<AdminSelfProfileApiResponse>("/api/v1/admin/profile/me", cancellationToken);

    public Task<UpdateAdminSelfProfileApiResponse> UpdateMyProfileAsync(UpdateAdminSelfProfileApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PatchAsync<UpdateAdminSelfProfileApiRequest, UpdateAdminSelfProfileApiResponse>("/api/v1/admin/profile/me", request, cancellationToken);

    public Task<PagedAdminCatalogApiResponse> GetCatalogAsync(
        string catalogType,
        string? search = null,
        string? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("search", search),
            ("status", status),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedAdminCatalogApiResponse>($"/api/v1/admin/catalogs/{Uri.EscapeDataString(catalogType)}{query}", cancellationToken);
    }
}

// ============================================================================
// DEPARTMENT HEAD (TRUONG_BAN) API SERVICE (TB-01..TB-06)
// ============================================================================

public interface IDepartmentHeadApiService
{
    Task<DepartmentHeadDashboardApiResponse> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<PagedDepartmentToursApiResponse> GetReviewQueueAsync(string? search = null, string? departmentId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<TourReviewDetailApiResponse> GetTourDetailAsync(string tourId, CancellationToken cancellationToken = default);
    Task<TourReviewActionApiResponse> ApproveTourAsync(string tourId, CancellationToken cancellationToken = default);
    Task<TourReviewActionApiResponse> RequestTourChangesAsync(string tourId, string reason, CancellationToken cancellationToken = default);
    Task<PagedDepartmentToursApiResponse> GetDepartmentToursAsync(string? status = null, string? search = null, string? departmentId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<PagedDepartmentDeparturesApiResponse> GetDeparturesAsync(string? status = null, string? tourId = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}

public sealed class DepartmentHeadApiService : IDepartmentHeadApiService
{
    private readonly IDesktopApiClient _apiClient;

    public DepartmentHeadApiService(IDesktopApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public Task<DepartmentHeadDashboardApiResponse> GetDashboardAsync(CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<DepartmentHeadDashboardApiResponse>("/api/v1/department-head/dashboard", cancellationToken);

    public Task<PagedDepartmentToursApiResponse> GetReviewQueueAsync(
        string? search = null,
        string? departmentId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("search", search),
            ("departmentId", departmentId),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedDepartmentToursApiResponse>($"/api/v1/department-head/tours/review-queue{query}", cancellationToken);
    }

    public Task<TourReviewDetailApiResponse> GetTourDetailAsync(string tourId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<TourReviewDetailApiResponse>($"/api/v1/department-head/tours/{Uri.EscapeDataString(tourId)}", cancellationToken);

    public Task<TourReviewActionApiResponse> ApproveTourAsync(string tourId, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<object, TourReviewActionApiResponse>(
            $"/api/v1/department-head/tours/{Uri.EscapeDataString(tourId)}/approve",
            body: null,
            cancellationToken);

    public Task<TourReviewActionApiResponse> RequestTourChangesAsync(string tourId, string reason, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<RequestTourChangesApiRequest, TourReviewActionApiResponse>(
            $"/api/v1/department-head/tours/{Uri.EscapeDataString(tourId)}/request-changes",
            new RequestTourChangesApiRequest(reason.Trim()),
            cancellationToken);

    public Task<PagedDepartmentToursApiResponse> GetDepartmentToursAsync(
        string? status = null,
        string? search = null,
        string? departmentId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("status", status),
            ("search", search),
            ("departmentId", departmentId),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedDepartmentToursApiResponse>($"/api/v1/department-head/tours{query}", cancellationToken);
    }

    public Task<PagedDepartmentDeparturesApiResponse> GetDeparturesAsync(
        string? status = null,
        string? tourId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("status", status),
            ("tourId", tourId),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedDepartmentDeparturesApiResponse>($"/api/v1/department-head/departures{query}", cancellationToken);
    }
}

// ============================================================================
// GUIDE (HDV) API SERVICE (HDV-01..HDV-03)
// ============================================================================

public interface IGuideApiService
{
    Task<PagedGuideDeparturesApiResponse> GetMyDeparturesAsync(string? scope = "ACTIVE_UPCOMING", string? departureStatus = null, string? guideRole = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<GuideDepartureDetailApiResponse> GetDepartureDetailAsync(string departureId, CancellationToken cancellationToken = default);
    Task<PagedGuidePassengersApiResponse> GetDeparturePassengersAsync(string departureId, string? search = null, string? passengerType = null, int page = 1, int pageSize = 25, CancellationToken cancellationToken = default);
}

public sealed class GuideApiService : IGuideApiService
{
    private readonly IDesktopApiClient _apiClient;

    public GuideApiService(IDesktopApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public Task<PagedGuideDeparturesApiResponse> GetMyDeparturesAsync(
        string? scope = "ACTIVE_UPCOMING",
        string? departureStatus = null,
        string? guideRole = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("scope", scope),
            ("departureStatus", departureStatus),
            ("guideRole", guideRole),
            ("search", search),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedGuideDeparturesApiResponse>($"/api/v1/guides/me/departures{query}", cancellationToken);
    }

    public Task<GuideDepartureDetailApiResponse> GetDepartureDetailAsync(string departureId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<GuideDepartureDetailApiResponse>($"/api/v1/departures/{Uri.EscapeDataString(departureId)}/guide-detail", cancellationToken);

    public Task<PagedGuidePassengersApiResponse> GetDeparturePassengersAsync(
        string departureId,
        string? search = null,
        string? passengerType = null,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("search", search),
            ("passengerType", passengerType),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedGuidePassengersApiResponse>(
            $"/api/v1/departures/{Uri.EscapeDataString(departureId)}/passengers{query}",
            cancellationToken);
    }
}

internal static class ApiQueryBuilder
{
    public static string Build(params (string Key, string? Value)[] parameters)
    {
        var parts = new List<string>();
        foreach (var (key, value) in parameters)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                parts.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value.Trim())}");
            }
        }

        return parts.Count == 0 ? string.Empty : "?" + string.Join("&", parts);
    }
}
