namespace DPV_BACKEND.Contracts.Tours.Responses;

public sealed record TourReviewSummaryResponse(
    string TourId,
    string Code,
    string Name,
    string DepartmentId,
    string DepartmentName,
    string TourTypeName,
    int Days,
    int Nights,
    decimal AdultPrice,
    string CreatedByName,
    DateTime CreatedAtUtc,
    string Status,
    int ActiveDepartureCount);

public sealed record PagedDepartmentToursResponse(
    IReadOnlyList<TourReviewSummaryResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record TourPlaceDetailResponse(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record TourDepartureBriefResponse(
    string DepartureId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    decimal AdultPrice,
    string Status,
    IReadOnlyList<string>? GuideNames = null,
    IReadOnlyList<TourItineraryItemResponse>? Itinerary = null);

public sealed record TourItineraryItemResponse(
    int Day,
    string Title,
    string? Content,
    string? PlaceName,
    string? StartTime,
    string? EndTime);

public sealed record TourReviewHistoryItemResponse(
    string AuditLogId,
    string Action,
    string? ActorName,
    string? PreviousStatus,
    string? NewStatus,
    string? Reason,
    DateTime OccurredAtUtc);

public sealed record TourLastReviewResponse(
    string? ReviewerName,
    DateTime? ReviewedAtUtc,
    string? RejectionReason);

public sealed record TourImageResponse(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record TourReviewDetailResponse(
    string TourId,
    string Code,
    string Name,
    string? ShortDescription,
    string? Description,
    int Days,
    int Nights,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    int MinGuests,
    int? MaxGuests,
    string DepartmentId,
    string DepartmentName,
    string TourTypeId,
    string TourTypeName,
    string Status,
    string CreatedByStaffId,
    string CreatedByName,
    DateTime CreatedAtUtc,
    TourLastReviewResponse LastReview,
    IReadOnlyList<TourPlaceDetailResponse> Places,
    IReadOnlyList<TourDepartureBriefResponse> DeparturesSummary,
    IReadOnlyList<TourReviewHistoryItemResponse> ReviewHistory,
    IReadOnlyList<string> AllowedActions,
    string? CoverImageUrl = null,
    IReadOnlyList<TourImageResponse>? Images = null,
    string? DepartmentHeadName = null);

public sealed record TourReviewActionResponse(
    string TourId,
    string Code,
    string PreviousStatus,
    string Status,
    string ReviewerName,
    DateTime ReviewedAtUtc,
    string? Reason,
    string AuditLogId,
    string Message);
