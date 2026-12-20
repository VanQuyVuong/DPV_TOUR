using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;

namespace DPV.Application.Features.Users.Queries;

public sealed record GetMyProfileQuery;

public sealed class GetMyProfileQueryHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;

    public GetMyProfileQueryHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
    }

    public async Task<CustomerProfileDto> HandleAsync(GetMyProfileQuery query, CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        var profile = await _customerRepository.EnsureByAccountIdAsync(
            accountId,
            "Khách hàng DPV",
            cancellationToken);

        return new CustomerProfileDto(
            profile.Id,
            profile.AccountId,
            profile.CustomerCode,
            profile.FullName,
            profile.DateOfBirthUtc,
            profile.Gender,
            profile.Phone,
            profile.Address,
            profile.Nationality,
            profile.CreatedAtUtc);
    }
}
