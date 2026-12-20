using DPV.Application.Common.Exceptions;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Queries;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Tours.Validators;
using DPV_BACKEND.Common;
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
    private readonly GetDepartmentHeadAnalyticsQueryHandler _analyticsHandler;
    private readonly GetDepartmentDeparturePassengersQueryHandler _departurePassengersHandler;
    private readonly GetDepartmentTeamQueryHandler _teamHandler;
    private readonly GetDepartmentHeadLookupsQueryHandler _lookupsHandler;
    private readonly ProposeDepartmentTourOrDepartureCommandHandler _proposeHandler;

    public DepartmentHeadController(
        GetDepartmentHeadDashboardQueryHandler dashboardHandler,
        GetTourReviewQueueQueryHandler reviewQueueHandler,
        GetTourReviewDetailQueryHandler tourDetailHandler,
        GetDepartmentToursQueryHandler departmentToursHandler,
        ApproveTourCommandHandler approveTourHandler,
        RequestTourChangesCommandHandler requestChangesHandler,
        GetDepartmentDeparturesQueryHandler departuresHandler,
        GetDepartmentHeadAnalyticsQueryHandler analyticsHandler,
        GetDepartmentDeparturePassengersQueryHandler departurePassengersHandler,
        GetDepartmentTeamQueryHandler teamHandler,
        GetDepartmentHeadLookupsQueryHandler lookupsHandler,
        ProposeDepartmentTourOrDepartureCommandHandler proposeHandler)
    {
        _dashboardHandler = dashboardHandler;
        _reviewQueueHandler = reviewQueueHandler;
        _tourDetailHandler = tourDetailHandler;
        _departmentToursHandler = departmentToursHandler;
        _approveTourHandler = approveTourHandler;
        _requestChangesHandler = requestChangesHandler;
        _departuresHandler = departuresHandler;
        _analyticsHandler = analyticsHandler;
        _departurePassengersHandler = departurePassengersHandler;
        _teamHandler = teamHandler;
        _lookupsHandler = lookupsHandler;
        _proposeHandler = proposeHandler;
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
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public Task<ActionResult<TourReviewActionResponse>> ApproveTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        throw new ForbiddenAppException(
            "APPROVAL_ROLE_REQUIRED",
            "Chỉ ADMIN và QUAN_LY_TONG được phép duyệt hoặc từ chối tour. Trưởng ban chỉ được phép đề xuất mở tour hoặc đợt khởi hành mới.");
    }

    [HttpPost("tours/{tourId}/request-changes")]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public Task<ActionResult<TourReviewActionResponse>> RequestTourChanges(
        [FromRoute] string tourId,
        [FromBody] RequestTourChangesRequest request,
        CancellationToken cancellationToken = default)
    {
        throw new ForbiddenAppException(
            "APPROVAL_ROLE_REQUIRED",
            "Chỉ ADMIN và QUAN_LY_TONG được phép duyệt hoặc từ chối tour. Trưởng ban chỉ được phép đề xuất mở tour hoặc đợt khởi hành mới.");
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

    [HttpGet("analytics")]
    [ProducesResponseType(typeof(DepartmentHeadAnalyticsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DepartmentHeadAnalyticsResponse>> GetAnalytics(
        CancellationToken cancellationToken = default)
    {
        var result = await _analyticsHandler.HandleAsync(cancellationToken);
        return Ok(new DepartmentHeadAnalyticsResponse(
            TotalRevenue: result.TotalRevenue,
            TotalBookings: result.TotalBookings,
            TotalGuests: result.TotalGuests,
            MonthlyStats: result.MonthlyStats
                .Select(m => new DepartmentMonthlyStatResponse(m.Year, m.Month, m.Label, m.BookingCount, m.GuestCount, m.Revenue))
                .ToList(),
            TopTours: result.TopTours
                .Select(t => new DepartmentTopTourStatResponse(t.TourId, t.TourCode, t.TourName, t.BookingCount, t.GuestCount, t.Revenue))
                .ToList()));
    }

    [HttpGet("departures/{departureId}/passengers")]
    [ProducesResponseType(typeof(DepartmentDeparturePassengersDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DepartmentDeparturePassengersDetailResponse>> GetDeparturePassengers(
        [FromRoute] string departureId,
        CancellationToken cancellationToken = default)
    {
        var result = await _departurePassengersHandler.HandleAsync(departureId, cancellationToken);
        return Ok(new DepartmentDeparturePassengersDetailResponse(
            DepartureId: result.DepartureId,
            Code: result.Code,
            TourId: result.TourId,
            TourCode: result.TourCode,
            TourName: result.TourName,
            StartDateUtc: result.StartDateUtc,
            EndDateUtc: result.EndDateUtc,
            Capacity: result.Capacity,
            BookedSeats: result.BookedSeats,
            AvailableSeats: result.AvailableSeats,
            AdultPrice: result.AdultPrice,
            ChildPrice: result.ChildPrice,
            InfantPrice: result.InfantPrice,
            Status: result.Status,
            GuideNames: result.GuideNames,
            TotalAdults: result.TotalAdults,
            TotalChildren: result.TotalChildren,
            TotalInfants: result.TotalInfants,
            TotalGuests: result.TotalGuests,
            TotalBookings: result.TotalBookings,
            TotalRevenue: result.TotalRevenue,
            Bookings: result.Bookings.Select(b => new DepartmentDepartureBookingItemResponse(
                BookingId: b.BookingId,
                BookingCode: b.BookingCode,
                BookedAtUtc: b.BookedAtUtc,
                Status: b.Status,
                PaymentStatus: b.PaymentStatus,
                AdultCount: b.AdultCount,
                ChildCount: b.ChildCount,
                InfantCount: b.InfantCount,
                TotalGuests: b.TotalGuests,
                AdultPrice: b.AdultPrice,
                ChildPrice: b.ChildPrice,
                InfantPrice: b.InfantPrice,
                TotalAmount: b.TotalAmount,
                Note: b.Note,
                Passengers: b.Passengers.Select(p => new DepartmentDeparturePassengerItemResponse(
                    PassengerId: p.PassengerId,
                    FullName: p.FullName,
                    PassengerType: p.PassengerType,
                    Gender: p.Gender,
                    BirthDateUtc: p.BirthDateUtc,
                    DocumentNumber: p.DocumentNumber,
                    Phone: p.Phone,
                    Email: p.Email,
                    IsContact: p.IsContact,
                    Note: p.Note,
                    TicketPrice: p.TicketPrice)).ToList())).ToList()));
    }

    [HttpGet("team")]
    [ProducesResponseType(typeof(IReadOnlyList<DepartmentTeamMemberResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DepartmentTeamMemberResponse>>> GetTeam(
        CancellationToken cancellationToken = default)
    {
        var members = await _teamHandler.HandleAsync(cancellationToken);
        return Ok(members.Select(m => new DepartmentTeamMemberResponse(
            StaffProfileId: m.StaffProfileId,
            StaffCode: m.StaffCode,
            FullName: m.FullName,
            DepartmentId: m.DepartmentId,
            DepartmentName: m.DepartmentName,
            PositionInDepartment: m.PositionInDepartment,
            Phone: m.Phone,
            Email: m.Email,
            AvailabilityStatus: m.AvailabilityStatus,
            ScheduledDepartures: m.ScheduledDepartures.Select(d => new DepartmentTeamAssignmentItemResponse(
                DepartureId: d.DepartureId,
                DepartureCode: d.DepartureCode,
                TourId: d.TourId,
                TourCode: d.TourCode,
                TourName: d.TourName,
                StartDateUtc: d.StartDateUtc,
                EndDateUtc: d.EndDateUtc,
                DepartureStatus: d.DepartureStatus,
                GuideRole: d.GuideRole,
                AssignmentStatus: d.AssignmentStatus,
                BookedSeats: d.BookedSeats,
                Capacity: d.Capacity)).ToList())).ToList());
    }

    [HttpGet("lookups")]
    [ProducesResponseType(typeof(DepartmentHeadLookupsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DepartmentHeadLookupsResponse>> GetLookups(
        CancellationToken cancellationToken = default)
    {
        var result = await _lookupsHandler.HandleAsync(cancellationToken);
        return Ok(new DepartmentHeadLookupsResponse(
            Departments: result.Departments.Select(d => new AssignedDepartmentResponse(d.DepartmentId, d.Code, d.Name)).ToList(),
            TourTypes: result.TourTypes.Select(t => new DepartmentLookupOptionResponse(t.Id, t.Code, t.Name)).ToList(),
            Guides: result.Guides.Select(g => new DepartmentGuideCandidateResponse(g.StaffProfileId, g.StaffCode, g.FullName, g.DepartmentName)).ToList()));
    }

    [HttpPost("proposals")]
    [ProducesResponseType(typeof(DepartmentProposalResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DepartmentProposalResponse>> CreateProposal(
        [FromBody] ProposeDepartmentTourOrDepartureRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _proposeHandler.HandleAsync(
            new ProposeDepartmentTourOrDepartureCommand(
                ExistingTourId: request.ExistingTourId,
                DepartmentId: request.DepartmentId,
                TourCode: request.TourCode,
                TourName: request.TourName,
                ShortDescription: request.ShortDescription,
                Description: request.Description,
                Days: request.Days,
                Nights: request.Nights,
                TourTypeId: request.TourTypeId,
                DepartureCode: request.DepartureCode,
                StartDateUtc: request.StartDateUtc,
                EndDateUtc: request.EndDateUtc,
                MaxCapacity: request.MaxCapacity,
                AdultPrice: request.AdultPrice,
                ChildPrice: request.ChildPrice,
                InfantPrice: request.InfantPrice,
                ProposedGuideStaffId: request.ProposedGuideStaffId,
                Note: request.Note,
                IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, new DepartmentProposalResponse(
            ProposalType: result.ProposalType,
            TourId: result.TourId,
            TourCode: result.TourCode,
            TourName: result.TourName,
            TourStatus: result.TourStatus,
            DepartureId: result.DepartureId,
            DepartureCode: result.DepartureCode,
            DepartureStatus: result.DepartureStatus,
            ProposedGuideName: result.ProposedGuideName,
            AuditLogId: result.AuditLogId,
            Message: result.Message));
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
