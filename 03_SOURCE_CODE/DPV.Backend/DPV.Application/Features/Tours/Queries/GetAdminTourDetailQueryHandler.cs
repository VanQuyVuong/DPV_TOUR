using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetAdminTourDetailQuery(string TourId);

public sealed class GetAdminTourDetailQueryHandler(ITourReviewRepository repository)
{
    public async Task<TourReviewDetailDto> HandleAsync(
        GetAdminTourDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var tourId = TourReviewValidators.ValidateObjectId(query.TourId, "tourId");
        return await repository.GetAdminTourDetailAsync(tourId, cancellationToken)
            ?? throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy tour.");
    }
}
