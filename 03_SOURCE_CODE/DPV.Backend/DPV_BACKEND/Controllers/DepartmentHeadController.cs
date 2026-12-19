using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Tours.Validators;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Departures.Responses;
using DPV_BACKEND.Contracts.Departments.Responses;
using DPV_BACKEND.Contracts.Tours.Requests;
using DPV_BACKEND.Contracts.Tours.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// TRUONG_BAN (Department Head) endpoints (TB-01..TB-06) protected by JWT authentication
/// and live TRUONG_BAN role + server-derived PHAN_CONG_BAN department scope.
/// </summary>
[ApiController]
[Route("api/v1/department-head")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireTruongBanPolicy)]
public sealed class DepartmentHeadController : ControllerBase
{
    private readonly GetDepartmentHeadDashboardQueryHandler _dashboardHandler;
    private readonly GetTourReviewQueueQueryHandler _reviewQueueHandler;
    private readonly GetTourReviewDetailQueryHandler _tourDetailHandler;
    private readonly GetDepartmentToursQueryHandler _departmentToursHandler;
    private readonly ApproveTourCommandHandler _approveTourHandler;
    private readonly RequestTourChangesCommandHandler _requestChangesHandler;
    private readonly GetDepartmentDeparturesQueryHandler _departuresHandler;

    public DepartmentHeadController(
        GetDepartmentHeadDashboardQueryHandler dashboardHandler,
        GetTourReviewQueueQueryHandler reviewQueueHandler,
        GetTourReviewDetailQueryHandler tourDetailHandler,
        GetDepartmentToursQueryHandler departmentToursHandler,
        ApproveTourCommandHandler approveTourHandler,
        RequestTourChangesCommandHandler requestChangesHandler,
        GetDepartmentDeparturesQueryHandler departuresHandler)
    {
        _dashboardHandler = dashboardHandler;
        _reviewQueueHandler = reviewQueueHandler;
        _tourDetailHandler = tourDetailHandler;
        _departmentToursHandler = departmentToursHandler;
        _approveTourHandler = approveTourHandler;
        _requestChangesHandler = requestChangesHandler;
        _departuresHandler = departuresHandler;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(DepartmentHeadDashboardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<DepartmentHeadDashboardResponse>> GetDashboard(
        CancellationToken cancellationToken = default)
    {
        var result = await _dashboardHandler.HandleAsync(new GetDepartmentHeadDashboardQuery(), cancellationToken);

        return Ok(new DepartmentHeadDashboardResponse(
            Departments: result.Departments
                .Select(d => new AssignedDepartmentResponse(d.DepartmentId, d.Code, d.Name))
                .ToList(),
            TourCountsByStatus: result.TourCountsByStatus,
            PendingReviewCount: result.PendingReviewCount,
            PendingReviews: result.PendingReviews.Select(MapTourSummary).ToList(),
            UpcomingDepartures: result.UpcomingDepartures.Select(MapDepartureSummary).ToList(),
            SeatsBooked: result.SeatsBooked,
            SeatsCapacity: result.SeatsCapacity));
    }

    [HttpGet("tours/review-queue")]
    [ProducesResponseType(typeof(PagedDepartmentToursResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedDepartmentToursResponse>> GetReviewQueue(
        [FromQuery] string? search,
        [FromQuery] string? departmentId,
        [FromQuery] int page = TourReviewValidators.DefaultPage,
        [FromQuery] int pageSize = TourReviewValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _reviewQueueHandler.HandleAsync(
            new GetTourReviewQueueQuery(search, departmentId, page, pageSize),
            cancellationToken);

        return Ok(new PagedDepartmentToursResponse(
            Items: result.Items.Select(MapTourSummary).ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    [HttpGet("tours")]
    [ProducesResponseType(typeof(PagedDepartmentToursResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedDepartmentToursResponse>> GetDepartmentTours(
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] string? departmentId,
        [FromQuery] int page = TourReviewValidators.DefaultPage,
        [FromQuery] int pageSize = TourReviewValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _departmentToursHandler.HandleAsync(
            new GetDepartmentToursQuery(status, search, departmentId, page, pageSize),
            cancellationToken);

        return Ok(new PagedDepartmentToursResponse(
            Items: result.Items.Select(MapTourSummary).ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    [HttpGet("tours/{tourId}")]
    [ProducesResponseType(typeof(TourReviewDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TourReviewDetailResponse>> GetTourDetail(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _tourDetailHandler.HandleAsync(new GetTourReviewDetailQuery(tourId), cancellationToken);

        return Ok(new TourReviewDetailResponse(
            TourId: detail.TourId,
            Code: detail.Code,
            Name: detail.Name,
            ShortDescription: detail.ShortDescription,
            Description: detail.Description,
            Days: detail.Days,
            Nights: detail.Nights,
            AdultPrice: detail.AdultPrice,
            ChildPrice: detail.ChildPrice,
            InfantPrice: detail.InfantPrice,
            MinGuests: detail.MinGuests,
            MaxGuests: detail.MaxGuests,
            DepartmentId: detail.DepartmentId,
            DepartmentName: detail.DepartmentName,
            TourTypeId: detail.TourTypeId,
            TourTypeName: detail.TourTypeName,
            Status: detail.Status,
            CreatedByStaffId: detail.CreatedByStaffId,
            CreatedByName: detail.CreatedByName,
            CreatedAtUtc: detail.CreatedAtUtc,
            LastReview: new TourLastReviewResponse(
                detail.LastReview.ReviewerName,
                detail.LastReview.ReviewedAtUtc,
                detail.LastReview.RejectionReason),
            Places: detail.Places
                .Select(p => new TourPlaceDetailResponse(p.PlaceId, p.PlaceName, p.ProvinceName, p.Order, p.Note))
                .ToList(),
            DeparturesSummary: detail.DeparturesSummary
                .Select(d => new TourDepartureBriefResponse(
                    d.DepartureId, d.Code, d.StartDateUtc, d.EndDateUtc, d.MaxCapacity, d.BookedSeats, d.AdultPrice, d.Status, d.GuideNames,
                    d.Itinerary?.Select(item => new TourItineraryItemResponse(item.Day, item.Title, item.Content, item.PlaceName, item.StartTime, item.EndTime)).ToArray()))
                .ToList(),
            ReviewHistory: detail.ReviewHistory
                .Select(h => new TourReviewHistoryItemResponse(
                    h.AuditLogId, h.Action, h.ActorName, h.PreviousStatus, h.NewStatus, h.Reason, h.OccurredAtUtc))
                .ToList(),
            AllowedActions: detail.AllowedActions,
            CoverImageUrl: detail.CoverImageUrl,
            Images: (detail.Images ?? [])
                .Select(i => new TourImageResponse(i.Url, i.Title, i.Caption, i.Placement, i.Order))
                .ToList(),
            DepartmentHeadName: detail.DepartmentHeadName));
    }

    [HttpPost("tours/{tourId}/approve")]
    [ProducesResponseType(typeof(TourReviewActionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TourReviewActionResponse>> ApproveTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var result = await _approveTourHandler.HandleAsync(
            new ApproveTourCommand(
                TourId: tourId,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapActionResult(result));
    }

    [HttpPost("tours/{tourId}/request-changes")]
    [ProducesResponseType(typeof(TourReviewActionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TourReviewActionResponse>> RequestTourChanges(
        [FromRoute] string tourId,
        [FromBody] RequestTourChangesRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _requestChangesHandler.HandleAsync(
            new RequestTourChangesCommand(
                TourId: tourId,
                Reason: request.Reason,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return Ok(MapActionResult(result));
    }

    [HttpGet("departures")]
    [ProducesResponseType(typeof(PagedDepartmentDeparturesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedDepartmentDeparturesResponse>> GetDepartures(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? status,
        [FromQuery] string? tourId,
        [FromQuery] int page = TourReviewValidators.DefaultPage,
        [FromQuery] int pageSize = TourReviewValidators.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await _departuresHandler.HandleAsync(
            new GetDepartmentDeparturesQuery(fromDate, toDate, status, tourId, page, pageSize),
            cancellationToken);

        return Ok(new PagedDepartmentDeparturesResponse(
            Items: result.Items.Select(MapDepartureSummary).ToList(),
            TotalCount: result.TotalCount,
            Page: result.Page,
            PageSize: result.PageSize,
            TotalPages: result.TotalPages));
    }

    private static TourReviewSummaryResponse MapTourSummary(TourReviewSummaryDto dto) =>
        new(
            TourId: dto.TourId,
            Code: dto.Code,
            Name: dto.Name,
            DepartmentId: dto.DepartmentId,
            DepartmentName: dto.DepartmentName,
            TourTypeName: dto.TourTypeName,
            Days: dto.Days,
            Nights: dto.Nights,
            AdultPrice: dto.AdultPrice,
            CreatedByName: dto.CreatedByName,
            CreatedAtUtc: dto.CreatedAtUtc,
            Status: dto.Status,
            ActiveDepartureCount: dto.ActiveDepartureCount);

    private static DepartmentDepartureSummaryResponse MapDepartureSummary(DepartmentDepartureSummaryDto dto) =>
        new(
            DepartureId: dto.DepartureId,
            Code: dto.Code,
            TourId: dto.TourId,
            TourCode: dto.TourCode,
            TourName: dto.TourName,
            StartDateUtc: dto.StartDateUtc,
            EndDateUtc: dto.EndDateUtc,
            Capacity: dto.Capacity,
            BookedSeats: dto.BookedSeats,
            AvailableSeats: dto.AvailableSeats,
            Status: dto.Status,
            BookingCount: dto.BookingCount,
            GuestCount: dto.GuestCount);

    private static TourReviewActionResponse MapActionResult(TourReviewActionResultDto dto) =>
        new(
            TourId: dto.TourId,
            Code: dto.Code,
            PreviousStatus: dto.PreviousStatus,
            Status: dto.Status,
            ReviewerName: dto.ReviewerName,
            ReviewedAtUtc: dto.ReviewedAtUtc,
            Reason: dto.Reason,
            AuditLogId: dto.AuditLogId,
            Message: dto.Message);
}
