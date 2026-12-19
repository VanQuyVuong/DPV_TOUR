using DPV_DESKTOP.Models.Api;

namespace DPV_DESKTOP.Services.Api;

// ============================================================================
// MANAGER (QUAN_LY_TONG) API SERVICE (MGR-01..MGR-03 + Media Upload)
// ============================================================================

public interface IManagerApiService
{
    Task<ManagerDashboardApiResponse> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<ManagerLookupsApiResponse> GetLookupsAsync(CancellationToken cancellationToken = default);

    // MGR-01: Departments & Assignments
    Task<PagedManagerDepartmentsApiResponse> GetDepartmentsAsync(string? search = null, string? status = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<ManagerDepartmentDetailApiResponse> GetDepartmentDetailAsync(string departmentId, CancellationToken cancellationToken = default);
    Task<ManagerDepartmentSummaryApiDto> CreateDepartmentAsync(CreateManagerDepartmentApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartmentSummaryApiDto> UpdateDepartmentAsync(string departmentId, UpdateManagerDepartmentApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartmentSummaryApiDto> UpdateDepartmentStatusAsync(string departmentId, string status, CancellationToken cancellationToken = default);
    Task<ManagerDepartmentAssignmentApiDto> AssignDepartmentStaffAsync(string departmentId, AssignDepartmentStaffApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartmentAssignmentApiDto> EndDepartmentAssignmentAsync(string departmentId, string assignmentId, CancellationToken cancellationToken = default);

    // MGR-02: Tours & Lifecycle
    Task<PagedManagerToursApiResponse> GetToursAsync(string? status = null, string? departmentId = null, string? tourTypeId = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<ManagerTourDetailApiResponse> GetTourDetailAsync(string tourId, CancellationToken cancellationToken = default);
    Task<ManagerTourDetailApiResponse> CreateTourAsync(CreateManagerTourApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerTourDetailApiResponse> UpdateTourAsync(string tourId, UpdateManagerTourApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerTourActionApiResponse> TriggerTourActionAsync(string tourId, string action, CancellationToken cancellationToken = default);
    Task<UploadedTourMediaApiResponse> UploadTourImageAsync(string filePath, CancellationToken cancellationToken = default);

    // MGR-03: Departures, Itineraries & Guide Assignments
    Task<PagedManagerDeparturesApiResponse> GetDeparturesAsync(string? tourId = null, string? status = null, DateTime? fromDate = null, DateTime? toDate = null, string? search = null, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<ManagerDepartureDetailApiResponse> GetDepartureDetailAsync(string departureId, CancellationToken cancellationToken = default);
    Task<ManagerDepartureDetailApiResponse> CreateDepartureAsync(CreateManagerDepartureApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartureDetailApiResponse> UpdateDepartureAsync(string departureId, UpdateManagerDepartureApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartureDetailApiResponse> UpdateDepartureStatusAsync(string departureId, string status, CancellationToken cancellationToken = default);
    Task<ManagerDepartureDetailApiResponse> SaveDepartureItineraryAsync(string departureId, SaveDepartureItineraryApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartureGuideAssignmentApiDto> AssignDepartureGuideAsync(string departureId, AssignDepartureGuideApiRequest request, CancellationToken cancellationToken = default);
    Task<ManagerDepartureGuideAssignmentApiDto> CancelDepartureGuideAsync(string departureId, string assignmentId, CancellationToken cancellationToken = default);
}

public sealed class ManagerApiService : IManagerApiService
{
    private readonly IDesktopApiClient _apiClient;

    public ManagerApiService(IDesktopApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    public Task<ManagerDashboardApiResponse> GetDashboardAsync(CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<ManagerDashboardApiResponse>("/api/v1/manager/dashboard", cancellationToken);

    public Task<ManagerLookupsApiResponse> GetLookupsAsync(CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<ManagerLookupsApiResponse>("/api/v1/manager/lookups", cancellationToken);

    // ===== MGR-01 =====

    public Task<PagedManagerDepartmentsApiResponse> GetDepartmentsAsync(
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
        return _apiClient.GetAsync<PagedManagerDepartmentsApiResponse>($"/api/v1/manager/departments{query}", cancellationToken);
    }

    public Task<ManagerDepartmentDetailApiResponse> GetDepartmentDetailAsync(string departmentId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<ManagerDepartmentDetailApiResponse>($"/api/v1/manager/departments/{Uri.EscapeDataString(departmentId)}", cancellationToken);

    public Task<ManagerDepartmentSummaryApiDto> CreateDepartmentAsync(CreateManagerDepartmentApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<CreateManagerDepartmentApiRequest, ManagerDepartmentSummaryApiDto>("/api/v1/manager/departments", request, cancellationToken);

    public Task<ManagerDepartmentSummaryApiDto> UpdateDepartmentAsync(string departmentId, UpdateManagerDepartmentApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PutAsync<UpdateManagerDepartmentApiRequest, ManagerDepartmentSummaryApiDto>(
            $"/api/v1/manager/departments/{Uri.EscapeDataString(departmentId)}", request, cancellationToken);

    public Task<ManagerDepartmentSummaryApiDto> UpdateDepartmentStatusAsync(string departmentId, string status, CancellationToken cancellationToken = default) =>
        _apiClient.PatchAsync<UpdateManagerDepartmentStatusApiRequest, ManagerDepartmentSummaryApiDto>(
            $"/api/v1/manager/departments/{Uri.EscapeDataString(departmentId)}/status",
            new UpdateManagerDepartmentStatusApiRequest(status),
            cancellationToken);

    public Task<ManagerDepartmentAssignmentApiDto> AssignDepartmentStaffAsync(string departmentId, AssignDepartmentStaffApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<AssignDepartmentStaffApiRequest, ManagerDepartmentAssignmentApiDto>(
            $"/api/v1/manager/departments/{Uri.EscapeDataString(departmentId)}/assignments", request, cancellationToken);

    public Task<ManagerDepartmentAssignmentApiDto> EndDepartmentAssignmentAsync(string departmentId, string assignmentId, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<object, ManagerDepartmentAssignmentApiDto>(
            $"/api/v1/manager/departments/{Uri.EscapeDataString(departmentId)}/assignments/{Uri.EscapeDataString(assignmentId)}/end",
            body: null,
            cancellationToken);

    // ===== MGR-02 =====

    public Task<PagedManagerToursApiResponse> GetToursAsync(
        string? status = null,
        string? departmentId = null,
        string? tourTypeId = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("status", status),
            ("departmentId", departmentId),
            ("tourTypeId", tourTypeId),
            ("search", search),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedManagerToursApiResponse>($"/api/v1/manager/tours{query}", cancellationToken);
    }

    public Task<ManagerTourDetailApiResponse> GetTourDetailAsync(string tourId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<ManagerTourDetailApiResponse>($"/api/v1/manager/tours/{Uri.EscapeDataString(tourId)}", cancellationToken);

    public Task<ManagerTourDetailApiResponse> CreateTourAsync(CreateManagerTourApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<CreateManagerTourApiRequest, ManagerTourDetailApiResponse>("/api/v1/manager/tours", request, cancellationToken);

    public Task<ManagerTourDetailApiResponse> UpdateTourAsync(string tourId, UpdateManagerTourApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PutAsync<UpdateManagerTourApiRequest, ManagerTourDetailApiResponse>(
            $"/api/v1/manager/tours/{Uri.EscapeDataString(tourId)}", request, cancellationToken);

    public Task<ManagerTourActionApiResponse> TriggerTourActionAsync(string tourId, string action, CancellationToken cancellationToken = default)
    {
        var normalized = action.Trim().ToLowerInvariant() switch
        {
            "submit" => "submit",
            "publish" => "publish",
            "discontinue" => "discontinue",
            "return-to-draft" => "return-to-draft",
            _ => throw new ArgumentOutOfRangeException(nameof(action), $"Hành động chuyển trạng thái tour không hợp lệ: '{action}'.")
        };

        return _apiClient.PostAsync<object, ManagerTourActionApiResponse>(
            $"/api/v1/manager/tours/{Uri.EscapeDataString(tourId)}/{normalized}",
            body: null,
            cancellationToken);
    }

    public Task<UploadedTourMediaApiResponse> UploadTourImageAsync(string filePath, CancellationToken cancellationToken = default) =>
        _apiClient.PostMultipartFileAsync<UploadedTourMediaApiResponse>(
            "/api/v1/media/tours",
            formFieldName: "file",
            filePath: filePath,
            cancellationToken: cancellationToken);

    // ===== MGR-03 =====

    public Task<PagedManagerDeparturesApiResponse> GetDeparturesAsync(
        string? tourId = null,
        string? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = ApiQueryBuilder.Build(
            ("tourId", tourId),
            ("status", status),
            ("fromDate", fromDate?.ToUniversalTime().ToString("O")),
            ("toDate", toDate?.ToUniversalTime().ToString("O")),
            ("search", search),
            ("page", page.ToString()),
            ("pageSize", pageSize.ToString()));
        return _apiClient.GetAsync<PagedManagerDeparturesApiResponse>($"/api/v1/manager/departures{query}", cancellationToken);
    }

    public Task<ManagerDepartureDetailApiResponse> GetDepartureDetailAsync(string departureId, CancellationToken cancellationToken = default) =>
        _apiClient.GetAsync<ManagerDepartureDetailApiResponse>($"/api/v1/manager/departures/{Uri.EscapeDataString(departureId)}", cancellationToken);

    public Task<ManagerDepartureDetailApiResponse> CreateDepartureAsync(CreateManagerDepartureApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<CreateManagerDepartureApiRequest, ManagerDepartureDetailApiResponse>("/api/v1/manager/departures", request, cancellationToken);

    public Task<ManagerDepartureDetailApiResponse> UpdateDepartureAsync(string departureId, UpdateManagerDepartureApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PutAsync<UpdateManagerDepartureApiRequest, ManagerDepartureDetailApiResponse>(
            $"/api/v1/manager/departures/{Uri.EscapeDataString(departureId)}", request, cancellationToken);

    public Task<ManagerDepartureDetailApiResponse> UpdateDepartureStatusAsync(string departureId, string status, CancellationToken cancellationToken = default) =>
        _apiClient.PatchAsync<UpdateManagerDepartureStatusApiRequest, ManagerDepartureDetailApiResponse>(
            $"/api/v1/manager/departures/{Uri.EscapeDataString(departureId)}/status",
            new UpdateManagerDepartureStatusApiRequest(status),
            cancellationToken);

    public Task<ManagerDepartureDetailApiResponse> SaveDepartureItineraryAsync(string departureId, SaveDepartureItineraryApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PutAsync<SaveDepartureItineraryApiRequest, ManagerDepartureDetailApiResponse>(
            $"/api/v1/manager/departures/{Uri.EscapeDataString(departureId)}/itinerary", request, cancellationToken);

    public Task<ManagerDepartureGuideAssignmentApiDto> AssignDepartureGuideAsync(string departureId, AssignDepartureGuideApiRequest request, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<AssignDepartureGuideApiRequest, ManagerDepartureGuideAssignmentApiDto>(
            $"/api/v1/manager/departures/{Uri.EscapeDataString(departureId)}/guides", request, cancellationToken);

    public Task<ManagerDepartureGuideAssignmentApiDto> CancelDepartureGuideAsync(string departureId, string assignmentId, CancellationToken cancellationToken = default) =>
        _apiClient.PostAsync<object, ManagerDepartureGuideAssignmentApiDto>(
            $"/api/v1/manager/departures/{Uri.EscapeDataString(departureId)}/guides/{Uri.EscapeDataString(assignmentId)}/cancel",
            body: null,
            cancellationToken);
}
