using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Departments.DTOs;
using DPV.Application.Features.Departments.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Departments.Queries;

public sealed class GetManagerDashboardQueryHandler
{
    private readonly IManagerLookupRepository _lookupRepository;
    private readonly IManagerStaffResolver _staffResolver;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetManagerDashboardQueryHandler(
        IManagerLookupRepository lookupRepository,
        IManagerStaffResolver staffResolver,
        ICurrentUserService currentUserService,
        IDateTimeProvider dateTimeProvider)
    {
        _lookupRepository = lookupRepository ?? throw new ArgumentNullException(nameof(lookupRepository));
        _staffResolver = staffResolver ?? throw new ArgumentNullException(nameof(staffResolver));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<ManagerDashboardDto> HandleAsync(CancellationToken cancellationToken = default)
    {
        var dashboard = await _lookupRepository.GetDashboardAsync(_dateTimeProvider.UtcNow, cancellationToken);
        var accountId = _currentUserService.AccountId;
        var staff = !string.IsNullOrWhiteSpace(accountId)
            ? await _staffResolver.GetActiveStaffByAccountIdAsync(accountId, cancellationToken)
            : null;

        return dashboard with
        {
            StaffFullName = staff?.FullName,
            HasStaffProfile = staff is not null
        };
    }
}

public sealed class GetManagerLookupsQueryHandler
{
    private readonly IManagerLookupRepository _lookupRepository;

    public GetManagerLookupsQueryHandler(IManagerLookupRepository lookupRepository)
    {
        _lookupRepository = lookupRepository ?? throw new ArgumentNullException(nameof(lookupRepository));
    }

    public Task<ManagerLookupsDto> HandleAsync(CancellationToken cancellationToken = default) =>
        _lookupRepository.GetLookupsAsync(cancellationToken);
}

public sealed record GetManagerDepartmentsQuery(
    string? Search,
    string? Status,
    int Page = ManagerDepartmentValidators.DefaultPage,
    int PageSize = ManagerDepartmentValidators.DefaultPageSize);

public sealed class GetManagerDepartmentsQueryHandler
{
    private readonly IManagerDepartmentRepository _repository;

    public GetManagerDepartmentsQueryHandler(IManagerDepartmentRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Task<PagedResult<ManagerDepartmentSummaryDto>> HandleAsync(
        GetManagerDepartmentsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var (page, pageSize) = ManagerDepartmentValidators.NormalizePagination(query.Page, query.PageSize);
        var normalizedStatus = string.IsNullOrWhiteSpace(query.Status)
            ? null
            : query.Status.Trim().ToUpperInvariant();

        if (normalizedStatus is not null && !ManagerRules.IsValidDepartmentStatus(normalizedStatus))
        {
            throw new BadRequestAppException(
                "INVALID_DEPARTMENT_STATUS",
                "Trạng thái phòng ban không hợp lệ.");
        }

        return _repository.GetPagedAsync(
            new ManagerDepartmentQueryCriteria(
                Search: string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
                Status: normalizedStatus,
                Page: page,
                PageSize: pageSize),
            cancellationToken);
    }
}

public sealed record GetManagerDepartmentDetailQuery(string DepartmentId);

public sealed class GetManagerDepartmentDetailQueryHandler
{
    private readonly IManagerDepartmentRepository _repository;

    public GetManagerDepartmentDetailQueryHandler(IManagerDepartmentRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<ManagerDepartmentDetailDto> HandleAsync(
        GetManagerDepartmentDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var detail = await _repository.GetDetailAsync(query.DepartmentId, cancellationToken);
        if (detail is null)
        {
            throw new NotFoundAppException("DEPARTMENT_NOT_FOUND", "Không tìm thấy phòng ban.");
        }
        return detail;
    }
}
