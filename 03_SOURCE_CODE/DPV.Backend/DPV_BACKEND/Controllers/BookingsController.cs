using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.Queries;
using DPV_BACKEND.Contracts.Bookings.Requests;
using DPV_BACKEND.Contracts.Bookings.Responses;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/bookings")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireKhachHangPolicy)]
public sealed class BookingsController : ControllerBase
{
    private readonly CreateBookingCommandHandler _createBookingHandler;
    private readonly GetMyBookingsQueryHandler _getMyBookingsHandler;
    private readonly GetMyBookingDetailQueryHandler _getMyBookingDetailHandler;

    public BookingsController(
        CreateBookingCommandHandler createBookingHandler,
        GetMyBookingsQueryHandler getMyBookingsHandler,
        GetMyBookingDetailQueryHandler getMyBookingDetailHandler)
    {
        _createBookingHandler = createBookingHandler;
        _getMyBookingsHandler = getMyBookingsHandler;
        _getMyBookingDetailHandler = getMyBookingDetailHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> CreateBooking(
        [FromBody] CreateBookingRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _createBookingHandler.HandleAsync(
            new CreateBookingCommand(request.DepartureId),
            cancellationToken);

        var response = new BookingResponse(
            dto.Id, dto.Code, dto.CustomerId, dto.DepartureId, dto.Status, dto.CreatedAtUtc);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BookingResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookingResponse>>> GetMyBookings(
        CancellationToken cancellationToken)
    {
        var bookings = await _getMyBookingsHandler.HandleAsync(new GetMyBookingsQuery(), cancellationToken);

        var response = bookings
            .Select(b => new BookingResponse(b.Id, b.Code, b.CustomerId, b.DepartureId, b.Status, b.CreatedAtUtc))
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingResponse>> GetMyBookingDetail(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var dto = await _getMyBookingDetailHandler.HandleAsync(
            new GetMyBookingDetailQuery(id),
            cancellationToken);

        return Ok(new BookingResponse(
            dto.Id, dto.Code, dto.CustomerId, dto.DepartureId, dto.Status, dto.CreatedAtUtc));
    }
}
