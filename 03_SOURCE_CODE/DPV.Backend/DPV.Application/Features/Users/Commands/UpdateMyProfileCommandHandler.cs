using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;

namespace DPV.Application.Features.Users.Commands;

public sealed record UpdateMyProfileCommand(
    string FullName,
    DateTime? DateOfBirthUtc,
    string? Gender,
    string? Phone,
    string? Address,
    string? Nationality);

public sealed class UpdateMyProfileCommandHandler
{
    private readonly ICurrentUserService _currentUser;
    private readonly ICustomerProfileRepository _customerRepository;

    public UpdateMyProfileCommandHandler(
        ICurrentUserService currentUser,
        ICustomerProfileRepository customerRepository)
    {
        _currentUser = currentUser;
        _customerRepository = customerRepository;
    }

    public async Task<CustomerProfileDto> HandleAsync(
        UpdateMyProfileCommand command,
        CancellationToken cancellationToken)
    {
        var accountId = _currentUser.AccountId
            ?? throw new UnauthorizedAppException("UNAUTHORIZED", "Phiên đăng nhập không hợp lệ.");

        if (string.IsNullOrWhiteSpace(command.FullName))
        {
            throw new ValidationAppException(
                new Dictionary<string, string[]> { ["fullName"] = ["Họ tên là bắt buộc."] },
                "Họ tên không được để trống.");
        }

        var updated = await _customerRepository.UpsertByAccountIdAsync(
            accountId,
            command.FullName,
            command.DateOfBirthUtc,
            command.Gender,
            command.Phone,
            command.Address,
            command.Nationality,
            cancellationToken);

        return new CustomerProfileDto(
            updated.Id,
            updated.AccountId,
            updated.CustomerCode,
            updated.FullName,
            updated.DateOfBirthUtc,
            updated.Gender,
            updated.Phone,
            updated.Address,
            updated.Nationality,
            updated.CreatedAtUtc);
    }
}
