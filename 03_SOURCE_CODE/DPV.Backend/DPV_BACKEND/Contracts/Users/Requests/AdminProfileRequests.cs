namespace DPV_BACKEND.Contracts.Users.Requests;

/// <summary>
/// Safe self-update contract for ADM-04 (PATCH /api/v1/admin/profile/me).
/// Passing null/omitting a string property leaves it unchanged; passing empty string "" clears nullable contact fields.
/// Never accepts role, status, username, email, or accountId.
/// </summary>
public sealed record UpdateAdminSelfProfileRequest(
    string? PhoneNumber = null,
    string? FullName = null,
    DateTime? BirthDateUtc = null,
    bool ClearBirthDate = false,
    string? Gender = null,
    string? Address = null,
    string? Note = null);
