using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departures.DTOs;

namespace DPV.Application.Features.Departures.Queries;

public sealed record GetPublicTourDeparturesQuery(string TourId);

public sealed class GetPublicTourDeparturesQueryHandler
{
    private readonly ITourRepository _tourRepository;
    private readonly IDepartureRepository _departureRepository;

    public GetPublicTourDeparturesQueryHandler(
        ITourRepository tourRepository,
        IDepartureRepository departureRepository)
    {
        _tourRepository = tourRepository;
        _departureRepository = departureRepository;
    }

    public async Task<IReadOnlyList<PublicDepartureDto>> HandleAsync(
        GetPublicTourDeparturesQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.TourId))
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");
        }

        var tourId = query.TourId.Trim();
        var tour = await _tourRepository.GetPublishedByIdAsync(tourId, cancellationToken);
        if (tour is null || !tour.IsPublished())
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");
        }

        var departures = await _departureRepository.GetPublicByTourIdAsync(tour.Id, cancellationToken);

        return departures
            .Where(d => d.IsPubliclyVisible())
            .Select(d => new PublicDepartureDto(
                Id: d.Id,
                TourId: d.TourId,
                StartDateUtc: d.StartDateUtc,
                Capacity: d.Capacity,
                Status: d.Status.ToString()))
            .ToArray();
    }
}
