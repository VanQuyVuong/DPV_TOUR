using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;

namespace DPV.Application.Features.Users.Commands;

public sealed record UpdateMyProfileCommand(string FullName, string? Phone);

public sealed class UpdateMyProfileCommandHandler
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ICustomerProfileRepository _customerProfileRepository;

    public UpdateMyProfileCommandHandler(
        ICurrentUserService currentUserService,
        ICustomerProfileRepository customerProfileRepository)
    {
        _currentUserService = currentUserService;
        _customerProfileRepository = customerProfileRepository;
    }

    public async Task<CustomerProfileDto> HandleAsync(
        UpdateMyProfileCommand command,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.AccountId))
        {
            throw new UnauthorizedAppException("UNAUTHORIZED", "Vui lòng đăng nhập để cập nhật hồ sơ cá nhân.");
        }

        var errors = new Dictionary<string, string[]>();
        var fullName = command.FullName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(fullName))
        {
            errors["fullName"] = ["Họ và tên không được để trống."];
        }
        else if (fullName.Length > 150)
        {
            errors["fullName"] = ["Họ và tên tối đa 150 ký tự."];
        }

        var phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim();
        if (phone is not null && phone.Length > 20)
        {
            errors["phone"] = ["Số điện thoại tối đa 20 ký tự."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationAppException(errors);
        }

        var updated = await _customerProfileRepository.UpsertByAccountIdAsync(
            _currentUserService.AccountId,
            fullName,
            phone,
            cancellationToken);

        return new CustomerProfileDto(
            Id: updated.Id,
            AccountId: updated.AccountId,
            Email: _currentUserService.Email,
            FullName: updated.FullName,
            Phone: updated.Phone);
    }
}
