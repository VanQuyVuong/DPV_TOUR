namespace DPV_DESKTOP.Models.Api;

// ============================================================================
// MANAGER (QUAN_LY_TONG) CONTRACTS (MGR-01..MGR-03: /api/v1/manager/* & /api/v1/media/tours)
// ============================================================================

public sealed record UploadedTourMediaApiResponse(
    string Url,
    string FileName,
    string ContentType,
    long SizeBytes);

public sealed record ManagerLookupOptionApiDto(
    string Id,
    string Code,
    string Name,
    string? Extra)
{
    public string DisplayLabel => string.IsNullOrWhiteSpace(Code) ? Name : $"{Code} — {Name}";
}

public sealed record ManagerStaffLookupApiDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    IReadOnlyList<string> Roles)
{
    public string DisplayLabel => $"{StaffCode} — {FullName}";
}

public sealed record ManagerPlaceLookupApiDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName)
{
    public string DisplayLabel => string.IsNullOrWhiteSpace(ProvinceName) ? PlaceName : $"{PlaceName} ({ProvinceName})";
}

public sealed record ManagerLookupsApiResponse(
    IReadOnlyList<ManagerLookupOptionApiDto> Departments,
    IReadOnlyList<ManagerLookupOptionApiDto> TourTypes,
    IReadOnlyList<ManagerPlaceLookupApiDto> Places,
    IReadOnlyList<ManagerStaffLookupApiDto> DepartmentHeadCandidates,
    IReadOnlyList<ManagerStaffLookupApiDto> GuideCandidates);

// ===== Dashboard =====

public sealed record ManagerDashboardApiResponse(
    long TotalDepartments,
    long ActiveDepartments,
    IReadOnlyDictionary<string, long> TourCountsByStatus,
    long TotalTours,
    long UpcomingDepartureCount,
    long SeatsBooked,
    long SeatsCapacity,
    IReadOnlyList<ManagerTourSummaryApiDto> RecentTours,
    IReadOnlyList<ManagerDepartureSummaryApiDto> UpcomingDepartures,
    string? StaffFullName,
    bool HasStaffProfile)
{
    public string SeatsDisplay => $"{SeatsBooked}/{SeatsCapacity}";
}

// ===== MGR-01: Departments & Assignments =====

public sealed record ManagerDepartmentSummaryApiDto(
    string DepartmentId,
    string Code,
    string Name,
    string? Description,
    string? DomainArea,
    string Status,
    DateTime CreatedAtUtc,
    long TourCount,
    long ActiveStaffCount,
    string? LeaderName)
{
    public string StatusDisplay => Status == "HOAT_DONG" ? "Hoạt động" : Status == "NGUNG_HOAT_DONG" ? "Ngừng hoạt động" : Status;
    public string LeaderDisplay => string.IsNullOrWhiteSpace(LeaderName) ? "Chưa phân công" : LeaderName;
    public string DomainAreaDisplay => string.IsNullOrWhiteSpace(DomainArea) ? "—" : DomainArea;
    public string CreatedAtDisplay => CreatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record PagedManagerDepartmentsApiResponse(
    IReadOnlyList<ManagerDepartmentSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record ManagerDepartmentAssignmentApiDto(
    string AssignmentId,
    string StaffProfileId,
    string StaffCode,
    string StaffName,
    string Position,
    DateTime StartDateUtc,
    DateTime? EndDateUtc,
    string Status,
    string? Note)
{
    public string StartDateDisplay => StartDateUtc.ToLocalTime().ToString("dd/MM/yyyy");
    public string EndDateDisplay => EndDateUtc.HasValue ? EndDateUtc.Value.ToLocalTime().ToString("dd/MM/yyyy") : "Hiện tại";
    public bool IsActive => string.Equals(Status, "DANG_PHAN_CONG", StringComparison.OrdinalIgnoreCase);
}

public sealed record ManagerDepartmentDetailApiResponse(
    string DepartmentId,
    string Code,
    string Name,
    string? Description,
    string? DomainArea,
    string Status,
    DateTime CreatedAtUtc,
    long TourCount,
    IReadOnlyList<ManagerDepartmentAssignmentApiDto> Assignments);

public sealed record CreateManagerDepartmentApiRequest(
    string Code,
    string Name,
    string? Description,
    string? DomainArea);

public sealed record UpdateManagerDepartmentApiRequest(
    string Name,
    string? Description,
    string? DomainArea);

public sealed record UpdateManagerDepartmentStatusApiRequest(string Status);

public sealed record AssignDepartmentStaffApiRequest(
    string StaffProfileId,
    string Position,
    string? Note);

// ===== MGR-02: Tours =====

public sealed record ManagerTourPlaceApiDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record ManagerTourPlaceApiRequest(
    string PlaceId,
    int Order,
    string? Note);

public sealed record ManagerTourImageApiDto(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record ManagerTourImageApiRequest(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record ManagerTourSummaryApiDto(
    string TourId,
    string Code,
    string Name,
    string DepartmentId,
    string DepartmentName,
    string TourTypeId,
    string TourTypeName,
    int Days,
    int Nights,
    decimal AdultPrice,
    string Status,
    string CreatedByName,
    DateTime CreatedAtUtc,
    long DepartureCount,
    string? CoverImageUrl)
{
    public string DurationDisplay => $"{Days}N{Nights}Đ";
    public string AdultPriceDisplay => $"{AdultPrice:N0} đ";
    public string CreatedAtDisplay => CreatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record PagedManagerToursApiResponse(
    IReadOnlyList<ManagerTourSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record ManagerTourDepartureBriefApiDto(
    string DepartureId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    decimal AdultPrice,
    string Status)
{
    public string DateRangeDisplay => $"{StartDateUtc.ToLocalTime():dd/MM/yyyy} → {EndDateUtc.ToLocalTime():dd/MM/yyyy}";
    public string CapacityDisplay => $"{BookedSeats}/{MaxCapacity}";
}

public sealed record ManagerTourHistoryItemApiDto(
    string AuditLogId,
    string Action,
    string? ActorName,
    string? PreviousStatus,
    string? NewStatus,
    string? Reason,
    DateTime OccurredAtUtc)
{
    public string OccurredAtDisplay => OccurredAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record ManagerTourDetailApiResponse(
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
    string? ReviewerName,
    DateTime? ReviewedAtUtc,
    string? RejectionReason,
    IReadOnlyList<ManagerTourPlaceApiDto> Places,
    IReadOnlyList<ManagerTourDepartureBriefApiDto> Departures,
    IReadOnlyList<ManagerTourHistoryItemApiDto> History,
    IReadOnlyList<string> AllowedActions,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageApiDto> Images)
{
    public string DurationDisplay => $"{Days} ngày {Nights} đêm";
    public string AdultPriceDisplay => $"{AdultPrice:N0} đ";
    public bool CanEdit => AllowedActions?.Contains("EDIT", StringComparer.OrdinalIgnoreCase) == true;
    public bool CanSubmit => AllowedActions?.Contains("SUBMIT_FOR_REVIEW", StringComparer.OrdinalIgnoreCase) == true;
    public bool CanReturnToDraft => AllowedActions?.Contains("RETURN_TO_DRAFT", StringComparer.OrdinalIgnoreCase) == true;
    public bool CanPublish => AllowedActions?.Contains("PUBLISH", StringComparer.OrdinalIgnoreCase) == true;
    public bool CanDiscontinue => AllowedActions?.Contains("DISCONTINUE", StringComparer.OrdinalIgnoreCase) == true;
}

public sealed record CreateManagerTourApiRequest(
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
    string TourTypeId,
    string DepartmentId,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageApiRequest>? Images,
    IReadOnlyList<ManagerTourPlaceApiRequest>? Places);

public sealed record UpdateManagerTourApiRequest(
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
    string TourTypeId,
    string DepartmentId,
    string? CoverImageUrl,
    IReadOnlyList<ManagerTourImageApiRequest>? Images,
    IReadOnlyList<ManagerTourPlaceApiRequest>? Places);

public sealed record ManagerTourActionApiResponse(
    string TourId,
    string Code,
    string PreviousStatus,
    string Status,
    DateTime OccurredAtUtc,
    string Message);

// ===== MGR-03: Departures, Itineraries & Guide Assignments =====

public sealed record ManagerDepartureSummaryApiDto(
    string DepartureId,
    string Code,
    string TourId,
    string TourCode,
    string TourName,
    string DepartmentId,
    string DepartmentName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    int AvailableSeats,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    DateTime CreatedAtUtc,
    long ActiveGuideCount)
{
    public string DateRangeDisplay => $"{StartDateUtc.ToLocalTime():dd/MM/yyyy} → {EndDateUtc.ToLocalTime():dd/MM/yyyy}";
    public string SeatsDisplay => $"{BookedSeats}/{MaxCapacity} (còn {AvailableSeats})";
    public string AdultPriceDisplay => $"{AdultPrice:N0} đ";
}

public sealed record PagedManagerDeparturesApiResponse(
    IReadOnlyList<ManagerDepartureSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record ManagerDepartureItineraryItemApiDto(
    string ItineraryId,
    int DayNumber,
    string Title,
    string? Content,
    string? PlaceId,
    string? PlaceName,
    string? StartTime,
    string? EndTime,
    int Order)
{
    public string DayOrderDisplay => $"Ngày {DayNumber} • #{Order}";
    public string TimeWindowDisplay =>
        !string.IsNullOrWhiteSpace(StartTime) || !string.IsNullOrWhiteSpace(EndTime)
            ? $"{StartTime ?? "--:--"} - {EndTime ?? "--:--"}"
            : "Theo lịch trình";
}

public sealed record ManagerItineraryItemApiRequest(
    int DayNumber,
    string Title,
    string? Content,
    string? PlaceId,
    string? StartTime,
    string? EndTime,
    int Order);

public sealed record SaveDepartureItineraryApiRequest(
    IReadOnlyList<ManagerItineraryItemApiRequest> Items);

public sealed record ManagerDepartureGuideAssignmentApiDto(
    string AssignmentId,
    string StaffProfileId,
    string StaffCode,
    string StaffName,
    string Role,
    DateTime AssignedAtUtc,
    string Status,
    string? Note)
{
    public string AssignedAtDisplay => AssignedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    public bool IsActive => !string.Equals(Status, "DA_HUY", StringComparison.OrdinalIgnoreCase);
}

public sealed record ManagerDepartureDetailApiResponse(
    string DepartureId,
    string Code,
    string TourId,
    string TourCode,
    string TourName,
    string DepartmentId,
    string DepartmentName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    int BookedSeats,
    int AvailableSeats,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string Status,
    DateTime CreatedAtUtc,
    IReadOnlyList<ManagerDepartureItineraryItemApiDto> Itinerary,
    IReadOnlyList<ManagerDepartureGuideAssignmentApiDto> GuideAssignments,
    IReadOnlyList<string> AllowedTransitions,
    bool CanEdit)
{
    public string DateRangeDisplay => $"{StartDateUtc.ToLocalTime():dd/MM/yyyy} → {EndDateUtc.ToLocalTime():dd/MM/yyyy}";
    public string SeatsDisplay => $"{BookedSeats}/{MaxCapacity} (còn {AvailableSeats})";
    public string AdultPriceDisplay => $"{AdultPrice:N0} đ";
}

public sealed record CreateManagerDepartureApiRequest(
    string TourId,
    string Code,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice,
    string? Status);

public sealed record UpdateManagerDepartureApiRequest(
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int MaxCapacity,
    decimal AdultPrice,
    decimal? ChildPrice,
    decimal? InfantPrice);

public sealed record UpdateManagerDepartureStatusApiRequest(string Status);

public sealed record AssignDepartureGuideApiRequest(
    string StaffProfileId,
    string Role,
    string? Note);
