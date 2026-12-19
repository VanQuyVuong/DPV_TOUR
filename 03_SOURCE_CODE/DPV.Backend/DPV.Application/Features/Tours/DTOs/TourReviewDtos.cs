namespace DPV.Application.Features.Tours.DTOs;

public sealed record DepartmentTourQueryCriteria(
    IReadOnlyList<string> DepartmentIds,
    IReadOnlyList<string> AllowedStatuses,
    string? Search,
    int Page,
    int PageSize,
    bool SortOldestFirst);

public sealed record TourReviewSummaryDto(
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

public sealed record TourPlaceDetailDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record TourDepartureBriefDto(
    string DepartureId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    decimal AdultPrice,
    string Status,
    IReadOnlyList<string>? GuideNames = null,
    IReadOnlyList<TourItineraryItemDto>? Itinerary = null);

public sealed record TourItineraryItemDto(
    int Day,
    string Title,
    string? Content,
    string? PlaceName,
    string? StartTime,
    string? EndTime);

public sealed record TourReviewHistoryItemDto(
    string AuditLogId,
    string Action,
    string? ActorName,
    string? PreviousStatus,
    string? NewStatus,
    string? Reason,
    DateTime OccurredAtUtc);

public sealed record TourLastReviewDto(
    string? ReviewerName,
    DateTime? ReviewedAtUtc,
    string? RejectionReason);

public sealed record TourReviewDetailDto(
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
    TourLastReviewDto LastReview,
    IReadOnlyList<TourPlaceDetailDto> Places,
    IReadOnlyList<TourDepartureBriefDto> DeparturesSummary,
    IReadOnlyList<TourReviewHistoryItemDto> ReviewHistory,
    IReadOnlyList<string> AllowedActions,
    string? CoverImageUrl = null,
    IReadOnlyList<TourImageDto>? Images = null,
    string? DepartmentHeadName = null);

public sealed record TourReviewActionTargetDto(
    string TourId,
    string Code,
    string Name,
    string DepartmentId,
    string Status,
    string CreatedByStaffId);

public sealed record TourReviewActionResultDto(
    string TourId,
    string Code,
    string PreviousStatus,
    string Status,
    string ReviewerName,
    DateTime ReviewedAtUtc,
    string? Reason,
    string AuditLogId,
    string Message);
