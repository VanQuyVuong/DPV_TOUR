namespace DPV.Application.Features.Users.DTOs;

public sealed record CustomerProfileDto(
    string Id,
    string AccountId,
    string? Email,
    string FullName,
    string? Phone);
