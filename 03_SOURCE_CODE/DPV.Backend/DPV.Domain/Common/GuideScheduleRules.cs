namespace DPV.Domain.Common;

/// <summary>
/// Pure domain constants and filtering/privacy rules for HDV (Guide) operations
/// aligned with Schema V2 (DOT_KHOI_HANH, PHAN_CONG_HDV, BOOKING, HANH_KHACH).
/// </summary>
public static class GuideScheduleRules
{
    public const string ScopeActiveUpcoming = "ACTIVE_UPCOMING";
    public const string ScopeCompleted = "COMPLETED";
    public const string ScopeAll = "ALL";

    public static readonly IReadOnlyList<string> AllowedScopes =
    [
        ScopeActiveUpcoming,
        ScopeCompleted,
        ScopeAll
    ];

    public const string GuideRoleMain = "HDV_CHINH";
    public const string GuideRoleAssistant = "HDV_PHU";
    public const string GuideRoleDefault = "HDV";

    public static readonly IReadOnlyList<string> OfficialGuideRoles =
    [
        GuideRoleDefault,
        GuideRoleMain,
        GuideRoleAssistant
    ];

    public const string AssignmentStatusAssigned = "DA_PHAN_CONG";
    public const string AssignmentStatusConfirmed = "DA_XAC_NHAN";
    public const string AssignmentStatusParticipating = "DANG_THAM_GIA";
    public const string AssignmentStatusCancelled = "DA_HUY";
    public const string AssignmentStatusRejected = "TU_CHOI";

    public static readonly IReadOnlyList<string> ActiveAssignmentStatuses =
    [
        AssignmentStatusAssigned,
        AssignmentStatusConfirmed,
        AssignmentStatusParticipating
    ];

    public static readonly IReadOnlyList<string> InactiveAssignmentStatuses =
    [
        AssignmentStatusCancelled,
        AssignmentStatusRejected
    ];

    public const string DepartureStatusCreated = "MOI_TAO";
    public const string DepartureStatusOpen = "MO_DANG_KY";
    public const string DepartureStatusFull = "DA_DAY";
    public const string DepartureStatusClosed = "DONG_DANG_KY";
    public const string DepartureStatusDeparted = "DA_KHOI_HANH";
    public const string DepartureStatusInProgress = "DANG_DI";
    public const string DepartureStatusCompleted = "DA_HOAN_THANH";
    public const string DepartureStatusCancelled = "DA_HUY";

    public static readonly IReadOnlyList<string> OfficialDepartureStatuses =
    [
        DepartureStatusCreated,
        DepartureStatusOpen,
        DepartureStatusFull,
        DepartureStatusClosed,
        DepartureStatusDeparted,
        DepartureStatusInProgress,
        DepartureStatusCompleted,
        DepartureStatusCancelled
    ];

    public static readonly IReadOnlyList<string> ActiveUpcomingDepartureStatuses =
    [
        DepartureStatusOpen,
        DepartureStatusFull,
        DepartureStatusClosed,
        DepartureStatusDeparted,
        DepartureStatusInProgress
    ];

    public static readonly IReadOnlyList<string> CompletedDepartureStatuses =
    [
        DepartureStatusCompleted
    ];

    public static readonly IReadOnlyList<string> VisibleAllDepartureStatuses =
    [
        DepartureStatusOpen,
        DepartureStatusFull,
        DepartureStatusClosed,
        DepartureStatusDeparted,
        DepartureStatusInProgress,
        DepartureStatusCompleted
    ];

    public const string BookingStatusConfirmed = "DA_XAC_NHAN";
    public const string BookingStatusPaid = "DA_THANH_TOAN";
    public const string BookingStatusCompleted = "HOAN_THANH";

    public static readonly IReadOnlyList<string> EligibleManifestBookingStatuses =
    [
        BookingStatusConfirmed,
        BookingStatusPaid,
        BookingStatusCompleted
    ];

    public const string ActiveDepartmentMemberStatus = "DANG_THAM_GIA";
    public const string DepartmentLeaderPosition = "TRUONG_BAN";

    public static bool IsValidScope(string? scope) =>
        !string.IsNullOrWhiteSpace(scope) &&
        AllowedScopes.Contains(scope.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static bool IsValidGuideRole(string? guideRole) =>
        !string.IsNullOrWhiteSpace(guideRole) &&
        OfficialGuideRoles.Contains(guideRole.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static bool IsOfficialDepartureStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        OfficialDepartureStatuses.Contains(status.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static bool IsActiveAssignmentStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        ActiveAssignmentStatuses.Contains(status.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static bool IsVisibleDepartureStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        VisibleAllDepartureStatuses.Contains(status.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static bool IsEligibleManifestBookingStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        EligibleManifestBookingStatuses.Contains(status.Trim().ToUpperInvariant(), StringComparer.Ordinal);

    public static IReadOnlyList<string> ResolveAllowedDepartureStatuses(
        string scope,
        string? specificStatus = null)
    {
        var normalizedScope = string.IsNullOrWhiteSpace(scope)
            ? ScopeActiveUpcoming
            : scope.Trim().ToUpperInvariant();

        var scopeStatuses = normalizedScope switch
        {
            ScopeCompleted => CompletedDepartureStatuses,
            ScopeAll => VisibleAllDepartureStatuses,
            _ => ActiveUpcomingDepartureStatuses
        };

        if (string.IsNullOrWhiteSpace(specificStatus))
        {
            return scopeStatuses;
        }

        var normalizedStatus = specificStatus.Trim().ToUpperInvariant();
        return scopeStatuses.Contains(normalizedStatus, StringComparer.Ordinal)
            ? [normalizedStatus]
            : [];
    }

    /// <summary>
    /// Masks sensitive passenger identification numbers on the server (e.g. "079095001234" -> "****1234").
    /// Never returns plaintext document identifiers.
    /// </summary>
    public static string? MaskDocumentNumber(string? rawDocumentNumber)
    {
        if (string.IsNullOrWhiteSpace(rawDocumentNumber))
        {
            return null;
        }

        var trimmed = rawDocumentNumber.Trim();
        if (trimmed.Length <= 4)
        {
            return "****";
        }

        return $"****{trimmed[^4..]}";
    }
}
