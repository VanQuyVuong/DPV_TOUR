using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using DPV.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace DPV_BACKEND.Extensions;

public sealed class ActiveRoleRequirement : IAuthorizationRequirement
{
    public string RequiredRoleCode { get; }

    public ActiveRoleRequirement(string requiredRoleCode)
    {
        RequiredRoleCode = requiredRoleCode ?? throw new ArgumentNullException(nameof(requiredRoleCode));
    }
}

/// <summary>
/// Enforces real server-side authorization by verifying BOTH the validated JWT role claim
/// AND live account active status (HOAT_DONG) + active TAI_KHOAN_VAI_TRO role assignment in MongoDB.
/// Prevents URL tampering or stale JWT access to other roles' protected endpoints.
/// </summary>
public sealed class ActiveRoleAuthorizationHandler : AuthorizationHandler<ActiveRoleRequirement>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IDateTimeProvider _dateTimeProvider;

    public ActiveRoleAuthorizationHandler(
        IAccountRepository accountRepository,
        IRoleRepository roleRepository,
        IDateTimeProvider dateTimeProvider)
    {
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _roleRepository = roleRepository ?? throw new ArgumentNullException(nameof(roleRepository));
        _dateTimeProvider = dateTimeProvider ?? throw new ArgumentNullException(nameof(dateTimeProvider));
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ActiveRoleRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        if (!context.User.IsInRole(requirement.RequiredRoleCode))
        {
            return;
        }

        var accountId = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(accountId))
        {
            return;
        }

        var account = await _accountRepository.GetByIdAsync(accountId);
        if (account is null || !account.IsActive())
        {
            return;
        }

        var activeRoles = await _roleRepository.GetActiveRoleCodesByAccountIdAsync(
            account.Id,
            _dateTimeProvider.UtcNow);

        if (activeRoles.Contains(requirement.RequiredRoleCode, StringComparer.Ordinal))
        {
            context.Succeed(requirement);
        }
    }
}
