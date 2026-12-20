using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IBookingRepository
{
    Task<Booking> CreateWithPassengersAsync(
        Booking booking,
        IReadOnlyList<BookingPassenger> passengers,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken);
    Task<Booking?> GetByIdAsync(string bookingId, CancellationToken cancellationToken);
    Task<bool> TryUpdatePaymentOutcomeAsync(
        string bookingId,
        string expectedCurrentStatus,
        string nextBookingStatus,
        string nextPaymentStatus,
        CancellationToken cancellationToken);
}
