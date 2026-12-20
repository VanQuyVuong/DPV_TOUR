using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Bookings.DTOs;
using DPV.Domain.Enums;

namespace DPV.Application.Features.Bookings.Queries;

public sealed record GetBookingInvoiceQuery(string BookingId);

public sealed class GetBookingInvoiceQueryHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IDepartureRepository _departureRepository;
    private readonly ITourRepository _tourRepository;

    public GetBookingInvoiceQueryHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository,
        IBookingRepository bookingRepository,
        IDepartureRepository departureRepository,
        ITourRepository tourRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
        _bookingRepository = bookingRepository;
        _departureRepository = departureRepository;
        _tourRepository = tourRepository;
    }

    public async Task<BookingInvoiceDto> HandleAsync(
        GetBookingInvoiceQuery query,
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
            throw new ForbiddenAppException("BOOKING_FORBIDDEN", "Bạn không có quyền xem hóa đơn của đơn đặt tour này.");
        }

        var departure = await _departureRepository.GetByIdAsync(booking.DepartureId, cancellationToken);
        var tour = departure is not null
            ? await _tourRepository.GetPublicTourByIdAsync(departure.TourId, cancellationToken)
            : null;

        var successPayment = booking.Payments
            .OrderByDescending(p => p.PaidAtUtc)
            .FirstOrDefault(p => p.Status == PaymentStatus.ThanhCong);

        var startDate = departure?.StartDateUtc ?? booking.BookedAtUtc;
        var endDate = departure?.EndDateUtc ?? booking.BookedAtUtc;

        var qrPayload =
            $"DPV-INVOICE|BK:{booking.Code}|TX:{successPayment?.TransactionCode ?? "UNPAID"}|DATE:{startDate:yyyy-MM-dd}|GUESTS:{booking.TotalGuests}|TOTAL:{booking.TotalAmount:0}";

        return new BookingInvoiceDto(
            booking.Id,
            booking.Code,
            booking.Status,
            booking.PaymentStatus,
            customer.CustomerCode,
            customer.FullName,
            customer.Phone,
            tour?.Code ?? "DPV-TOUR",
            tour?.Name ?? "Tour DPV",
            departure?.Code ?? booking.DepartureId,
            startDate,
            endDate,
            booking.AdultCount,
            booking.ChildCount,
            booking.InfantCount,
            booking.TotalGuests,
            booking.AdultUnitPrice,
            booking.ChildUnitPrice,
            booking.InfantUnitPrice,
            booking.TotalAmount,
            booking.Currency,
            successPayment?.TransactionCode,
            successPayment?.PaymentMethod,
            successPayment?.PaidAtUtc,
            qrPayload,
            booking.Passengers.Select(p => new BookingPassengerDto(
                p.Id, p.FullName, p.DateOfBirthUtc, p.Gender, p.PassengerType,
                p.DocumentNumber, p.Nationality, p.Phone, p.Email, p.IsContactPerson, p.Note)).ToArray());
    }
}
