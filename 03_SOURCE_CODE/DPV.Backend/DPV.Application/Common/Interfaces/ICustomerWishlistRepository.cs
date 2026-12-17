using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface ICustomerWishlistRepository
{
    Task<IReadOnlyList<TourWishlistItem>> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken);
    Task<TourWishlistItem> AddIdempotentAsync(string customerId, string tourId, DateTime createdAtUtc, CancellationToken cancellationToken);
    Task RemoveAsync(string customerId, string tourId, CancellationToken cancellationToken);
}
