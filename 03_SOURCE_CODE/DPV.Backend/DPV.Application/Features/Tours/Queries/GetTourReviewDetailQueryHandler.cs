using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Departments.Queries;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetTourReviewDetailQuery(string TourId);

public sealed class GetTourReviewDetailQueryHandler
{
    private readonly ResolveDepartmentHeadScopeService _scopeResolver;
    private readonly ITourReviewRepository _tourReviewRepository;

    public GetTourReviewDetailQueryHandler(
        ResolveDepartmentHeadScopeService scopeResolver,
        ITourReviewRepository tourReviewRepository)
    {
        _scopeResolver = scopeResolver ?? throw new ArgumentNullException(nameof(scopeResolver));
        _tourReviewRepository = tourReviewRepository ?? throw new ArgumentNullException(nameof(tourReviewRepository));
    }

    public async Task<TourReviewDetailDto> HandleAsync(
        GetTourReviewDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var tourId = TourReviewValidators.ValidateObjectId(query.TourId, "tourId");
        var scope = await _scopeResolver.ResolveRequiredScopeAsync(cancellationToken);

        var detail = await _tourReviewRepository.GetTourDetailInScopeAsync(
            tourId,
            scope.DepartmentIds,
            cancellationToken);

        if (detail is null)
        {
            throw new NotFoundAppException(
                "TOUR_NOT_FOUND",
                "Không tìm thấy tour trong phạm vi phòng ban được phân công.");
        }

        return detail;
    }
}
