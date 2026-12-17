namespace DPV_BACKEND.Contracts.Guides.Responses;

public sealed record GuideStaffProfileResponse(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string Status);

public sealed record GuideAssignedDepartureItemResponse(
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

public sealed record PagedGuideDeparturesResponse(
    bool HasStaffProfile,
    GuideStaffProfileResponse? GuideProfile,
    IReadOnlyList<GuideAssignedDepartureItemResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record GuideMyAssignmentResponse(
    string AssignmentId,
    string GuideRole,
    string AssignmentStatus,
    DateTime AssignedAtUtc,
    string? Note);

public sealed record GuideCoGuideResponse(
    string StaffCode,
    string FullName,
    string GuideRole,
    string? PhoneNumber);

public sealed record GuideDepartmentContactResponse(
    string RoleLabel,
    string FullName,
    string? PhoneNumber);

public sealed record GuideItineraryItemResponse(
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

public sealed record GuideTourPlaceResponse(
    int Order,
    string PlaceName,
    string? ProvinceName,
    string? Note);

public sealed record GuideOperationalNoteResponse(
    string NoteId,
    string AuthorName,
    string? ItineraryId,
    string Content,
    DateTime UpdatedAtUtc);

public sealed record GuideDepartureDetailResponse(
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
    GuideMyAssignmentResponse MyAssignment,
    IReadOnlyList<GuideCoGuideResponse> CoGuides,
    IReadOnlyList<GuideDepartmentContactResponse> DepartmentContacts,
    IReadOnlyList<GuideItineraryItemResponse> Itinerary,
    IReadOnlyList<GuideTourPlaceResponse> TourPlaces,
    IReadOnlyList<GuideOperationalNoteResponse> OperationalNotes);

public sealed record GuideDeparturePassengersHeaderResponse(
    string DepartureId,
    string DepartureCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalConfirmedBookings,
    int TotalPassengers);

public sealed record GuidePassengerItemResponse(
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

public sealed record PagedGuidePassengersResponse(
    GuideDeparturePassengersHeaderResponse Departure,
    IReadOnlyList<GuidePassengerItemResponse> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);
