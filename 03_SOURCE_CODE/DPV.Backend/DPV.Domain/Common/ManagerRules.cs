namespace DPV.Domain.Common;

/// <summary>
/// Pure domain constants and state-transition rules for QUAN_LY_TONG (MGR-01..MGR-03)
/// strictly aligned with official MongoDB Schema V2, TRUONG_BAN (TourReviewRules),
/// and HDV (GuideScheduleRules).
/// </summary>
public static class ManagerRules
{
    public const string DepartmentResourceType = "BAN";
    public const string TourResourceType = "TOUR";
    public const string DepartureResourceType = "DOT_KHOI_HANH";

    public const string ActionCreateDepartment = "CREATE_DEPARTMENT";
    public const string ActionUpdateDepartment = "UPDATE_DEPARTMENT";
    public const string ActionUpdateDepartmentStatus = "UPDATE_DEPARTMENT_STATUS";
    public const string ActionAssignDepartmentStaff = "ASSIGN_DEPARTMENT_STAFF";
    public const string ActionEndDepartmentAssignment = "END_DEPARTMENT_ASSIGNMENT";

    public const string ActionCreateTour = "CREATE_TOUR";
    public const string ActionUpdateTour = "UPDATE_TOUR";
    public const string ActionSubmitTourForReview = "SUBMIT_TOUR_FOR_REVIEW";
    public const string ActionApproveTour = "APPROVE_TOUR";
    public const string ActionRejectTour = "REJECT_TOUR";
    public const string ActionPublishTour = "PUBLISH_TOUR";
    public const string ActionDiscontinueTour = "DISCONTINUE_TOUR";
    public const string ActionReturnTourToDraft = "RETURN_TOUR_TO_DRAFT";

    public const string ActionCreateDeparture = "CREATE_DEPARTURE";
    public const string ActionUpdateDeparture = "UPDATE_DEPARTURE";
    public const string ActionUpdateDepartureStatus = "UPDATE_DEPARTURE_STATUS";
    public const string ActionSaveDepartureItinerary = "SAVE_DEPARTURE_ITINERARY";
    public const string ActionAssignDepartureGuide = "ASSIGN_DEPARTURE_GUIDE";
    public const string ActionCancelDepartureGuide = "CANCEL_DEPARTURE_GUIDE";

    public const string DepartmentStatusActive = "HOAT_DONG";
    public const string DepartmentStatusInactive = "NGUNG_HOAT_DONG";

    public static readonly IReadOnlyList<string> OfficialDepartmentStatuses =
    [
        DepartmentStatusActive,
        DepartmentStatusInactive
    ];

    public const string DepartmentPositionLeader = "TRUONG_BAN";
    public const string DepartmentPositionGuide = "HDV";

    public static readonly IReadOnlyList<string> OfficialDepartmentPositions =
    [
        DepartmentPositionLeader,
        DepartmentPositionGuide
    ];

    public const string DepartmentAssignmentActive = "DANG_THAM_GIA";
    public const string DepartmentAssignmentEnded = "DA_KET_THUC";

    public const string StaffStatusActive = "HOAT_DONG";

    public const string TourStatusDraft = "NHAP";
    public const string TourStatusPendingReview = "CHO_DUYET";
    public const string TourStatusApproved = "DA_DUYET";
    public const string TourStatusRejected = "TU_CHOI";
    public const string TourStatusPublished = "CONG_KHAI";
    public const string TourStatusDiscontinued = "NGUNG_BAN";

    public static readonly IReadOnlyList<string> OfficialTourStatuses =
    [
        TourStatusDraft,
        TourStatusPendingReview,
        TourStatusApproved,
        TourStatusRejected,
        TourStatusPublished,
        TourStatusDiscontinued
    ];

    public static readonly IReadOnlyList<string> OfficialImagePlacements =
    [
        "GALLERY",
        "GIOI_THIEU",
        "DIEM_DEN",
        "LICH_TRINH"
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

    public static readonly IReadOnlyList<string> OfficialGuideRoles =
    [
        "HDV_CHINH",
        "HDV_PHU",
        "HDV"
    ];

    public const string GuideAssignmentAssigned = "DA_PHAN_CONG";
    public const string GuideAssignmentConfirmed = "DA_XAC_NHAN";
    public const string GuideAssignmentParticipating = "DANG_THAM_GIA";
    public const string GuideAssignmentCancelled = "DA_HUY";
    public const string GuideAssignmentRejected = "TU_CHOI";

    public static readonly IReadOnlyList<string> ActiveGuideAssignmentStatuses =
    [
        GuideAssignmentAssigned,
        GuideAssignmentConfirmed,
        GuideAssignmentParticipating
    ];

    private static readonly IReadOnlyDictionary<string, string[]> AllowedDepartureTransitions =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            [DepartureStatusCreated] = [DepartureStatusOpen, DepartureStatusCancelled],
            [DepartureStatusOpen] = [DepartureStatusFull, DepartureStatusClosed, DepartureStatusDeparted, DepartureStatusCancelled],
            [DepartureStatusFull] = [DepartureStatusOpen, DepartureStatusClosed, DepartureStatusDeparted, DepartureStatusCancelled],
            [DepartureStatusClosed] = [DepartureStatusOpen, DepartureStatusDeparted, DepartureStatusCancelled],
            [DepartureStatusDeparted] = [DepartureStatusInProgress, DepartureStatusCompleted],
            [DepartureStatusInProgress] = [DepartureStatusCompleted],
            [DepartureStatusCompleted] = [],
            [DepartureStatusCancelled] = []
        };

    public static bool IsValidDepartmentStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        OfficialDepartmentStatuses.Contains(status, StringComparer.Ordinal);

    public static bool IsValidDepartmentPosition(string? position) =>
        !string.IsNullOrWhiteSpace(position) &&
        OfficialDepartmentPositions.Contains(position, StringComparer.Ordinal);

    public static bool IsValidTourStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        OfficialTourStatuses.Contains(status, StringComparer.Ordinal);

    public static bool IsValidImagePlacement(string? placement) =>
        !string.IsNullOrWhiteSpace(placement) &&
        OfficialImagePlacements.Contains(placement, StringComparer.Ordinal);

    public static bool IsValidDepartureStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        OfficialDepartureStatuses.Contains(status, StringComparer.Ordinal);

    public static bool IsValidGuideRole(string? guideRole) =>
        !string.IsNullOrWhiteSpace(guideRole) &&
        OfficialGuideRoles.Contains(guideRole, StringComparer.Ordinal);

    public static bool CanEditTourContent(string? currentStatus) =>
        !string.Equals(currentStatus, TourStatusPendingReview, StringComparison.Ordinal);

    public static bool CanSubmitTourForReview(string? currentStatus) =>
        string.Equals(currentStatus, TourStatusDraft, StringComparison.Ordinal) ||
        string.Equals(currentStatus, TourStatusRejected, StringComparison.Ordinal);

    public static bool CanApproveTour(string? currentStatus) =>
        string.Equals(currentStatus, TourStatusPendingReview, StringComparison.Ordinal);

    public static bool CanRejectTour(string? currentStatus) =>
        string.Equals(currentStatus, TourStatusPendingReview, StringComparison.Ordinal);

    public static bool CanPublishTour(string? currentStatus) =>
        string.Equals(currentStatus, TourStatusApproved, StringComparison.Ordinal);

    public static bool CanDiscontinueTour(string? currentStatus) =>
        string.Equals(currentStatus, TourStatusPublished, StringComparison.Ordinal);

    public static bool CanReturnTourToDraft(string? currentStatus) =>
        string.Equals(currentStatus, TourStatusRejected, StringComparison.Ordinal);

    public static IReadOnlyList<string> GetAllowedTourActions(string? currentStatus)
    {
        var actions = new List<string>();
        if (CanEditTourContent(currentStatus))
        {
            actions.Add("EDIT");
        }
        if (CanSubmitTourForReview(currentStatus))
        {
            actions.Add("SUBMIT_FOR_REVIEW");
        }
        if (CanApproveTour(currentStatus))
        {
            actions.Add("APPROVE");
        }
        if (CanRejectTour(currentStatus))
        {
            actions.Add("REJECT");
        }
        if (CanReturnTourToDraft(currentStatus))
        {
            actions.Add("RETURN_TO_DRAFT");
        }
        if (CanPublishTour(currentStatus))
        {
            actions.Add("PUBLISH");
        }
        if (CanDiscontinueTour(currentStatus))
        {
            actions.Add("DISCONTINUE");
        }
        return actions;
    }

    public static IReadOnlyList<string> GetAllowedDepartureTransitions(string? currentStatus)
    {
        if (string.IsNullOrWhiteSpace(currentStatus))
        {
            return Array.Empty<string>();
        }

        return AllowedDepartureTransitions.TryGetValue(currentStatus, out var targets)
            ? targets
            : Array.Empty<string>();
    }

    public static bool CanTransitionDepartureStatus(string? currentStatus, string? targetStatus)
    {
        if (string.IsNullOrWhiteSpace(currentStatus) || string.IsNullOrWhiteSpace(targetStatus))
        {
            return false;
        }

        return GetAllowedDepartureTransitions(currentStatus)
            .Contains(targetStatus, StringComparer.Ordinal);
    }

    public static bool CanEditDeparture(string? currentStatus) =>
        currentStatus is DepartureStatusCreated
            or DepartureStatusOpen
            or DepartureStatusFull
            or DepartureStatusClosed;
}
