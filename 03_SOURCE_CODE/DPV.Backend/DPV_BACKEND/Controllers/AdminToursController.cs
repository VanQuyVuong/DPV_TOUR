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
    AdminTourDecisionCommandHandler decisionHandler) : ControllerBase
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
                departure.GuideNames)).ToArray(),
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

    private static TourReviewActionResponse MapDecision(DPV.Application.Features.Tours.DTOs.TourReviewActionResultDto result) =>
        new(result.TourId, result.Code, result.PreviousStatus, result.Status, result.ReviewerName,
            result.ReviewedAtUtc, result.Reason, result.AuditLogId, result.Message);
}
