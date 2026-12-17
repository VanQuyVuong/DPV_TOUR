using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface ICustomerProfileRepository
{
    Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken);
    Task<CustomerProfile> UpsertByAccountIdAsync(
        string accountId,
        string fullName,
        string? phone,
        CancellationToken cancellationToken);
}
