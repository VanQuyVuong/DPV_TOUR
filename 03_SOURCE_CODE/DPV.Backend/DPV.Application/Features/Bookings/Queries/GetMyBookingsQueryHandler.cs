using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.DTOs;

namespace DPV.Application.Features.Bookings.Queries;

public sealed record GetMyBookingsQuery;

public sealed class GetMyBookingsQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IBookingRepository _bookingRepository;

    public GetMyBookingsQueryHandler(
        ICurrentUserService currentUserService,
        IBookingRepository bookingRepository)
    {
        _currentUserService = currentUserService;
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<BookingDto>> HandleAsync(
        GetMyBookingsQuery query,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Vui lòng đăng nhập để xem danh sách booking.");
        }

        var bookings = await _bookingRepository.GetByCustomerIdAsync(
            _currentUserService.AccountId,
            cancellationToken);

        return bookings
            .Where(b => b.IsOwnedBy(_currentUserService.AccountId))
            .Select(b => new BookingDto(
                Id: b.Id,
                Code: b.Code,
                CustomerId: b.CustomerId,
                DepartureId: b.DepartureId,
                Status: b.Status.ToString(),
                CreatedAtUtc: b.CreatedAtUtc))
            .ToArray();
    }
}
