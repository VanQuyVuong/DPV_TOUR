namespace DPV.Domain.Common;

/// <summary>
/// Pure domain constants and state-transition rules for TRUONG_BAN tour review (TB-01..TB-06)
/// matching official MongoDB Schema V2 enums.
/// </summary>
public static class TourReviewRules
{
    public const string TourTableName = "TOUR";
    public const string TourResourceType = "TOUR";
    public const string ActionApproveTour = "APPROVE_TOUR";
    public const string ActionRequestTourChanges = "REQUEST_TOUR_CHANGES";
    public const string ActionPublishTour = "PUBLISH_TOUR";
    public const string ActionDiscontinueTour = "DISCONTINUE_TOUR";

    public const string DepartmentLeaderPosition = "TRUONG_BAN";
    public const string AssignmentActiveStatus = "DANG_THAM_GIA";
    public const string StaffActiveStatus = "HOAT_DONG";
    public const string DepartmentActiveStatus = "HOAT_DONG";

    public const string TourDraftStatus = "NHAP";
    public const string TourPendingReviewStatus = "CHO_DUYET";
    public const string TourApprovedStatus = "DA_DUYET";
    public const string TourRejectedStatus = "TU_CHOI";
    public const string TourPublishedStatus = "CONG_KHAI";
    public const string TourDiscontinuedStatus = "NGUNG_BAN";

    public static readonly IReadOnlyList<string> AllTourStatuses =
    [
        TourDraftStatus,
        TourPendingReviewStatus,
        TourApprovedStatus,
        TourRejectedStatus,
        TourPublishedStatus,
        TourDiscontinuedStatus
    ];

    public static readonly IReadOnlyList<string> DepartmentVisibleTourStatuses =
    [
        TourPendingReviewStatus,
        TourApprovedStatus,
        TourRejectedStatus,
        TourPublishedStatus,
        TourDiscontinuedStatus
    ];

    public static readonly IReadOnlyList<string> AllDepartureStatuses =
    [
        "MOI_TAO",
        "MO_DANG_KY",
        "DA_DAY",
        "DONG_DANG_KY",
        "DA_KHOI_HANH",
        "DANG_DI",
        "DA_HOAN_THANH",
        "DA_HUY"
    ];

    public static readonly IReadOnlyList<string> ExcludedBookingStatusesFromTotals =
    [
        "DA_HUY",
        "HET_HAN"
    ];

    public static bool IsValidTourStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        AllTourStatuses.Contains(status, StringComparer.Ordinal);

    public static bool IsValidDepartureStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        AllDepartureStatuses.Contains(status, StringComparer.Ordinal);

    public static bool CanApprove(string? currentStatus) =>
        string.Equals(currentStatus, TourPendingReviewStatus, StringComparison.Ordinal);

    public static bool CanRequestChanges(string? currentStatus) =>
        string.Equals(currentStatus, TourPendingReviewStatus, StringComparison.Ordinal);

    public static bool CanPublish(string? currentStatus) =>
        string.Equals(currentStatus, TourApprovedStatus, StringComparison.Ordinal);

    public static bool CanDiscontinue(string? currentStatus) =>
        string.Equals(currentStatus, TourPublishedStatus, StringComparison.Ordinal) ||
        string.Equals(currentStatus, TourApprovedStatus, StringComparison.Ordinal);

    public static IReadOnlyList<string> GetAllowedReviewActions(string? currentStatus) =>
        CanApprove(currentStatus)
            ? ["APPROVE", "REQUEST_CHANGES"]
            : Array.Empty<string>();
}
