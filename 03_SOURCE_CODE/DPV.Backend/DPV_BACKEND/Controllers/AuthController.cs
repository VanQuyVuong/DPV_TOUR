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
    private readonly RequestRegisterOtpCommandHandler _requestRegisterOtpHandler;
    private readonly VerifyRegisterOtpCommandHandler _verifyRegisterOtpHandler;
    private readonly ResendRegisterOtpCommandHandler _resendRegisterOtpHandler;
    private readonly LoginCommandHandler _loginHandler;
    private readonly GetCurrentUserQueryHandler _currentUserHandler;

    public AuthController(
        RequestRegisterOtpCommandHandler requestRegisterOtpHandler,
        VerifyRegisterOtpCommandHandler verifyRegisterOtpHandler,
        ResendRegisterOtpCommandHandler resendRegisterOtpHandler,
        LoginCommandHandler loginHandler,
        GetCurrentUserQueryHandler currentUserHandler)
    {
        _requestRegisterOtpHandler = requestRegisterOtpHandler;
        _verifyRegisterOtpHandler = verifyRegisterOtpHandler;
        _resendRegisterOtpHandler = resendRegisterOtpHandler;
        _loginHandler = loginHandler;
        _currentUserHandler = currentUserHandler;
    }

    [HttpPost("register/request-otp")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RequestRegisterOtpResponse), StatusCodes.Status202Accepted)]
    public async Task<ActionResult<RequestRegisterOtpResponse>> RequestRegisterOtp(
        [FromBody] RequestRegisterOtpRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _requestRegisterOtpHandler.HandleAsync(
            new RequestRegisterOtpCommand(request.Username, request.Email, request.Password),
            cancellationToken);

        var response = new RequestRegisterOtpResponse(
            Email: result.Email,
            OtpExpiresInSeconds: result.OtpExpiresInSeconds,
            ResendAfterSeconds: result.ResendAfterSeconds,
            RegistrationExpiresAtUtc: result.RegistrationExpiresAtUtc,
            Message: result.Message);

        return StatusCode(StatusCodes.Status202Accepted, response);
    }

    [HttpPost("register/verify-otp")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(VerifyRegisterOtpResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<VerifyRegisterOtpResponse>> VerifyRegisterOtp(
        [FromBody] VerifyRegisterOtpRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _verifyRegisterOtpHandler.HandleAsync(
            new VerifyRegisterOtpCommand(request.Email, request.Otp),
            cancellationToken);

        var response = new VerifyRegisterOtpResponse(
            AccountId: result.AccountId,
            Username: result.Username,
            Email: result.Email,
            Roles: result.Roles,
            Status: result.Status,
            EmailVerified: result.EmailVerified,
            Message: result.Message);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPost("register/resend-otp")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResendRegisterOtpResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResendRegisterOtpResponse>> ResendRegisterOtp(
        [FromBody] ResendRegisterOtpRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _resendRegisterOtpHandler.HandleAsync(
            new ResendRegisterOtpCommand(request.Email),
            cancellationToken);

        var response = new ResendRegisterOtpResponse(
            Email: result.Email,
            OtpExpiresInSeconds: result.OtpExpiresInSeconds,
            ResendAfterSeconds: result.ResendAfterSeconds,
            RemainingResends: result.RemainingResends,
            Message: result.Message);

        return Ok(response);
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
