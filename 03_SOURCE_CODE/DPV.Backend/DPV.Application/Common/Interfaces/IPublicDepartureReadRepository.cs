using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;

namespace DPV.Application.Common.Interfaces;

public sealed record PublicDepartureFilter(
    string? Search = null,
    string? TourTypeId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    DateTime? FromDateUtc = null,
    DateTime? ToDateUtc = null,
    int Page = 1,
    int PageSize = 12);

public interface IPublicDepartureReadRepository
{
    Task<PagedResult<PublicDepartureCardDto>> GetPublicOpenDeparturesAsync(
        PublicDepartureFilter filter,
        CancellationToken cancellationToken = default);

    Task<PublicDepartureDetailDto?> GetPublicDepartureDetailAsync(
        string departureId,
        CancellationToken cancellationToken = default);
}
