using DPV.Application.Features.Guides.Queries;
using DPV_BACKEND.Common;
using DPV_BACKEND.Contracts.Guides.Requests;
using DPV_BACKEND.Contracts.Guides.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

/// <summary>
/// HDV (Guide) operational read endpoints (HDV-01..HDV-03) strictly protected by JWT authentication
/// and live HDV authorization policy. Guide identity and departure assignment scope are always
/// resolved on the server from the authenticated user's JWT sub -> HO_SO_NHAN_SU -> PHAN_CONG_HDV.
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireHdvPolicy)]
public sealed class GuidesController : ControllerBase
{
    private readonly GetMyAssignedDeparturesQueryHandler _getMyDeparturesHandler;
    private readonly GetGuideDepartureDetailQueryHandler _getDepartureDetailHandler;
    private readonly GetGuideDeparturePassengersQueryHandler _getDeparturePassengersHandler;

    public GuidesController(
        GetMyAssignedDeparturesQueryHandler getMyDeparturesHandler,
        GetGuideDepartureDetailQueryHandler getDepartureDetailHandler,
        GetGuideDeparturePassengersQueryHandler getDeparturePassengersHandler)
    {
        _getMyDeparturesHandler = getMyDeparturesHandler;
        _getDepartureDetailHandler = getDepartureDetailHandler;
        _getDeparturePassengersHandler = getDeparturePassengersHandler;
    }

    [HttpGet("guides/me/departures")]
    [ProducesResponseType(typeof(PagedGuideDeparturesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedGuideDeparturesResponse>> GetMyDepartures(
        [FromQuery] GetGuideDeparturesRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _getMyDeparturesHandler.HandleAsync(
            new GetMyAssignedDeparturesQuery(
                Scope: request.Scope,
                DepartureStatus: request.DepartureStatus,
                GuideRole: request.GuideRole,
                Search: request.Search,
                FromDateUtc: request.FromDateUtc,
                ToDateUtc: request.ToDateUtc,
                Page: request.Page,
                PageSize: request.PageSize),
            cancellationToken);

        var profile = result.GuideProfile is null
            ? null
            : new GuideStaffProfileResponse(
                StaffProfileId: result.GuideProfile.StaffProfileId,
                StaffCode: result.GuideProfile.StaffCode,
                FullName: result.GuideProfile.FullName,
                Status: result.GuideProfile.Status);

        var items = result.Departures.Items
            .Select(d => new GuideAssignedDepartureItemResponse(
                DepartureId: d.DepartureId,
                DepartureCode: d.DepartureCode,
                TourId: d.TourId,
                TourCode: d.TourCode,
                TourName: d.TourName,
                TourTypeName: d.TourTypeName,
                DepartmentName: d.DepartmentName,
                DurationDays: d.DurationDays,
                DurationNights: d.DurationNights,
                StartDateUtc: d.StartDateUtc,
                EndDateUtc: d.EndDateUtc,
                DepartureStatus: d.DepartureStatus,
                MaxCapacity: d.MaxCapacity,
                BookedCount: d.BookedCount,
                AssignmentId: d.AssignmentId,
                GuideRole: d.GuideRole,
                AssignmentStatus: d.AssignmentStatus,
                AssignedAtUtc: d.AssignedAtUtc,
                AssignmentNote: d.AssignmentNote))
            .ToList();

        return Ok(new PagedGuideDeparturesResponse(
            HasStaffProfile: result.HasStaffProfile,
            GuideProfile: profile,
            Items: items,
            TotalCount: result.Departures.TotalCount,
            Page: result.Departures.Page,
            PageSize: result.Departures.PageSize,
            TotalPages: result.Departures.TotalPages));
    }

    [HttpGet("departures/{departureId}/guide-detail")]
    [ProducesResponseType(typeof(GuideDepartureDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GuideDepartureDetailResponse>> GetDepartureDetail(
        [FromRoute] string departureId,
        CancellationToken cancellationToken = default)
    {
        var detail = await _getDepartureDetailHandler.HandleAsync(
            new GetGuideDepartureDetailQuery(departureId),
            cancellationToken);

        return Ok(new GuideDepartureDetailResponse(
            DepartureId: detail.DepartureId,
            DepartureCode: detail.DepartureCode,
            DepartureStatus: detail.DepartureStatus,
            StartDateUtc: detail.StartDateUtc,
            EndDateUtc: detail.EndDateUtc,
            MaxCapacity: detail.MaxCapacity,
            BookedCount: detail.BookedCount,
            TourId: detail.TourId,
            TourCode: detail.TourCode,
            TourName: detail.TourName,
            TourTypeName: detail.TourTypeName,
            ShortDescription: detail.ShortDescription,
            Description: detail.Description,
            DurationDays: detail.DurationDays,
            DurationNights: detail.DurationNights,
            DepartmentName: detail.DepartmentName,
            MyAssignment: new GuideMyAssignmentResponse(
                AssignmentId: detail.MyAssignment.AssignmentId,
                GuideRole: detail.MyAssignment.GuideRole,
                AssignmentStatus: detail.MyAssignment.AssignmentStatus,
                AssignedAtUtc: detail.MyAssignment.AssignedAtUtc,
                Note: detail.MyAssignment.Note),
            CoGuides: detail.CoGuides
                .Select(c => new GuideCoGuideResponse(
                    StaffCode: c.StaffCode,
                    FullName: c.FullName,
                    GuideRole: c.GuideRole,
                    PhoneNumber: c.PhoneNumber))
                .ToList(),
            DepartmentContacts: detail.DepartmentContacts
                .Select(dc => new GuideDepartmentContactResponse(
                    RoleLabel: dc.RoleLabel,
                    FullName: dc.FullName,
                    PhoneNumber: dc.PhoneNumber))
                .ToList(),
            Itinerary: detail.Itinerary
                .Select(it => new GuideItineraryItemResponse(
                    ItineraryId: it.ItineraryId,
                    DayNumber: it.DayNumber,
                    Order: it.Order,
                    Title: it.Title,
                    Content: it.Content,
                    StartTime: it.StartTime,
                    EndTime: it.EndTime,
                    PlaceName: it.PlaceName,
                    PlaceAddress: it.PlaceAddress,
                    ProvinceName: it.ProvinceName))
                .ToList(),
            TourPlaces: detail.TourPlaces
                .Select(tp => new GuideTourPlaceResponse(
                    Order: tp.Order,
                    PlaceName: tp.PlaceName,
                    ProvinceName: tp.ProvinceName,
                    Note: tp.Note))
                .ToList(),
            OperationalNotes: detail.OperationalNotes
                .Select(n => new GuideOperationalNoteResponse(
                    NoteId: n.NoteId,
                    AuthorName: n.AuthorName,
                    ItineraryId: n.ItineraryId,
                    Content: n.Content,
                    UpdatedAtUtc: n.UpdatedAtUtc))
                .ToList()));
    }

    [HttpGet("departures/{departureId}/passengers")]
    [ProducesResponseType(typeof(PagedGuidePassengersResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedGuidePassengersResponse>> GetDeparturePassengers(
        [FromRoute] string departureId,
        [FromQuery] GetGuidePassengersRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _getDeparturePassengersHandler.HandleAsync(
            new GetGuideDeparturePassengersQuery(
                DepartureId: departureId,
                Search: request.Search,
                PassengerType: request.PassengerType,
                Page: request.Page,
                PageSize: request.PageSize),
            cancellationToken);

        var items = result.Passengers.Items
            .Select(p => new GuidePassengerItemResponse(
                PassengerId: p.PassengerId,
                BookingCode: p.BookingCode,
                FullName: p.FullName,
                PassengerType: p.PassengerType,
                Gender: p.Gender,
                Nationality: p.Nationality,
                IsContactPerson: p.IsContactPerson,
                ContactPhone: p.ContactPhone,
                MaskedDocumentNumber: p.MaskedDocumentNumber,
                SpecialNote: p.SpecialNote))
            .ToList();

        return Ok(new PagedGuidePassengersResponse(
            Departure: new GuideDeparturePassengersHeaderResponse(
                DepartureId: result.Departure.DepartureId,
                DepartureCode: result.Departure.DepartureCode,
                TourName: result.Departure.TourName,
                StartDateUtc: result.Departure.StartDateUtc,
                EndDateUtc: result.Departure.EndDateUtc,
                TotalConfirmedBookings: result.Departure.TotalConfirmedBookings,
                TotalPassengers: result.Departure.TotalPassengers),
            Items: items,
            TotalCount: result.Passengers.TotalCount,
            Page: result.Passengers.Page,
            PageSize: result.Passengers.PageSize,
            TotalPages: result.Passengers.TotalPages));
    }
}
