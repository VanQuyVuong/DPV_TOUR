namespace DPV.Application.Features.Guides.DTOs;

public sealed record GuideStaffProfileSummaryDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string Status);

public sealed record GuideScheduleQueryCriteria(
    string StaffProfileId,
    IReadOnlyList<string> AllowedDepartureStatuses,
    string? GuideRole,
    string? Search,
    DateTime? FromDateUtc,
    DateTime? ToDateUtc,
    int Page,
    int PageSize);

public sealed record GuideAssignedDepartureItemDto(
    string DepartureId,
    string DepartureCode,
    string TourId,
    string TourCode,
    string TourName,
    string? TourTypeName,
    string? DepartmentName,
    int DurationDays,
    int DurationNights,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string DepartureStatus,
    int MaxCapacity,
    int BookedCount,
    string AssignmentId,
    string GuideRole,
    string AssignmentStatus,
    DateTime AssignedAtUtc,
    string? AssignmentNote);

public sealed record GuideMyDeparturesResultDto(
    bool HasStaffProfile,
    GuideStaffProfileSummaryDto? GuideProfile,
    DPV.Application.Common.Models.PagedResult<GuideAssignedDepartureItemDto> Departures);

public sealed record GuideMyAssignmentDto(
    string AssignmentId,
    string GuideRole,
    string AssignmentStatus,
    DateTime AssignedAtUtc,
    string? Note);

public sealed record GuideCoGuideDto(
    string StaffCode,
    string FullName,
    string GuideRole,
    string? PhoneNumber);

public sealed record GuideDepartmentContactDto(
    string RoleLabel,
    string FullName,
    string? PhoneNumber);

public sealed record GuideItineraryItemDto(
    string ItineraryId,
    int DayNumber,
    int Order,
    string Title,
    string? Content,
    string? StartTime,
    string? EndTime,
    string? PlaceName,
    string? PlaceAddress,
    string? ProvinceName);

public sealed record GuideTourPlaceDto(
    int Order,
    string PlaceName,
    string? ProvinceName,
    string? Note);

public sealed record GuideOperationalNoteDto(
    string NoteId,
    string AuthorName,
    string? ItineraryId,
    string Content,
    DateTime UpdatedAtUtc);

public sealed record GuideDepartureDetailDto(
    string DepartureId,
    string DepartureCode,
    string DepartureStatus,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedCount,
    string TourId,
    string TourCode,
    string TourName,
    string? TourTypeName,
    string? ShortDescription,
    string? Description,
    int DurationDays,
    int DurationNights,
    string? DepartmentName,
    GuideMyAssignmentDto MyAssignment,
    IReadOnlyList<GuideCoGuideDto> CoGuides,
    IReadOnlyList<GuideDepartmentContactDto> DepartmentContacts,
    IReadOnlyList<GuideItineraryItemDto> Itinerary,
    IReadOnlyList<GuideTourPlaceDto> TourPlaces,
    IReadOnlyList<GuideOperationalNoteDto> OperationalNotes);

public sealed record GuideDepartureDetailLookupResult(
    bool DepartureExists,
    bool IsAssigned,
    GuideDepartureDetailDto? Detail);

public sealed record GuidePassengerQueryCriteria(
    string DepartureId,
    string StaffProfileId,
    string? Search,
    string? PassengerType,
    int Page,
    int PageSize);

public sealed record GuideDeparturePassengersHeaderDto(
    string DepartureId,
    string DepartureCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalConfirmedBookings,
    int TotalPassengers);

public sealed record GuidePassengerItemDto(
    string PassengerId,
    string BookingCode,
    string FullName,
    string PassengerType,
    string? Gender,
    string? Nationality,
    bool IsContactPerson,
    string? ContactPhone,
    string? MaskedDocumentNumber,
    string? SpecialNote);

public sealed record GuideDeparturePassengersDto(
    GuideDeparturePassengersHeaderDto Departure,
    DPV.Application.Common.Models.PagedResult<GuidePassengerItemDto> Passengers);

public sealed record GuideDeparturePassengersLookupResult(
    bool DepartureExists,
    bool IsAssigned,
    GuideDeparturePassengersDto? Result);
