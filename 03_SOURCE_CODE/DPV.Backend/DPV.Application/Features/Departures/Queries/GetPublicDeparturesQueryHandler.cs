using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;

namespace DPV.Application.Features.Departures.Queries;

public sealed record GetPublicDeparturesQuery(
    string? Search = null,
    string? TourTypeId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    DateTime? FromDateUtc = null,
    DateTime? ToDateUtc = null,
    int Page = 1,
    int PageSize = 12);

public sealed class GetPublicDeparturesQueryHandler
{
    private readonly IPublicDepartureReadRepository _repository;

    public GetPublicDeparturesQueryHandler(IPublicDepartureReadRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<PagedResult<PublicDepartureCardDto>> HandleAsync(
        GetPublicDeparturesQuery query,
        CancellationToken cancellationToken = default)
    {
        var filter = new PublicDepartureFilter(
            query.Search,
            query.TourTypeId,
            query.MinPrice,
            query.MaxPrice,
            query.FromDateUtc,
            query.ToDateUtc,
            Math.Max(1, query.Page),
            Math.Clamp(query.PageSize, 1, 50));

        return _repository.GetPublicOpenDeparturesAsync(filter, cancellationToken);
    }
}

public sealed record GetPublicDepartureDetailQuery(string DepartureId);

public sealed class GetPublicDepartureDetailQueryHandler
{
    private readonly IPublicDepartureReadRepository _repository;

    public GetPublicDepartureDetailQueryHandler(IPublicDepartureReadRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<PublicDepartureDetailDto> HandleAsync(
        GetPublicDepartureDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query.DepartureId))
        {
            throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy chuyến khởi hành.");
        }

        var detail = await _repository.GetPublicDepartureDetailAsync(query.DepartureId.Trim(), cancellationToken);
        if (detail is null)
        {
            throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy chuyến khởi hành đang mở bán.");
        }

        return detail;
    }
}
