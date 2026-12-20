using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Common.Models;
using DPV.Application.Features.Guides.DTOs;
using DPV.Application.Features.Guides.Validators;
using DPV.Domain.Common;

namespace DPV.Application.Features.Guides.Queries;

public sealed record GetGuideDeparturePassengersQuery(
    string DepartureId,
    string? Search = null,
    string? PassengerType = null,
    int Page = GuideQueryValidators.DefaultPassengersPage,
    int PageSize = GuideQueryValidators.DefaultPassengersPageSize);

public sealed class GetGuideDeparturePassengersQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IGuideScheduleRepository _guideScheduleRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetGuideDeparturePassengersQueryHandler(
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

    public async Task<GuideDeparturePassengersDto> HandleAsync(
        GetGuideDeparturePassengersQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var (departureId, search, passengerType) = GuideQueryValidators.ValidatePassengersQuery(
            query.DepartureId,
            query.Search,
            query.PassengerType,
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
            throw new ForbiddenAppException(
                "GUIDE_DEPARTURE_ACCESS_DENIED",
                "Tài khoản HDV chưa liên kết hồ sơ nhân sự nên không có quyền xem danh sách hành khách.");
        }

        var criteria = new GuidePassengerQueryCriteria(
            DepartureId: departureId,
            StaffProfileId: guideProfile.StaffProfileId,
            Search: search,
            PassengerType: passengerType,
            Page: query.Page,
            PageSize: query.PageSize);

        var lookup = await _guideScheduleRepository.GetAssignedDeparturePassengersAsync(
            criteria,
            cancellationToken);

        if (!lookup.DepartureExists)
        {
            throw new NotFoundAppException(
                "DEPARTURE_NOT_FOUND",
                "Không tìm thấy đợt khởi hành.");
        }

        if (!lookup.IsAssigned || lookup.Result is null)
        {
            throw new ForbiddenAppException(
                "GUIDE_DEPARTURE_ACCESS_DENIED",
                "Bạn không được phân công dẫn đợt khởi hành này.");
        }

        var sanitizedItems = lookup.Result.Passengers.Items
            .Select(item => item with
            {
                ContactPhone = item.IsContactPerson ? item.ContactPhone : null,
                MaskedDocumentNumber = GuideScheduleRules.MaskDocumentNumber(item.MaskedDocumentNumber)
            })
            .ToList();

        return new GuideDeparturePassengersDto(
            Departure: lookup.Result.Departure,
            Passengers: new PagedResult<GuidePassengerItemDto>(
                Items: sanitizedItems,
                TotalCount: lookup.Result.Passengers.TotalCount,
                Page: lookup.Result.Passengers.Page,
                PageSize: lookup.Result.Passengers.PageSize));
    }
}
