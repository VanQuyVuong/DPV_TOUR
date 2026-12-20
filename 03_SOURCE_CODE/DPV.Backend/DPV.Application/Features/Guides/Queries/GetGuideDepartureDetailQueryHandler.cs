using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Guides.DTOs;
using DPV.Application.Features.Guides.Validators;

namespace DPV.Application.Features.Guides.Queries;

public sealed record GetGuideDepartureDetailQuery(string DepartureId);

public sealed class GetGuideDepartureDetailQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IGuideScheduleRepository _guideScheduleRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetGuideDepartureDetailQueryHandler(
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

    public async Task<GuideDepartureDetailDto> HandleAsync(
        GetGuideDepartureDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var departureId = GuideQueryValidators.ValidateDepartureId(query.DepartureId);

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
                "Tài khoản HDV chưa liên kết hồ sơ nhân sự nên không có quyền truy cập đợt khởi hành.");
        }

        var lookup = await _guideScheduleRepository.GetAssignedDepartureDetailAsync(
            departureId,
            guideProfile.StaffProfileId,
            cancellationToken);

        if (!lookup.DepartureExists)
        {
            throw new NotFoundAppException(
                "DEPARTURE_NOT_FOUND",
                "Không tìm thấy đợt khởi hành.");
        }

        if (!lookup.IsAssigned || lookup.Detail is null)
        {
            throw new ForbiddenAppException(
                "GUIDE_DEPARTURE_ACCESS_DENIED",
                "Bạn không được phân công dẫn đợt khởi hành này.");
        }

        return lookup.Detail;
    }
}
