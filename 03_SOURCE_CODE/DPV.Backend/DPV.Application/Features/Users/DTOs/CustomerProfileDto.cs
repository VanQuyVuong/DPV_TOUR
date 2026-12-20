namespace DPV.Application.Features.Users.DTOs;

public sealed record CustomerProfileDto(
    string Id,
    string AccountId,
    string CustomerCode,
    string FullName,
    DateTime? DateOfBirthUtc,
    string? Gender,
    string? Phone,
    string? Address,
    string? Nationality,
    DateTime CreatedAtUtc);
