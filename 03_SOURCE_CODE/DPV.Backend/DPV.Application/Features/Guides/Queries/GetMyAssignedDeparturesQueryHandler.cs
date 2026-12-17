using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Guides.DTOs;
using DPV.Application.Features.Guides.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Guides.Queries;

public sealed record GetMyAssignedDeparturesQuery(
    string? Scope = GuideScheduleRules.ScopeActiveUpcoming,
    string? DepartureStatus = null,
    string? GuideRole = null,
    string? Search = null,
    DateTime? FromDateUtc = null,
    DateTime? ToDateUtc = null,
    int Page = GuideQueryValidators.DefaultSchedulePage,
    int PageSize = GuideQueryValidators.DefaultSchedulePageSize);

public sealed class GetMyAssignedDeparturesQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IGuideScheduleRepository _guideScheduleRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetMyAssignedDeparturesQueryHandler(
        ICurrentUserService currentUserService,
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IGuideScheduleRepository guideScheduleRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _guideScheduleRepository = guideScheduleRepository ?? throw new ArgumentNullException(nameof(guideScheduleRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<GuideMyDeparturesResultDto> HandleAsync(
        GetMyAssignedDeparturesQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (scope, departureStatus, guideRole, search, fromDateUtc, toDateUtc) =
            GuideQueryValidators.ValidateScheduleQuery(
                query.Scope,
                query.DepartureStatus,
                query.GuideRole,
                query.Search,
                query.FromDateUtc,
                query.ToDateUtc,
                query.Page,
                query.PageSize);

        var guideProfile = await GuideCallerContextResolver.ResolveGuideProfileOrNullAsync(
            _currentUserService,
            _accountRepository,
            _roleRepository,
            _guideScheduleRepository,
            _dateTimeProvider,
            cancellationToken);

        if (guideProfile is null)
        {
            return new GuideMyDeparturesResultDto(
                HasStaffProfile: false,
                GuideProfile: null,
                Departures: new PagedResult<GuideAssignedDepartureItemDto>(
                    Items: Array.Empty<GuideAssignedDepartureItemDto>(),
                    TotalCount: 0,
                    Page: query.Page,
                    PageSize: query.PageSize));
        }

        var allowedStatuses = GuideScheduleRules.ResolveAllowedDepartureStatuses(scope, departureStatus);
        if (allowedStatuses.Count == 0)
        {
            return new GuideMyDeparturesResultDto(
                HasStaffProfile: true,
                GuideProfile: guideProfile,
                Departures: new PagedResult<GuideAssignedDepartureItemDto>(
                    Items: Array.Empty<GuideAssignedDepartureItemDto>(),
                    TotalCount: 0,
                    Page: query.Page,
                    PageSize: query.PageSize));
        }

        var criteria = new GuideScheduleQueryCriteria(
            StaffProfileId: guideProfile.StaffProfileId,
            AllowedDepartureStatuses: allowedStatuses,
            GuideRole: guideRole,
            Search: search,
            FromDateUtc: fromDateUtc,
            ToDateUtc: toDateUtc,
            Page: query.Page,
            PageSize: query.PageSize);

        var departures = await _guideScheduleRepository.GetAssignedDeparturesAsync(criteria, cancellationToken);

        return new GuideMyDeparturesResultDto(
            HasStaffProfile: true,
            GuideProfile: guideProfile,
            Departures: departures);
    }
}
