namespace DPV_BACKEND.Contracts.Users.Requests;

public sealed record UpdateAccountStatusRequest(
    string Status,
    string? Reason = null);
