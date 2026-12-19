using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.Commands;
using DPV.Application.Features.Bookings.DTOs;

namespace DPV.Application.Features.Bookings.Queries;

public sealed record GetMyBookingsQuery;

public sealed class GetMyBookingsQueryHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly IBookingRepository _bookingRepository;

    public GetMyBookingsQueryHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        IBookingRepository bookingRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<BookingDto>> HandleAsync(
        GetMyBookingsQuery query,
        CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var customer = await _customerRepository.GetByAccountIdAsync(accountId, cancellationToken);
        if (customer is null)
        {
            return [];
        }

        var bookings = await _bookingRepository.GetByCustomerIdAsync(customer.Id, cancellationToken);
        return bookings.Select(CreateBookingCommandHandler.Map).ToArray();
    }
}
