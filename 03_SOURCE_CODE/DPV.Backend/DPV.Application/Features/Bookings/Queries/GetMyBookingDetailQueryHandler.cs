using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.DTOs;

namespace DPV.Application.Features.Bookings.Queries;

public sealed record GetMyBookingDetailQuery(string BookingId);

public sealed class GetMyBookingDetailQueryHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly IBookingRepository _bookingRepository;

    public GetMyBookingDetailQueryHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        IBookingRepository bookingRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<BookingDto> HandleAsync(
        GetMyBookingDetailQuery query,
        CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var customer = await _customerRepository.GetByAccountIdAsync(accountId, cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        var booking = await _bookingRepository.GetByIdAsync(query.BookingId.Trim(), cancellationToken)
            ?? throw new NotFoundAppException("BOOKING_NOT_FOUND", "Không tìm thấy đơn đặt tour.");

        if (!string.Equals(booking.CustomerId, customer.Id, StringComparison.Ordinal))
        {
            throw new ForbiddenAppException("BOOKING_FORBIDDEN", "Bạn không có quyền truy cập đơn đặt tour này.");
        }

        return CreateBookingCommandHandler.Map(booking);
    }
}
