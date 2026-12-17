using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IBookingRepository
{
    Task<Booking> CreateAsync(
        string code,
        string customerId,
        string departureId,
        DateTime createdAtUtc,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken);

    Task<Booking?> GetByIdAndCustomerIdAsync(string id, string customerId, CancellationToken cancellationToken);
}
