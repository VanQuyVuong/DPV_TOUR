using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Validators;

namespace DPV.Application.Features.Users.Queries;

public sealed record GetAccountsQuery(
    string? Search = null,
    string? RoleCode = null,
    string? Status = null,
    int Page = AdminAccountValidators.DefaultPage,
    int PageSize = AdminAccountValidators.DefaultPageSize);

public sealed class GetAccountsQueryHandler
{
    private readonly IAdminAccountRepository _adminAccountRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetAccountsQueryHandler(
        IAdminAccountRepository adminAccountRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _adminAccountRepository = adminAccountRepository ?? throw new ArgumentNullException(nameof(adminAccountRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public Task<PagedResult<AdminAccountSummaryDto>> HandleAsync(
        GetAccountsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (search, roleCode, status) = AdminAccountValidators.ValidateListQuery(
            query.Search,
            query.RoleCode,
            query.Status,
            query.Page,
            query.PageSize);

        var criteria = new AdminAccountQueryCriteria(
            Search: search,
            RoleCode: roleCode,
            Status: status,
            Page: query.Page,
            PageSize: query.PageSize,
            UtcNow: _dateTimeProvider.UtcNow);

        return _adminAccountRepository.GetPagedAccountsAsync(criteria, cancellationToken);
    }
}
