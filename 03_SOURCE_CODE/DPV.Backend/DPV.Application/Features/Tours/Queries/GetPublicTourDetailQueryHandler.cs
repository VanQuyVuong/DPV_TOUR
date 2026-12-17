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
        _tourRepository = tourRepository;
    }

    public async Task<PublicTourDto> HandleAsync(
        GetPublicTourDetailQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.TourId))
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");
        }

        var tour = await _tourRepository.GetPublishedByIdAsync(query.TourId.Trim(), cancellationToken);
        if (tour is null || !tour.IsPublished())
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour công khai.");
        }

        return new PublicTourDto(
            Id: tour.Id,
            Code: tour.Code,
            Name: tour.Name,
            DepartmentId: tour.DepartmentId,
            Status: tour.Status.ToString());
    }
}
