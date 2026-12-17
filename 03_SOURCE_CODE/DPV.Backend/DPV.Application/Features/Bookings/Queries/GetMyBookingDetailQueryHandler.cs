using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.DTOs;

namespace DPV.Application.Features.Bookings.Queries;

public sealed record GetMyBookingDetailQuery(string BookingId);

public sealed class GetMyBookingDetailQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IBookingRepository _bookingRepository;

    public GetMyBookingDetailQueryHandler(
        ICurrentUserService currentUserService,
        IBookingRepository bookingRepository)
    {
        _currentUserService = currentUserService;
        _bookingRepository = bookingRepository;
    }

    public async Task<BookingDto> HandleAsync(
        GetMyBookingDetailQuery query,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Vui lòng đăng nhập để xem chi tiết booking.");
        }

        if (string.IsNullOrWhiteSpace(query.BookingId))
        {
            throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy booking.");
        }

        var booking = await _bookingRepository.GetByIdAndCustomerIdAsync(
            query.BookingId.Trim(),
            _currentUserService.AccountId,
            cancellationToken);

        if (booking is null || !booking.IsOwnedBy(_currentUserService.AccountId))
        {
            throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy booking.");
        }

        return new BookingDto(
            Id: booking.Id,
            Code: booking.Code,
            CustomerId: booking.CustomerId,
            DepartureId: booking.DepartureId,
            Status: booking.Status.ToString(),
            CreatedAtUtc: booking.CreatedAtUtc);
    }
}
