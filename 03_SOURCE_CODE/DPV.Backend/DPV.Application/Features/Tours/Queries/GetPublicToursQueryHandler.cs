using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetPublicToursQuery;

public sealed class GetPublicToursQueryHandler
{
    private readonly ITourRepository _tourRepository;

    public GetPublicToursQueryHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<IReadOnlyList<PublicTourDto>> HandleAsync(
        GetPublicToursQuery query,
        CancellationToken cancellationToken)
    {
        var tours = await _tourRepository.GetPublishedAsync(cancellationToken);

        return tours
            .Where(t => t.IsPublished())
            .Select(t => new PublicTourDto(
                Id: t.Id,
                Code: t.Code,
                Name: t.Name,
                DepartmentId: t.DepartmentId,
                Status: t.Status.ToString()))
            .ToArray();
    }
}
