using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departures.DTOs;
using DPV.Application.Features.Departures.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Departures.Queries;

public sealed record GetManagerDeparturesQuery(
    string? TourId,
    string? Status,
    DateTime? FromDateUtc,
    DateTime? ToDateUtc,
    string? Search,
    int Page = ManagerDepartureValidators.DefaultPage,
    int PageSize = ManagerDepartureValidators.DefaultPageSize);

public sealed class GetManagerDeparturesQueryHandler
{
    private readonly IManagerDepartureRepository _repository;

    public GetManagerDeparturesQueryHandler(IManagerDepartureRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<PagedResult<ManagerDepartureSummaryDto>> HandleAsync(
        GetManagerDeparturesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var (page, pageSize) = ManagerDepartureValidators.NormalizePagination(query.Page, query.PageSize);
        var normalizedStatus = string.IsNullOrWhiteSpace(query.Status)
            ? null
            : query.Status.Trim().ToUpperInvariant();

        if (normalizedStatus is not null && !ManagerRules.IsValidDepartureStatus(normalizedStatus))
        {
            throw new BadRequestAppException(
                "INVALID_DEPARTURE_STATUS",
                "Trạng thái đợt khởi hành không hợp lệ.");
        }

        return _repository.GetPagedAsync(
            new ManagerDepartureQueryCriteria(
                TourId: string.IsNullOrWhiteSpace(query.TourId) ? null : query.TourId.Trim(),
                Status: normalizedStatus,
                FromDateUtc: query.FromDateUtc,
                ToDateUtc: query.ToDateUtc,
                Search: string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
                Page: page,
                PageSize: pageSize),
            cancellationToken);
    }
}

public sealed record GetManagerDepartureDetailQuery(string DepartureId);

public sealed class GetManagerDepartureDetailQueryHandler
{
    private readonly IManagerDepartureRepository _repository;

    public GetManagerDepartureDetailQueryHandler(IManagerDepartureRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<ManagerDepartureDetailDto> HandleAsync(
        GetManagerDepartureDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var detail = await _repository.GetDetailAsync(query.DepartureId, cancellationToken);
        if (detail is null)
        {
            throw new NotFoundAppException("DEPARTURE_NOT_FOUND", "Không tìm thấy đợt khởi hành.");
        }
        return detail;
    }
}
