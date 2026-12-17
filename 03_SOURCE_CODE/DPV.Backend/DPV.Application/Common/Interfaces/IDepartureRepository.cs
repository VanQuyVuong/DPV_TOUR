using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IDepartureRepository
{
    Task<IReadOnlyList<Departure>> GetPublicByTourIdAsync(string tourId, CancellationToken cancellationToken);
}
