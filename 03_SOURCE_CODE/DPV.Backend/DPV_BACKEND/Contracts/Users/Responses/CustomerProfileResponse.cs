namespace DPV_BACKEND.Contracts.Users.Responses;

public sealed record CustomerProfileResponse(
    string Id,
    string AccountId,
    string? Email,
    string FullName,
    string? Phone);
