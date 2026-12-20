namespace DPV_BACKEND.Contracts.Departments.Responses;

public sealed record DepartmentMonthlyStatResponse(
    int Year,
    int Month,
    string Label,
    long BookingCount,
    long GuestCount,
    decimal Revenue);

public sealed record DepartmentTopTourStatResponse(
    string TourId,
    string TourCode,
    string TourName,
    long BookingCount,
    long GuestCount,
    decimal Revenue);

public sealed record DepartmentHeadAnalyticsResponse(
    decimal TotalRevenue,
    long TotalBookings,
    long TotalGuests,
    IReadOnlyList<DepartmentMonthlyStatResponse> MonthlyStats,
    IReadOnlyList<DepartmentTopTourStatResponse> TopTours);

public sealed record DepartmentDeparturePassengerItemResponse(
    string PassengerId,
    string FullName,
    string PassengerType,
    string? Gender,
    DateTime? BirthDateUtc,
    string? DocumentNumber,
    string? Phone,
    string? Email,
    bool IsContact,
    string? Note,
    decimal TicketPrice);

public sealed record DepartmentDepartureBookingItemResponse(
    string BookingId,
    string BookingCode,
    DateTime BookedAtUtc,
    string Status,
    string PaymentStatus,
    int AdultCount,
    int ChildCount,
    int InfantCount,
    int TotalGuests,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    decimal TotalAmount,
    string? Note,
    IReadOnlyList<DepartmentDeparturePassengerItemResponse> Passengers);

public sealed record DepartmentDeparturePassengersDetailResponse(
    string DepartureId,
    string Code,
    string TourId,
    string TourCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int Capacity,
    int BookedSeats,
    int AvailableSeats,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    IReadOnlyList<string> GuideNames,
    int TotalAdults,
    int TotalChildren,
    int TotalInfants,
    int TotalGuests,
    long TotalBookings,
    decimal TotalRevenue,
    IReadOnlyList<DepartmentDepartureBookingItemResponse> Bookings);

public sealed record DepartmentTeamAssignmentItemResponse(
    string DepartureId,
    string DepartureCode,
    string TourId,
    string TourCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string DepartureStatus,
    string GuideRole,
    string AssignmentStatus,
    int BookedSeats,
    int Capacity);

public sealed record DepartmentTeamMemberResponse(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string DepartmentId,
    string DepartmentName,
    string PositionInDepartment,
    string? Phone,
    string? Email,
    string AvailabilityStatus,
    IReadOnlyList<DepartmentTeamAssignmentItemResponse> ScheduledDepartures);

public sealed record DepartmentLookupOptionResponse(
    string Id,
    string Code,
    string Name);

public sealed record DepartmentGuideCandidateResponse(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string? DepartmentName);

public sealed record DepartmentHeadLookupsResponse(
    IReadOnlyList<AssignedDepartmentResponse> Departments,
    IReadOnlyList<DepartmentLookupOptionResponse> TourTypes,
    IReadOnlyList<DepartmentGuideCandidateResponse> Guides);

public sealed record DepartmentProposalResponse(
    string ProposalType,
    string TourId,
    string TourCode,
    string TourName,
    string TourStatus,
    string? DepartureId,
    string? DepartureCode,
    string? DepartureStatus,
    string? ProposedGuideName,
    string AuditLogId,
    string Message);
