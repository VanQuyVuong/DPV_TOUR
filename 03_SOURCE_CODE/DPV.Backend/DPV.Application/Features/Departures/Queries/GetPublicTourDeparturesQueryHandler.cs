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
        _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
        _departureRepository = departureRepository ?? throw new ArgumentNullException(nameof(departureRepository));
    }

    public async Task<IReadOnlyList<PublicDepartureDto>> HandleAsync(
        GetPublicTourDeparturesQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.TourId))
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");
        }

        var tour = await _tourRepository.GetPublicTourByIdAsync(query.TourId.Trim(), cancellationToken);
        if (tour is null)
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");
        }

        var departures = await _departureRepository.GetOpenByTourIdAsync(tour.Id, cancellationToken);
        return departures.Select(d => new PublicDepartureDto(
            d.Id,
            d.TourId,
            d.Code,
            d.StartDateUtc,
            d.EndDateUtc,
            d.MaxSeats,
            d.BookedSeats,
            d.RemainingSeats,
            d.AdultPrice,
            d.ChildPrice,
            d.InfantPrice,
            d.Status)).ToArray();
    }
}
