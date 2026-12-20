using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface ICustomerProfileRepository
{
    Task<CustomerProfile?> GetByAccountIdAsync(string accountId, CancellationToken cancellationToken);
    Task<CustomerProfile> EnsureByAccountIdAsync(string accountId, string defaultFullName, CancellationToken cancellationToken);
    Task<CustomerProfile> UpsertByAccountIdAsync(
        string accountId,
        string fullName,
        DateTime? dateOfBirthUtc,
        string? gender,
        string? phone,
        string? address,
        string? nationality,
        CancellationToken cancellationToken);
}
