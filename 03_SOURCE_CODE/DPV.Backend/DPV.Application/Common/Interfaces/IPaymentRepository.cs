using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IPaymentRepository
{
    Task<PaymentTransaction?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);
    Task<IReadOnlyList<PaymentTransaction>> GetByBookingIdAsync(string bookingId, CancellationToken cancellationToken);
    Task<PaymentTransaction> CreateAsync(PaymentTransaction payment, CancellationToken cancellationToken);
}
