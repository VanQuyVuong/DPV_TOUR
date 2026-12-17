using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public interface ITourRepository
{
    Task<IReadOnlyList<Tour>> GetPublishedAsync(CancellationToken cancellationToken);
    Task<Tour?> GetPublishedByIdAsync(string id, CancellationToken cancellationToken);
}
