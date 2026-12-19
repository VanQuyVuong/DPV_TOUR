using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Tours.DTOs;
using DPV.Application.Features.Tours.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetManagerToursQuery(
    string? Status,
    string? DepartmentId,
    string? TourTypeId,
    string? Search,
    int Page = ManagerTourValidators.DefaultPage,
    int PageSize = ManagerTourValidators.DefaultPageSize);

public sealed class GetManagerToursQueryHandler
{
    private readonly IManagerTourRepository _repository;

    public GetManagerToursQueryHandler(IManagerTourRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<PagedResult<ManagerTourSummaryDto>> HandleAsync(
        GetManagerToursQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var (page, pageSize) = ManagerTourValidators.NormalizePagination(query.Page, query.PageSize);
        var normalizedStatus = string.IsNullOrWhiteSpace(query.Status)
            ? null
            : query.Status.Trim().ToUpperInvariant();

        if (normalizedStatus is not null && !ManagerRules.IsValidTourStatus(normalizedStatus))
        {
            throw new BadRequestAppException("INVALID_TOUR_STATUS", "Trạng thái tour không hợp lệ.");
        }

        return _repository.GetPagedAsync(
            new ManagerTourQueryCriteria(
                Status: normalizedStatus,
                DepartmentId: NormalizeOptional(query.DepartmentId),
                TourTypeId: NormalizeOptional(query.TourTypeId),
                Search: NormalizeOptional(query.Search),
                Page: page,
                PageSize: pageSize),
            cancellationToken);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed record GetManagerTourDetailQuery(string TourId);

public sealed class GetManagerTourDetailQueryHandler
{
    private readonly IManagerTourRepository _repository;

    public GetManagerTourDetailQueryHandler(IManagerTourRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<ManagerTourDetailDto> HandleAsync(
        GetManagerTourDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var detail = await _repository.GetDetailAsync(query.TourId, cancellationToken);
        if (detail is null)
        {
            throw new NotFoundAppException("TOUR_NOT_FOUND", "Không tìm thấy sản phẩm tour.");
        }
        return detail;
    }
}
