using DPV.Application.Common.Models;
using DPV.Domain.Entities;

namespace DPV.Application.Common.Interfaces;

public sealed record PublicTourFilter(
    string? Search = null,
    string? TourTypeId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 12);

public interface ITourRepository
{
    Task<PagedResult<Tour>> GetPublicToursAsync(PublicTourFilter filter, CancellationToken cancellationToken);
    Task<Tour?> GetPublicTourByIdAsync(string tourId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Tour>> GetPublicToursByIdsAsync(IReadOnlyCollection<string> tourIds, CancellationToken cancellationToken);
}
