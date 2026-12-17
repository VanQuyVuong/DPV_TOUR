using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;

namespace DPV.Application.Features.Users.Queries;

public sealed record GetMyProfileQuery;

public sealed class GetMyProfileQueryHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public GetMyProfileQueryHandler(
        ICurrentUserService currentUserService,
        ICustomerProfileRepository customerProfileRepository)
    {
        _currentUserService = currentUserService;
        _customerProfileRepository = customerProfileRepository;
    }

    public async Task<CustomerProfileDto> HandleAsync(
        GetMyProfileQuery query,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Vui lòng đăng nhập để xem hồ sơ cá nhân.");
        }

        var profile = await _customerProfileRepository.GetByAccountIdAsync(
            _currentUserService.AccountId,
            cancellationToken);

        if (profile is null)
        {
            throw new NotFoundAppException("PROFILE_NOT_FOUND", "Không tìm thấy hồ sơ khách hàng.");
        }

        return new CustomerProfileDto(
            Id: profile.Id,
            AccountId: profile.AccountId,
            Email: _currentUserService.Email,
            FullName: profile.FullName,
            Phone: profile.Phone);
    }
}
