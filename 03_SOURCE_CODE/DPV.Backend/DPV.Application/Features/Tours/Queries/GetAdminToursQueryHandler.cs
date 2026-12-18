using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Tours.DTOs;

namespace DPV.Application.Features.Tours.Queries;

public sealed record GetAdminToursQuery(string? Search, string? Status, int Page = 1, int PageSize = 20);

public sealed class GetAdminToursQueryHandler(ITourRepository repository)
{
    public async Task<PagedResult<PublicTourDto>> HandleAsync(
        GetAdminToursQuery query, CancellationToken cancellationToken = default)
    {
        var page = await repository.GetAdminToursAsync(
            query.Search?.Trim(), query.Status?.Trim().ToUpperInvariant(),
            Math.Max(1, query.Page), Math.Clamp(query.PageSize, 1, 100), cancellationToken);
        return new PagedResult<PublicTourDto>(
            page.Items.Select(GetPublicToursQueryHandler.Map).ToArray(),
            page.TotalCount, page.Page, page.PageSize);
    }
}
