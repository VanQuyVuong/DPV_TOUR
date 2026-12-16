namespace DPV_BACKEND.Contracts.Identity.Requests;

public sealed record RequestRegisterOtpRequest(
    string Username,
    string Email,
    string Password);

public sealed record VerifyRegisterOtpRequest(
    string Email,
    string Otp);

public sealed record ResendRegisterOtpRequest(
    string Email);

public sealed record LoginRequest(
    string Username,
    string Password);
