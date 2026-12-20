using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Tours.DTOs;
using DPV.Domain.Entities;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetPublicToursQuery(
    string? Search = null,
    string? TourTypeId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int Page = 1,
    int PageSize = 12);

public sealed class GetPublicToursQueryHandler
{
    private readonly ITourRepository _tourRepository;

    public GetPublicToursQueryHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
    }

    public async Task<PagedResult<PublicTourDto>> HandleAsync(
        GetPublicToursQuery query,
        CancellationToken cancellationToken)
    {
        var filter = new PublicTourFilter(
            query.Search,
            query.TourTypeId,
            query.MinPrice,
            query.MaxPrice,
            query.Page,
            query.PageSize);

        var paged = await _tourRepository.GetPublicToursAsync(filter, cancellationToken);
        var items = paged.Items.Select(Map).ToArray();
        return new PagedResult<PublicTourDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }

    internal static PublicTourDto Map(Tour t) => new(
        t.Id,
        t.Code,
        t.Name,
        t.ShortDescription,
        t.Description,
        t.Days,
        t.Nights,
        t.AdultPrice,
        t.ChildPrice,
        t.InfantPrice,
        t.MinGuests,
        t.MaxGuests,
        t.TourTypeId,
        t.TourTypeName,
        t.DepartmentId,
        t.Status,
        t.OpenDepartureCount,
        t.Destinations.Select(d => new PublicTourDestinationDto(
            d.PlaceId, d.PlaceName, d.ProvinceName, d.Order, d.Note)).ToArray(),
        t.CoverImageUrl,
        t.Images.OrderBy(i => i.Order).Select(i => new TourImageDto(
            i.Url, i.Title, i.Caption, i.Placement, i.Order)).ToArray());
}
