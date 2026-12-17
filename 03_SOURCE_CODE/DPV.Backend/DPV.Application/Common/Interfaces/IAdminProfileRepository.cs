using DPV.Application.Features.Users.DTOs;

namespace DPV.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction for ADM-04 admin self-profile lookup, safe self-update,
/// and internal privileged role summary counts.
/// </summary>
public interface IAdminProfileRepository
{
    Task<AdminSelfProfileDto?> GetAdminSelfProfileAsync(
        string accountId,
        DateTime utcNow,
        CancellationToken cancellationToken = default);

    Task UpdateAccountContactAsync(
        string accountId,
        string? phoneNumber,
        DateTime updatedAtUtc,
        CancellationToken cancellationToken = default);

    Task UpdateLinkedStaffProfileAsync(
        string staffProfileId,
        string fullName,
        DateTime? birthDateUtc,
        string? gender,
        string? phoneNumber,
        string? address,
        string? note,
        CancellationToken cancellationToken = default);
}
