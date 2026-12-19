using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.DTOs;
using DPV.Application.Features.Bookings.Queries;
using DPV_BACKEND.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

public sealed record CreateBookingPassengerHttpRequest(
    string FullName,
    string PassengerType,
    DateTime? DateOfBirthUtc,
    string? Gender,
    string? Nationality,
    string? DocumentNumber,
    bool IsContactPerson,
    string? Phone,
    string? Email,
    string? Note);

public sealed record CreateBookingHttpRequest(
    string DepartureId,
    string? Note,
    IReadOnlyList<CreateBookingPassengerHttpRequest> Passengers);

public sealed record SimulateBookingPaymentHttpRequest(
    string PaymentMethod,
    string Outcome,
    string IdempotencyKey);

public sealed record CancelMyBookingHttpRequest(string Reason);

[ApiController]
[Route("api/v1/bookings")]
[Authorize(Policy = AuthServiceCollectionExtensions.RequireKhachHangPolicy)]
public sealed class BookingsController : ControllerBase
{
    private readonly CreateBookingCommandHandler _createBookingHandler;
    private readonly GetMyBookingsQueryHandler _getMyBookingsHandler;
    private readonly GetMyBookingDetailQueryHandler _getMyBookingDetailHandler;
    private readonly SimulateBookingPaymentCommandHandler _simulatePaymentHandler;
    private readonly GetBookingInvoiceQueryHandler _getInvoiceHandler;
    private readonly GetBookingCancellationPreviewQueryHandler _getCancellationPreviewHandler;
    private readonly CancelMyBookingCommandHandler _cancelBookingHandler;

    public BookingsController(
        CreateBookingCommandHandler createBookingHandler,
        GetMyBookingsQueryHandler getMyBookingsHandler,
        GetMyBookingDetailQueryHandler getMyBookingDetailHandler,
        SimulateBookingPaymentCommandHandler simulatePaymentHandler,
        GetBookingInvoiceQueryHandler getInvoiceHandler,
        GetBookingCancellationPreviewQueryHandler getCancellationPreviewHandler,
        CancelMyBookingCommandHandler cancelBookingHandler)
    {
        _createBookingHandler = createBookingHandler;
        _getMyBookingsHandler = getMyBookingsHandler;
        _getMyBookingDetailHandler = getMyBookingDetailHandler;
        _simulatePaymentHandler = simulatePaymentHandler;
        _getInvoiceHandler = getInvoiceHandler;
        _getCancellationPreviewHandler = getCancellationPreviewHandler;
        _cancelBookingHandler = cancelBookingHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookingDto>> CreateBooking(
        [FromBody] CreateBookingHttpRequest request,
        CancellationToken cancellationToken)
    {
        var passengers = (request.Passengers ?? [])
            .Select(p => new CreateBookingPassengerInput(
                p.FullName,
                p.PassengerType,
                p.DateOfBirthUtc,
                p.Gender,
                p.Nationality,
                p.DocumentNumber,
                p.IsContactPerson,
                p.Phone,
                p.Email,
                p.Note))
            .ToArray();

        var dto = await _createBookingHandler.HandleAsync(
            new CreateBookingCommand(request.DepartureId, request.Note, passengers),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BookingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BookingDto>>> GetMyBookings(
        CancellationToken cancellationToken)
    {
        var bookings = await _getMyBookingsHandler.HandleAsync(new GetMyBookingsQuery(), cancellationToken);
        return Ok(bookings);
    }

    [HttpGet("{bookingId}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingDto>> GetMyBookingDetail(
        [FromRoute] string bookingId,
        CancellationToken cancellationToken)
    {
        var dto = await _getMyBookingDetailHandler.HandleAsync(
            new GetMyBookingDetailQuery(bookingId),
            cancellationToken);

        return Ok(dto);
    }

    [HttpPost("{bookingId}/payments/simulate")]
    [ProducesResponseType(typeof(PaymentTransactionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PaymentTransactionDto>> SimulatePayment(
        [FromRoute] string bookingId,
        [FromBody] SimulateBookingPaymentHttpRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _simulatePaymentHandler.HandleAsync(
            new SimulateBookingPaymentCommand(
                bookingId,
                request.PaymentMethod,
                request.Outcome,
                request.IdempotencyKey),
            cancellationToken);

        return Ok(dto);
    }

    [HttpGet("{bookingId}/invoice")]
    [ProducesResponseType(typeof(BookingInvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingInvoiceDto>> GetBookingInvoice(
        [FromRoute] string bookingId,
        CancellationToken cancellationToken)
    {
        var dto = await _getInvoiceHandler.HandleAsync(
            new GetBookingInvoiceQuery(bookingId),
            cancellationToken);

        return Ok(dto);
    }

    [HttpGet("{bookingId}/cancellation-preview")]
    [ProducesResponseType(typeof(BookingCancellationPreviewDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookingCancellationPreviewDto>> GetCancellationPreview(
        [FromRoute] string bookingId,
        CancellationToken cancellationToken)
    {
        var dto = await _getCancellationPreviewHandler.HandleAsync(
            new GetBookingCancellationPreviewQuery(bookingId),
            cancellationToken);

        return Ok(dto);
    }

    [HttpPost("{bookingId}/cancel")]
    [ProducesResponseType(typeof(CancelMyBookingResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CancelMyBookingResultDto>> CancelBooking(
        [FromRoute] string bookingId,
        [FromBody] CancelMyBookingHttpRequest request,
        CancellationToken cancellationToken)
    {
        var dto = await _cancelBookingHandler.HandleAsync(
            new CancelMyBookingCommand(bookingId, request.Reason),
            cancellationToken);

        return Ok(dto);
    }
}
