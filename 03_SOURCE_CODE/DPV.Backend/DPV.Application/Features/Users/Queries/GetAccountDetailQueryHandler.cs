using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;
using DPV.Application.Features.Users.DTOs;
using DPV.Application.Features.Users.Validators;

namespace DPV.Application.Features.Users.Queries;

public sealed record GetAccountDetailQuery(string AccountId);

public sealed class GetAccountDetailQueryHandler
{
    private readonly IAdminAccountRepository _adminAccountRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public GetAccountDetailQueryHandler(
        IAdminAccountRepository adminAccountRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _adminAccountRepository = adminAccountRepository ?? throw new ArgumentNullException(nameof(adminAccountRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    public async Task<AdminAccountDetailDto> HandleAsync(
        GetAccountDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var accountId = AdminAccountValidators.ValidateAccountId(query.AccountId);
        var detail = await _adminAccountRepository.GetAccountDetailByIdAsync(
            accountId,
            _dateTimeProvider.UtcNow,
            cancellationToken);

        if (detail is null)
        {
            throw new NotFoundAppException("ACCOUNT_NOT_FOUND", "Không tìm thấy tài khoản.");
        }

        return detail;
    }
}
