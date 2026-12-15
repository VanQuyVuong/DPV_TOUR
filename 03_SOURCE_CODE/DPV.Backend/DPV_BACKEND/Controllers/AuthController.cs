using DPV.Application.Features.Identity.Commands;
using DPV.Application.Features.Identity.Queries;
using DPV_BACKEND.Contracts.Identity.Requests;
using DPV_BACKEND.Contracts.Identity.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DPV_BACKEND.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly RegisterCommandHandler _registerHandler;
    private readonly LoginCommandHandler _loginHandler;
    private readonly GetCurrentUserQueryHandler _currentUserHandler;

    public AuthController(
        RegisterCommandHandler registerHandler,
        LoginCommandHandler loginHandler,
        GetCurrentUserQueryHandler currentUserHandler)
    {
        _registerHandler = registerHandler;
        _loginHandler = loginHandler;
        _currentUserHandler = currentUserHandler;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registerHandler.HandleAsync(
            new RegisterCommand(request.Username, request.Email, request.Password),
            cancellationToken);

        var response = new RegisterResponse(
            AccountId: result.AccountId,
            Username: result.Username,
            Email: result.Email,
            Roles: result.Roles,
            Status: result.Status,
            EmailVerified: result.EmailVerified);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _loginHandler.HandleAsync(
            new LoginCommand(request.Username, request.Password),
            cancellationToken);

        var response = new LoginResponse(
            AccessToken: result.AccessToken,
            TokenType: result.TokenType,
            ExpiresInSeconds: result.ExpiresInSeconds,
            User: new AuthenticatedUserResponse(
                AccountId: result.User.AccountId,
                Username: result.User.Username,
                Email: result.User.Email,
                Roles: result.User.Roles,
                Status: result.User.Status,
                EmailVerified: result.User.EmailVerified));

        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CurrentUserResponse>> Me(CancellationToken cancellationToken)
    {
        var result = await _currentUserHandler.HandleAsync(new GetCurrentUserQuery(), cancellationToken);

        var response = new CurrentUserResponse(
            AccountId: result.AccountId,
            Username: result.Username,
            Email: result.Email,
            Roles: result.Roles,
            Status: result.Status,
            EmailVerified: result.EmailVerified,
            LastLoginAtUtc: result.LastLoginAtUtc);

        return Ok(response);
    }
}
