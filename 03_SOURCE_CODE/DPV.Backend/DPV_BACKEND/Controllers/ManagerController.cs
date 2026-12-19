using DPV.Application.Features.Departures.Commands;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Departures.Validators;
using DPV.Application.Features.Departments.Commands;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Departments.Validators;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Departures.Requests;
using DPV_BACKEND.Contracts.Departures.Responses;
using DPV_BACKEND.Contracts.Departments.Requests;
using DPV_BACKEND.Contracts.Departments.Responses;
using DPV_BACKEND.Contracts.Tours.Requests;
using DPV_BACKEND.Contracts.Tours.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// QUAN_LY_TONG (Manager) endpoints (MGR-01..MGR-03) strictly protected by JWT authentication
/// and live QUAN_LY_TONG active role verification. Zero overlap with ADMIN, TRUONG_BAN, HDV, or KHACH_HANG routes.
/// </summary>
[ApiController]
[Route("api/v1/manager")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireQuanLyTongPolicy)]
public sealed class ManagerController : ControllerBase
{
    private readonly GetManagerDashboardQueryHandler _dashboardHandler;
    private readonly GetManagerLookupsQueryHandler _lookupsHandler;
    private readonly GetManagerDepartmentsQueryHandler _departmentsHandler;
    private readonly GetManagerDepartmentDetailQueryHandler _departmentDetailHandler;
    private readonly CreateManagerDepartmentCommandHandler _createDepartmentHandler;
    private readonly UpdateManagerDepartmentCommandHandler _updateDepartmentHandler;
    private readonly UpdateManagerDepartmentStatusCommandHandler _updateDepartmentStatusHandler;
    private readonly AssignDepartmentStaffCommandHandler _assignDepartmentStaffHandler;
    private readonly EndDepartmentAssignmentCommandHandler _endDepartmentAssignmentHandler;
    private readonly GetManagerToursQueryHandler _toursHandler;
    private readonly GetManagerTourDetailQueryHandler _tourDetailHandler;
    private readonly CreateManagerTourCommandHandler _createTourHandler;
    private readonly UpdateManagerTourCommandHandler _updateTourHandler;
    private readonly TransitionManagerTourStatusCommandHandler _transitionTourHandler;
    private readonly GetManagerDeparturesQueryHandler _departuresHandler;
    private readonly GetManagerDepartureDetailQueryHandler _departureDetailHandler;
    private readonly CreateManagerDepartureCommandHandler _createDepartureHandler;
    private readonly UpdateManagerDepartureCommandHandler _updateDepartureHandler;
    private readonly UpdateManagerDepartureStatusCommandHandler _updateDepartureStatusHandler;
    private readonly SaveDepartureItineraryCommandHandler _saveItineraryHandler;
    private readonly AssignDepartureGuideCommandHandler _assignGuideHandler;
    private readonly CancelDepartureGuideCommandHandler _cancelGuideHandler;

    public ManagerController(
        GetManagerDashboardQueryHandler dashboardHandler,
        GetManagerLookupsQueryHandler lookupsHandler,
        GetManagerDepartmentsQueryHandler departmentsHandler,
        GetManagerDepartmentDetailQueryHandler departmentDetailHandler,
        CreateManagerDepartmentCommandHandler createDepartmentHandler,
        UpdateManagerDepartmentCommandHandler updateDepartmentHandler,
        UpdateManagerDepartmentStatusCommandHandler updateDepartmentStatusHandler,
        AssignDepartmentStaffCommandHandler assignDepartmentStaffHandler,
        EndDepartmentAssignmentCommandHandler endDepartmentAssignmentHandler,
        GetManagerToursQueryHandler toursHandler,
        GetManagerTourDetailQueryHandler tourDetailHandler,
        CreateManagerTourCommandHandler createTourHandler,
        UpdateManagerTourCommandHandler updateTourHandler,
        TransitionManagerTourStatusCommandHandler transitionTourHandler,
        GetManagerDeparturesQueryHandler departuresHandler,
        GetManagerDepartureDetailQueryHandler departureDetailHandler,
        CreateManagerDepartureCommandHandler createDepartureHandler,
        UpdateManagerDepartureCommandHandler updateDepartureHandler,
        UpdateManagerDepartureStatusCommandHandler updateDepartureStatusHandler,
        SaveDepartureItineraryCommandHandler saveItineraryHandler,
        AssignDepartureGuideCommandHandler assignGuideHandler,
        CancelDepartureGuideCommandHandler cancelGuideHandler)
    {
        _dashboardHandler = dashboardHandler;
        _lookupsHandler = lookupsHandler;
        _departmentsHandler = departmentsHandler;
        _departmentDetailHandler = departmentDetailHandler;
        _createDepartmentHandler = createDepartmentHandler;
        _updateDepartmentHandler = updateDepartmentHandler;
        _updateDepartmentStatusHandler = updateDepartmentStatusHandler;
        _assignDepartmentStaffHandler = assignDepartmentStaffHandler;
        _endDepartmentAssignmentHandler = endDepartmentAssignmentHandler;
        _toursHandler = toursHandler;
        _tourDetailHandler = tourDetailHandler;
        _createTourHandler = createTourHandler;
        _updateTourHandler = updateTourHandler;
        _transitionTourHandler = transitionTourHandler;
        _departuresHandler = departuresHandler;
        _departureDetailHandler = departureDetailHandler;
        _createDepartureHandler = createDepartureHandler;
        _updateDepartureHandler = updateDepartureHandler;
        _updateDepartureStatusHandler = updateDepartureStatusHandler;
        _saveItineraryHandler = saveItineraryHandler;
        _assignGuideHandler = assignGuideHandler;
        _cancelGuideHandler = cancelGuideHandler;
    }

    // ===== Dashboard & Lookups =====

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(ManagerDashboardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ManagerDashboardResponse>> GetDashboard(
        CancellationToken cancellationToken = default)
    {
        var result = await _dashboardHandler.HandleAsync(cancellationToken);
        return Ok(new ManagerDashboardResponse(
            TotalDepartments: result.TotalDepartments,
            ActiveDepartments: result.ActiveDepartments,
            TourCountsByStatus: result.TourCountsByStatus,
            TotalTours: result.TotalTours,
            UpcomingDepartureCount: result.UpcomingDepartureCount,
            SeatsBooked: result.SeatsBooked,
            SeatsCapacity: result.SeatsCapacity,
            RecentTours: result.RecentTours.Select(MapTourSummary).ToList(),
            UpcomingDepartures: result.UpcomingDepartures.Select(MapDepartureSummary).ToList(),
            StaffFullName: result.StaffFullName,
            HasStaffProfile: result.HasStaffProfile));
    }

    [HttpGet("lookups")]
    [ProducesResponseType(typeof(ManagerLookupsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ManagerLookupsResponse>> GetLookups(
        CancellationToken cancellationToken = default)
    {
        var result = await _lookupsHandler.HandleAsync(cancellationToken);
        return Ok(new ManagerLookupsResponse(
            Departments: result.Departments.Select(o => new ManagerLookupOptionResponse(o.Id, o.Code, o.Name, o.Extra)).ToList(),
            TourTypes: result.TourTypes.Select(o => new ManagerLookupOptionResponse(o.Id, o.Code, o.Name, o.Extra)).ToList(),
            Places: result.Places.Select(p => new ManagerPlaceLookupResponse(p.PlaceId, p.PlaceName, p.ProvinceName)).ToList(),
            DepartmentHeadCandidates: result.DepartmentHeadCandidates
                .Select(s => new ManagerStaffLookupResponse(s.StaffProfileId, s.StaffCode, s.FullName, s.Roles))
                .ToList(),
            GuideCandidates: result.GuideCandidates
                .Select(s => new ManagerStaffLookupResponse(s.StaffProfileId, s.StaffCode, s.FullName, s.Roles))
                .ToList()));
    }

    // ===== MGR-01: Departments & Assignments =====

    [HttpGet("departments")]
    [ProducesResponseType(typeof(PagedManagerDepartmentsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedManagerDepartmentsResponse>> GetDepartments(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int page = ManagerDepartmentValidators.DefaultPage,
        [FromQuery] int pageSize = ManagerDepartmentValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _departmentsHandler.HandleAsync(
            new GetManagerDepartmentsQuery(search, status, page, pageSize), cancellationToken);

        return Ok(new PagedManagerDepartmentsResponse(
            Items: result.Items.Select(MapDepartmentSummary).ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    [HttpGet("departments/{departmentId}")]
    [ProducesResponseType(typeof(ManagerDepartmentDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManagerDepartmentDetailResponse>> GetDepartmentDetail(
        [FromRoute] string departmentId,
        CancellationToken cancellationToken = default)
    {
        var d = await _departmentDetailHandler.HandleAsync(
            new GetManagerDepartmentDetailQuery(departmentId), cancellationToken);

        return Ok(new ManagerDepartmentDetailResponse(
            DepartmentId: d.DepartmentId,
            Code: d.Code,
            Name: d.Name,
            Description: d.Description,
            DomainArea: d.DomainArea,
            Status: d.Status,
            CreatedAtUtc: d.CreatedAtUtc,
            TourCount: d.TourCount,
            Assignments: d.Assignments.Select(MapDepartmentAssignment).ToList()));
    }

    [HttpPost("departments")]
    [ProducesResponseType(typeof(ManagerDepartmentSummaryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerDepartmentSummaryResponse>> CreateDepartment(
        [FromBody] CreateManagerDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var created = await _createDepartmentHandler.HandleAsync(
            new CreateManagerDepartmentCommand(
                request.Code,
                request.Name,
                request.Description,
                request.DomainArea,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, MapDepartmentSummary(created));
    }

    [HttpPut("departments/{departmentId}")]
    [ProducesResponseType(typeof(ManagerDepartmentSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManagerDepartmentSummaryResponse>> UpdateDepartment(
        [FromRoute] string departmentId,
        [FromBody] UpdateManagerDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _updateDepartmentHandler.HandleAsync(
            new UpdateManagerDepartmentCommand(
                departmentId,
                request.Name,
                request.Description,
                request.DomainArea,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapDepartmentSummary(updated));
    }

    [HttpPatch("departments/{departmentId}/status")]
    [ProducesResponseType(typeof(ManagerDepartmentSummaryResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ManagerDepartmentSummaryResponse>> UpdateDepartmentStatus(
        [FromRoute] string departmentId,
        [FromBody] UpdateManagerDepartmentStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _updateDepartmentStatusHandler.HandleAsync(
            new UpdateManagerDepartmentStatusCommand(
                departmentId,
                request.Status,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapDepartmentSummary(updated));
    }

    [HttpPost("departments/{departmentId}/assignments")]
    [ProducesResponseType(typeof(ManagerDepartmentAssignmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerDepartmentAssignmentResponse>> AssignDepartmentStaff(
        [FromRoute] string departmentId,
        [FromBody] AssignDepartmentStaffRequest request,
        CancellationToken cancellationToken = default)
    {
        var created = await _assignDepartmentStaffHandler.HandleAsync(
            new AssignDepartmentStaffCommand(
                departmentId,
                request.StaffProfileId,
                request.Position,
                request.Note,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, MapDepartmentAssignment(created));
    }

    [HttpPost("departments/{departmentId}/assignments/{assignmentId}/end")]
    [ProducesResponseType(typeof(ManagerDepartmentAssignmentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ManagerDepartmentAssignmentResponse>> EndDepartmentAssignment(
        [FromRoute] string departmentId,
        [FromRoute] string assignmentId,
        CancellationToken cancellationToken = default)
    {
        var ended = await _endDepartmentAssignmentHandler.HandleAsync(
            new EndDepartmentAssignmentCommand(
                departmentId,
                assignmentId,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapDepartmentAssignment(ended));
    }

    // ===== MGR-02: Tours =====

    [HttpGet("tours")]
    [ProducesResponseType(typeof(PagedManagerToursResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedManagerToursResponse>> GetTours(
        [FromQuery] string? status,
        [FromQuery] string? departmentId,
        [FromQuery] string? tourTypeId,
        [FromQuery] string? search,
        [FromQuery] int page = ManagerTourValidators.DefaultPage,
        [FromQuery] int pageSize = ManagerTourValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _toursHandler.HandleAsync(
            new GetManagerToursQuery(status, departmentId, tourTypeId, search, page, pageSize),
            cancellationToken);

        return Ok(new PagedManagerToursResponse(
            Items: result.Items.Select(MapTourSummary).ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    [HttpGet("tours/{tourId}")]
    [ProducesResponseType(typeof(ManagerTourDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManagerTourDetailResponse>> GetTourDetail(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _tourDetailHandler.HandleAsync(new GetManagerTourDetailQuery(tourId), cancellationToken);
        return Ok(MapTourDetail(detail));
    }

    [HttpPost("tours")]
    [ProducesResponseType(typeof(ManagerTourDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerTourDetailResponse>> CreateTour(
        [FromBody] CreateManagerTourRequest request,
        CancellationToken cancellationToken = default)
    {
        var created = await _createTourHandler.HandleAsync(
            new CreateManagerTourCommand(
                Code: request.Code,
                Name: request.Name,
                ShortDescription: request.ShortDescription,
                Description: request.Description,
                Days: request.Days,
                Nights: request.Nights,
                AdultPrice: request.AdultPrice,
                ChildPrice: request.ChildPrice,
                InfantPrice: request.InfantPrice,
                MinGuests: request.MinGuests,
                MaxGuests: request.MaxGuests,
                TourTypeId: request.TourTypeId,
                DepartmentId: request.DepartmentId,
                CoverImageUrl: request.CoverImageUrl,
                Images: (request.Images ?? [])
                    .Select(i => new ManagerTourImageInput(i.Url, i.Title, i.Caption, i.Placement, i.Order))
                    .ToList(),
                Places: (request.Places ?? [])
                    .Select(p => new ManagerTourPlaceInput(p.PlaceId, p.Order, p.Note))
                    .ToList(),
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, MapTourDetail(created));
    }

    [HttpPut("tours/{tourId}")]
    [ProducesResponseType(typeof(ManagerTourDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerTourDetailResponse>> UpdateTour(
        [FromRoute] string tourId,
        [FromBody] UpdateManagerTourRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _updateTourHandler.HandleAsync(
            new UpdateManagerTourCommand(
                TourId: tourId,
                Name: request.Name,
                ShortDescription: request.ShortDescription,
                Description: request.Description,
                Days: request.Days,
                Nights: request.Nights,
                AdultPrice: request.AdultPrice,
                ChildPrice: request.ChildPrice,
                InfantPrice: request.InfantPrice,
                MinGuests: request.MinGuests,
                MaxGuests: request.MaxGuests,
                TourTypeId: request.TourTypeId,
                DepartmentId: request.DepartmentId,
                CoverImageUrl: request.CoverImageUrl,
                Images: (request.Images ?? [])
                    .Select(i => new ManagerTourImageInput(i.Url, i.Title, i.Caption, i.Placement, i.Order))
                    .ToList(),
                Places: (request.Places ?? [])
                    .Select(p => new ManagerTourPlaceInput(p.PlaceId, p.Order, p.Note))
                    .ToList(),
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapTourDetail(updated));
    }

    [HttpPost("tours/{tourId}/submit")]
    [ProducesResponseType(typeof(ManagerTourActionResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<ManagerTourActionResponse>> SubmitTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default) =>
        RunTourTransitionAsync(tourId, ManagerRules.ActionSubmitTourForReview, null, cancellationToken);

    [HttpPost("tours/{tourId}/approve")]
    [ProducesResponseType(typeof(ManagerTourActionResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<ManagerTourActionResponse>> ApproveTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default) =>
        RunTourTransitionAsync(tourId, ManagerRules.ActionApproveTour, null, cancellationToken);

    [HttpPost("tours/{tourId}/reject")]
    [ProducesResponseType(typeof(ManagerTourActionResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<ManagerTourActionResponse>> RejectTour(
        [FromRoute] string tourId,
        [FromBody] RequestTourChangesRequest request,
        CancellationToken cancellationToken = default) =>
        RunTourTransitionAsync(tourId, ManagerRules.ActionRejectTour, request?.Reason, cancellationToken);

    [HttpPost("tours/{tourId}/publish")]
    [ProducesResponseType(typeof(ManagerTourActionResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<ManagerTourActionResponse>> PublishTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default) =>
        RunTourTransitionAsync(tourId, ManagerRules.ActionPublishTour, null, cancellationToken);

    [HttpPost("tours/{tourId}/discontinue")]
    [ProducesResponseType(typeof(ManagerTourActionResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<ManagerTourActionResponse>> DiscontinueTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default) =>
        RunTourTransitionAsync(tourId, ManagerRules.ActionDiscontinueTour, null, cancellationToken);

    [HttpPost("tours/{tourId}/return-to-draft")]
    [ProducesResponseType(typeof(ManagerTourActionResponse), StatusCodes.Status200OK)]
    public Task<ActionResult<ManagerTourActionResponse>> ReturnTourToDraft(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default) =>
        RunTourTransitionAsync(tourId, ManagerRules.ActionReturnTourToDraft, null, cancellationToken);

    // ===== MGR-03: Departures, Itineraries & Guide Assignments =====

    [HttpGet("departures")]
    [ProducesResponseType(typeof(PagedManagerDeparturesResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedManagerDeparturesResponse>> GetDepartures(
        [FromQuery] string? tourId,
        [FromQuery] string? status,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? search,
        [FromQuery] int page = ManagerDepartureValidators.DefaultPage,
        [FromQuery] int pageSize = ManagerDepartureValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _departuresHandler.HandleAsync(
            new GetManagerDeparturesQuery(tourId, status, fromDate, toDate, search, page, pageSize),
            cancellationToken);

        return Ok(new PagedManagerDeparturesResponse(
            Items: result.Items.Select(MapDepartureSummary).ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    [HttpGet("departures/{departureId}")]
    [ProducesResponseType(typeof(ManagerDepartureDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManagerDepartureDetailResponse>> GetDepartureDetail(
        [FromRoute] string departureId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _departureDetailHandler.HandleAsync(
            new GetManagerDepartureDetailQuery(departureId), cancellationToken);
        return Ok(MapDepartureDetail(detail));
    }

    [HttpPost("departures")]
    [ProducesResponseType(typeof(ManagerDepartureDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerDepartureDetailResponse>> CreateDeparture(
        [FromBody] CreateManagerDepartureRequest request,
        CancellationToken cancellationToken = default)
    {
        var created = await _createDepartureHandler.HandleAsync(
            new CreateManagerDepartureCommand(
                request.TourId,
                request.Code,
                request.StartDateUtc,
                request.EndDateUtc,
                request.MaxCapacity,
                request.AdultPrice,
                request.ChildPrice,
                request.InfantPrice,
                request.Status,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, MapDepartureDetail(created));
    }

    [HttpPut("departures/{departureId}")]
    [ProducesResponseType(typeof(ManagerDepartureDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerDepartureDetailResponse>> UpdateDeparture(
        [FromRoute] string departureId,
        [FromBody] UpdateManagerDepartureRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _updateDepartureHandler.HandleAsync(
            new UpdateManagerDepartureCommand(
                departureId,
                request.StartDateUtc,
                request.EndDateUtc,
                request.MaxCapacity,
                request.AdultPrice,
                request.ChildPrice,
                request.InfantPrice,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapDepartureDetail(updated));
    }

    [HttpPatch("departures/{departureId}/status")]
    [ProducesResponseType(typeof(ManagerDepartureDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ManagerDepartureDetailResponse>> UpdateDepartureStatus(
        [FromRoute] string departureId,
        [FromBody] UpdateManagerDepartureStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _updateDepartureStatusHandler.HandleAsync(
            new UpdateManagerDepartureStatusCommand(
                departureId,
                request.Status,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapDepartureDetail(updated));
    }

    [HttpPut("departures/{departureId}/itinerary")]
    [ProducesResponseType(typeof(ManagerDepartureDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ManagerDepartureDetailResponse>> SaveItinerary(
        [FromRoute] string departureId,
        [FromBody] SaveDepartureItineraryRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _saveItineraryHandler.HandleAsync(
            new SaveDepartureItineraryCommand(
                departureId,
                (request.Items ?? [])
                    .Select(i => new ManagerItineraryItemInput(
                        i.DayNumber, i.Title, i.Content, i.PlaceId, i.StartTime, i.EndTime, i.Order))
                    .ToList(),
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapDepartureDetail(updated));
    }

    [HttpPost("departures/{departureId}/guides")]
    [ProducesResponseType(typeof(ManagerDepartureGuideAssignmentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManagerDepartureGuideAssignmentResponse>> AssignGuide(
        [FromRoute] string departureId,
        [FromBody] AssignDepartureGuideRequest request,
        CancellationToken cancellationToken = default)
    {
        var assigned = await _assignGuideHandler.HandleAsync(
            new AssignDepartureGuideCommand(
                departureId,
                request.StaffProfileId,
                request.Role,
                request.Note,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, MapGuideAssignment(assigned));
    }

    [HttpPost("departures/{departureId}/guides/{assignmentId}/cancel")]
    [ProducesResponseType(typeof(ManagerDepartureGuideAssignmentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ManagerDepartureGuideAssignmentResponse>> CancelGuide(
        [FromRoute] string departureId,
        [FromRoute] string assignmentId,
        CancellationToken cancellationToken = default)
    {
        var cancelled = await _cancelGuideHandler.HandleAsync(
            new CancelDepartureGuideCommand(
                departureId,
                assignmentId,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapGuideAssignment(cancelled));
    }

    private async Task<ActionResult<ManagerTourActionResponse>> RunTourTransitionAsync(
        string tourId,
        string action,
        string? reason,
        CancellationToken cancellationToken)
    {
        var result = await _transitionTourHandler.HandleAsync(
            new TransitionManagerTourStatusCommand(
                tourId,
                action,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                HttpContext.TraceIdentifier,
                reason),
            cancellationToken);

        return Ok(new ManagerTourActionResponse(
            result.TourId,
            result.Code,
            result.PreviousStatus,
            result.Status,
            result.OccurredAtUtc,
            result.Message));
    }

    private static ManagerDepartmentSummaryResponse MapDepartmentSummary(ManagerDepartmentSummaryDto dto) =>
        new(
            dto.DepartmentId, dto.Code, dto.Name, dto.Description, dto.DomainArea,
            dto.Status, dto.CreatedAtUtc, dto.TourCount, dto.ActiveStaffCount, dto.LeaderName);

    private static ManagerDepartmentAssignmentResponse MapDepartmentAssignment(ManagerDepartmentAssignmentDto dto) =>
        new(
            dto.AssignmentId, dto.StaffProfileId, dto.StaffCode, dto.StaffName,
            dto.Position, dto.StartDateUtc, dto.EndDateUtc, dto.Status, dto.Note);

    private static ManagerTourSummaryResponse MapTourSummary(ManagerTourSummaryDto dto) =>
        new(
            dto.TourId, dto.Code, dto.Name, dto.DepartmentId, dto.DepartmentName,
            dto.TourTypeId, dto.TourTypeName, dto.Days, dto.Nights, dto.AdultPrice,
            dto.Status, dto.CreatedByName, dto.CreatedAtUtc, dto.DepartureCount, dto.CoverImageUrl);

    private static ManagerTourDetailResponse MapTourDetail(ManagerTourDetailDto dto) =>
        new(
            dto.TourId, dto.Code, dto.Name, dto.ShortDescription, dto.Description,
            dto.Days, dto.Nights, dto.AdultPrice, dto.ChildPrice, dto.InfantPrice,
            dto.MinGuests, dto.MaxGuests, dto.DepartmentId, dto.DepartmentName,
            dto.TourTypeId, dto.TourTypeName, dto.Status, dto.CreatedByStaffId,
            dto.CreatedByName, dto.CreatedAtUtc, dto.ReviewerName, dto.ReviewedAtUtc,
            dto.RejectionReason,
            dto.Places.Select(p => new ManagerTourPlaceResponse(p.PlaceId, p.PlaceName, p.ProvinceName, p.Order, p.Note)).ToList(),
            dto.Departures.Select(d => new ManagerTourDepartureBriefResponse(
                d.DepartureId, d.Code, d.StartDateUtc, d.EndDateUtc, d.MaxCapacity, d.BookedSeats, d.AdultPrice, d.Status)).ToList(),
            dto.History.Select(h => new ManagerTourHistoryItemResponse(
                h.AuditLogId, h.Action, h.ActorName, h.PreviousStatus, h.NewStatus, h.Reason, h.OccurredAtUtc)).ToList(),
            dto.AllowedActions,
            dto.CoverImageUrl,
            dto.Images.Select(i => new ManagerTourImageResponse(i.Url, i.Title, i.Caption, i.Placement, i.Order)).ToList());

    private static ManagerDepartureSummaryResponse MapDepartureSummary(ManagerDepartureSummaryDto dto) =>
        new(
            dto.DepartureId, dto.Code, dto.TourId, dto.TourCode, dto.TourName,
            dto.DepartmentId, dto.DepartmentName, dto.StartDateUtc, dto.EndDateUtc,
            dto.MaxCapacity, dto.BookedSeats, dto.AvailableSeats, dto.AdultPrice,
            dto.ChildPrice, dto.InfantPrice, dto.Status, dto.CreatedAtUtc, dto.ActiveGuideCount);

    private static ManagerDepartureGuideAssignmentResponse MapGuideAssignment(ManagerDepartureGuideAssignmentDto dto) =>
        new(
            dto.AssignmentId, dto.StaffProfileId, dto.StaffCode, dto.StaffName,
            dto.Role, dto.AssignedAtUtc, dto.Status, dto.Note);

    private static ManagerDepartureDetailResponse MapDepartureDetail(ManagerDepartureDetailDto dto) =>
        new(
            dto.DepartureId, dto.Code, dto.TourId, dto.TourCode, dto.TourName,
            dto.DepartmentId, dto.DepartmentName, dto.StartDateUtc, dto.EndDateUtc,
            dto.MaxCapacity, dto.BookedSeats, dto.AvailableSeats, dto.AdultPrice,
            dto.ChildPrice, dto.InfantPrice, dto.Status, dto.CreatedAtUtc,
            dto.Itinerary.Select(i => new ManagerDepartureItineraryItemResponse(
                i.ItineraryId, i.DayNumber, i.Title, i.Content, i.PlaceId, i.PlaceName, i.StartTime, i.EndTime, i.Order)).ToList(),
            dto.GuideAssignments.Select(MapGuideAssignment).ToList(),
            dto.AllowedTransitions,
            dto.CanEdit);
}
