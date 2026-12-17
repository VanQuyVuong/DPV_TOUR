namespace DPV_BACKEND.Contracts.Users.Requests;

public sealed record UpdateCustomerProfileRequest(
    string FullName,
    string? Phone);
