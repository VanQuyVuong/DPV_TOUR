using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface IDepartureRepository
{
    Task<IReadOnlyList<Departure>> GetOpenByTourIdAsync(string tourId, CancellationToken cancellationToken);
    Task<Departure?> GetByIdAsync(string departureId, CancellationToken cancellationToken);
    Task<bool> TryReserveSeatsAsync(string departureId, int seats, CancellationToken cancellationToken);
}
