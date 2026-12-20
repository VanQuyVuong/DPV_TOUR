using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetPublicTourDetailQuery(string TourId);

public sealed class GetPublicTourDetailQueryHandler
{
    private readonly ITourRepository _tourRepository;

    public GetPublicTourDetailQueryHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository ?? throw new ArgumentNullException(nameof(tourRepository));
    }

    public async Task<PublicTourDto> HandleAsync(
        GetPublicTourDetailQuery query,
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

        return GetPublicToursQueryHandler.Map(tour);
    }
}
