using DPV.Application.Common.Models;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Queries;
using DPV.Application.Features.Tours.Commands;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Tours.Requests;
using DPV_BACKEND.Contracts.Tours.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/admin/tours")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireAdminPolicy)]
public sealed class AdminToursController(
    GetAdminToursQueryHandler handler,
    GetAdminTourDetailQueryHandler detailHandler,
    AdminTourDecisionCommandHandler decisionHandler,
    AdminTourManagementCommandHandler managementHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PublicTourDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PublicTourDto>>> GetTours(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await handler.HandleAsync(
            new GetAdminToursQuery(search, status, page, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{tourId}")]
    [ProducesResponseType(typeof(TourReviewDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TourReviewDetailResponse>> GetTourDetail(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var detail = await detailHandler.HandleAsync(new GetAdminTourDetailQuery(tourId), cancellationToken);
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
            Places: detail.Places.Select(place => new TourPlaceDetailResponse(
                place.PlaceId, place.PlaceName, place.ProvinceName, place.Order, place.Note)).ToArray(),
            DeparturesSummary: detail.DeparturesSummary.Select(departure => new TourDepartureBriefResponse(
                departure.DepartureId,
                departure.Code,
                departure.StartDateUtc,
                departure.EndDateUtc,
                departure.MaxCapacity,
                departure.BookedSeats,
                departure.AdultPrice,
                departure.Status,
                departure.GuideNames,
                departure.Itinerary?.Select(item => new TourItineraryItemResponse(
                    item.Day, item.Title, item.Content, item.PlaceName, item.StartTime, item.EndTime)).ToArray())).ToArray(),
            ReviewHistory: detail.ReviewHistory.Select(history => new TourReviewHistoryItemResponse(
                history.AuditLogId,
                history.Action,
                history.ActorName,
                history.PreviousStatus,
                history.NewStatus,
                history.Reason,
                history.OccurredAtUtc)).ToArray(),
            AllowedActions: detail.AllowedActions,
            CoverImageUrl: detail.CoverImageUrl,
            Images: detail.Images?.Select(image => new TourImageResponse(
                image.Url, image.Title, image.Caption, image.Placement, image.Order)).ToArray(),
            DepartmentHeadName: detail.DepartmentHeadName));
    }

    [HttpPost("{tourId}/approve")]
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
        var result = await decisionHandler.HandleAsync(
            new AdminTourDecisionCommand(tourId, "DA_DUYET", IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(), CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);
        return Ok(MapDecision(result));
    }

    [HttpPost("{tourId}/reject")]
    [ProducesResponseType(typeof(TourReviewActionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TourReviewActionResponse>> RejectTour(
        [FromRoute] string tourId,
        [FromBody] AdminRejectTourRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await decisionHandler.HandleAsync(
            new AdminTourDecisionCommand(tourId, "TU_CHOI", request.Reason, HttpContext.Connection.RemoteIpAddress?.ToString(), HttpContext.TraceIdentifier),
            cancellationToken);
        return Ok(MapDecision(result));
    }

    [HttpPost("{tourId}/publish")]
    [ProducesResponseType(typeof(TourReviewActionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TourReviewActionResponse>> PublishTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var result = await decisionHandler.HandleAsync(
            new AdminTourDecisionCommand(tourId, "CONG_KHAI", IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(), CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);
        return Ok(MapDecision(result));
    }

    [HttpPost("{tourId}/discontinue")]
    [ProducesResponseType(typeof(TourReviewActionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TourReviewActionResponse>> DiscontinueTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var result = await decisionHandler.HandleAsync(
            new AdminTourDecisionCommand(tourId, "NGUNG_BAN", IpAddress: HttpContext.Connection.RemoteIpAddress?.ToString(), CorrelationId: HttpContext.TraceIdentifier),
            cancellationToken);
        return Ok(MapDecision(result));
    }

    [HttpPost]
    [ProducesResponseType(typeof(AdminTourWriteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AdminTourWriteResponse>> CreateTour(
        [FromBody] AdminTourWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await managementHandler.CreateAsync(MapWriteRequest(request), HttpContext.Connection.RemoteIpAddress?.ToString(), HttpContext.TraceIdentifier, cancellationToken);
        var response = new AdminTourWriteResponse(result.TourId, result.Code, result.Name, result.Status, result.Message);
        return CreatedAtAction(nameof(GetTourDetail), new { tourId = result.TourId }, response);
    }

    [HttpPut("{tourId}")]
    [ProducesResponseType(typeof(AdminTourWriteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AdminTourWriteResponse>> UpdateTour(
        [FromRoute] string tourId,
        [FromBody] AdminTourWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await managementHandler.UpdateAsync(tourId, MapWriteRequest(request), HttpContext.Connection.RemoteIpAddress?.ToString(), HttpContext.TraceIdentifier, cancellationToken);
        return Ok(new AdminTourWriteResponse(result.TourId, result.Code, result.Name, result.Status, result.Message));
    }

    [HttpDelete("{tourId}")]
    [ProducesResponseType(typeof(AdminTourDeleteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdminTourDeleteResponse>> DeleteTour(
        [FromRoute] string tourId,
        CancellationToken cancellationToken = default)
    {
        var result = await managementHandler.DeleteAsync(tourId, HttpContext.Connection.RemoteIpAddress?.ToString(), HttpContext.TraceIdentifier, cancellationToken);
        return Ok(new AdminTourDeleteResponse(result.TourId, result.Retired, result.Status, result.Message));
    }

    private static DPV.Application.Features.Tours.DTOs.AdminTourWriteDto MapWriteRequest(AdminTourWriteRequest request) => new(
        request.Code, request.Name, request.ShortDescription, request.Description, request.Days, request.Nights,
        request.AdultPrice, request.ChildPrice, request.InfantPrice, request.MinGuests, request.MaxGuests,
        request.TourTypeId, request.DepartmentId, request.CoverImageUrl, request.PlaceIds,
        request.Images.Select(image => new DPV.Application.Features.Tours.DTOs.AdminTourImageWriteDto(
            image.Url, image.Title, image.Caption, image.Placement, image.Order)).ToArray());

    private static TourReviewActionResponse MapDecision(DPV.Application.Features.Tours.DTOs.TourReviewActionResultDto result) =>
        new(result.TourId, result.Code, result.PreviousStatus, result.Status, result.ReviewerName,
            result.ReviewedAtUtc, result.Reason, result.AuditLogId, result.Message);
}
