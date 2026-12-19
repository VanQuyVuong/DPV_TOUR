namespace DPV_DESKTOP.Models.Api;

public sealed record ApiErrorContract(
    string? Type,
    string? Title,
    int Status,
    string? Code,
    string? TraceId,
    Dictionary<string, string[]>? Errors = null,
    DateTime? LockedUntilUtc = null,
    int? RetryAfterSeconds = null);

public sealed class DesktopApiException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }
    public string? TraceId { get; }
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }
    public DateTime? LockedUntilUtc { get; }
    public int? RetryAfterSeconds { get; }

    public DesktopApiException(
        int statusCode,
        string errorCode,
        string message,
        string? traceId = null,
        IReadOnlyDictionary<string, string[]>? validationErrors = null,
        DateTime? lockedUntilUtc = null,
        int? retryAfterSeconds = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        TraceId = traceId;
        ValidationErrors = validationErrors;
        LockedUntilUtc = lockedUntilUtc;
        RetryAfterSeconds = retryAfterSeconds;
    }

    public string ToUserMessage()
    {
        if (ValidationErrors is { Count: > 0 })
        {
            var details = string.Join(" ", ValidationErrors.Values.SelectMany(v => v));
            if (!string.IsNullOrWhiteSpace(details))
            {
                return $"{Message} {details}".Trim();
            }
        }

        if (LockedUntilUtc.HasValue)
        {
            return $"{Message} (Khóa đến {LockedUntilUtc.Value.ToLocalTime():HH:mm dd/MM/yyyy}).";
        }

        return Message;
    }
}

public sealed record DesktopSessionState(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthenticatedUserApiDto User,
    string SelectedRoleCode,
    string ApiBaseUrl);

// ============================================================================
// AUTH CONTRACTS (/api/v1/auth/*, /api/v1/workspaces/*)
// ============================================================================

public sealed record LoginApiRequest(string Username, string Password);

public sealed record AuthenticatedUserApiDto(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified);

public sealed record LoginApiResponse(
    string AccessToken,
    string TokenType,
    int ExpiresInSeconds,
    AuthenticatedUserApiDto User);

public sealed record CurrentUserApiResponse(
    string AccountId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles,
    string Status,
    bool EmailVerified,
    DateTime? LastLoginAtUtc);

public sealed record RoleWorkspaceAccessApiResponse(
    string RoleCode,
    string RoleDisplayName,
    string AccountId,
    string Username,
    IReadOnlyList<string> ActiveRoles);

// ============================================================================
// ADMIN CONTRACTS (ADM-01..ADM-05: /api/v1/admin/*)
// ============================================================================

public sealed record AdminAccountSummaryApiDto(
    string AccountId,
    string Username,
    string Email,
    string Status,
    bool EmailVerified,
    string? PhoneNumber,
    IReadOnlyList<string> Roles,
    bool IsTemporarilyLocked,
    DateTime? LockedUntilUtc,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc)
{
    public string RolesDisplay => Roles is { Count: > 0 } ? string.Join(", ", Roles) : "—";
    public string StatusDisplay => Status == "HOAT_DONG" ? "Hoạt động" : Status == "DA_KHOA" ? "Đã khóa" : Status;
    public string StatusTone => Status == "HOAT_DONG" ? "SUCCESS" : "ERROR";
    public string LastLoginDisplay => LastLoginAtUtc.HasValue ? LastLoginAtUtc.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm") : "Chưa đăng nhập";
    public string CreatedAtDisplay => CreatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record PagedAccountsApiResponse(
    IReadOnlyList<AdminAccountSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record AdminAccountRoleApiDto(
    string RoleCode,
    string RoleName,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc);

public sealed record LinkedStaffProfileApiDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string? PhoneNumber,
    string Status,
    DateTime? JoinedAtUtc);

public sealed record LinkedCustomerProfileApiDto(
    string CustomerProfileId,
    string CustomerCode,
    string FullName,
    string? PhoneNumber,
    string? Nationality,
    DateTime CreatedAtUtc);

public sealed record AdminAccountDetailApiResponse(
    string AccountId,
    string Username,
    string Email,
    string Status,
    bool EmailVerified,
    string? PhoneNumber,
    int FailedLoginCount,
    bool IsTemporarilyLocked,
    DateTime? LockedUntilUtc,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    IReadOnlyList<AdminAccountRoleApiDto> ActiveRoles,
    LinkedStaffProfileApiDto? StaffProfile,
    LinkedCustomerProfileApiDto? CustomerProfile);

public sealed record UpdateAccountStatusApiRequest(string Status, string? Reason);

public sealed record UpdateAccountStatusApiResponse(
    string AccountId,
    string Username,
    string PreviousStatus,
    string Status,
    int FailedLoginCount,
    DateTime? LockedUntilUtc,
    DateTime UpdatedAtUtc,
    string AuditLogId,
    string Message);

public sealed record AdminPermissionItemApiDto(
    string PermissionId,
    string Code,
    string Name,
    string? Group,
    string? Description);

public sealed record AdminRoleCatalogItemApiDto(
    string RoleId,
    string RoleCode,
    string RoleName,
    string? Description,
    long ActiveAccountCount,
    long TotalAssignedCount,
    IReadOnlyList<AdminPermissionItemApiDto> Permissions);

public sealed record AdminRoleCatalogApiResponse(IReadOnlyList<AdminRoleCatalogItemApiDto> Items);

public sealed record AccountActiveRoleItemApiDto(
    string AssignmentId,
    string RoleId,
    string RoleCode,
    string RoleName,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc,
    string? AssignedByAccountId,
    string? AssignedByUsername,
    string? Reason)
{
    public string AssignedAtDisplay => AssignedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record AccountRoleHistoryItemApiDto(
    string HistoryId,
    string RoleId,
    string RoleCode,
    string RoleName,
    string Action,
    DateTime? StartedAtUtc,
    DateTime? EndedAtUtc,
    string? PerformedByAccountId,
    string? PerformedByUsername,
    string? Reason,
    DateTime CreatedAtUtc)
{
    public string CreatedAtDisplay => CreatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record AccountRoleAssignmentsApiResponse(
    string AccountId,
    string Username,
    string Email,
    string Status,
    IReadOnlyList<AccountActiveRoleItemApiDto> ActiveRoles,
    IReadOnlyList<AccountRoleHistoryItemApiDto> RoleHistory);

public sealed record AssignAccountRoleApiRequest(string RoleCode, string? Reason = null, DateTime? EndsAtUtc = null);

public sealed record AssignAccountRoleApiResponse(
    string AssignmentId,
    string AccountId,
    string Username,
    string RoleCode,
    string RoleName,
    bool Reactivated,
    DateTime AssignedAtUtc,
    DateTime? EndsAtUtc,
    string RoleHistoryId,
    string AuditLogId,
    IReadOnlyList<string> ActiveRoles,
    string Message);

public sealed record RevokeAccountRoleApiRequest(string? Reason = null);

public sealed record RevokeAccountRoleApiResponse(
    string AccountId,
    string Username,
    string RevokedRoleCode,
    string RevokedRoleName,
    DateTime RevokedAtUtc,
    string RoleHistoryId,
    string AuditLogId,
    IReadOnlyList<string> RemainingActiveRoles,
    string Message);

public sealed record AdminAuditLogSummaryApiDto(
    string AuditLogId,
    string? ActorAccountId,
    string? ActorUsername,
    string? ActorEmail,
    string Action,
    string? TableName,
    string? RecordId,
    string? ResourceType,
    string? ResourceId,
    string? Result,
    string? IpAddress,
    string? CorrelationId,
    DateTime CreatedAtUtc,
    bool HasChanges)
{
    public string CreatedAtDisplay => CreatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
    public string ActorDisplay => !string.IsNullOrWhiteSpace(ActorUsername) ? ActorUsername : (ActorAccountId ?? "Hệ thống");
    public string ResourceDisplay => !string.IsNullOrWhiteSpace(TableName) ? TableName : (ResourceType ?? "—");
}

public sealed record PagedAuditLogsApiResponse(
    IReadOnlyList<AdminAuditLogSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record AdminAuditLogDetailApiResponse(
    string AuditLogId,
    string? ActorAccountId,
    string? ActorUsername,
    string? ActorEmail,
    string Action,
    string? TableName,
    string? RecordId,
    string? ResourceType,
    string? ResourceId,
    string? Result,
    string? IpAddress,
    string? CorrelationId,
    DateTime CreatedAtUtc,
    Dictionary<string, string?>? OldData,
    Dictionary<string, string?>? NewData);

public sealed record AdminSelfAccountApiDto(
    string AccountId,
    string Username,
    string Email,
    string Status,
    bool EmailVerified,
    string? PhoneNumber,
    int FailedLoginCount,
    DateTime? LastLoginAtUtc,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);

public sealed record AdminStaffProfileDetailApiDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    DateTime? BirthDateUtc,
    string? Gender,
    string? PhoneNumber,
    string? Address,
    DateTime? JoinedAtUtc,
    string Status,
    string? Note);

public sealed record InternalRoleCountApiDto(
    string RoleCode,
    string RoleName,
    long ActiveAccountCount);

public sealed record PrivilegedProvisioningPolicyApiDto(
    IReadOnlyList<string> PublicSignupAllowedRoles,
    string PrivilegedBootstrapMethod,
    bool WebPrivilegedCreationEnabled,
    string BootstrapCommandHint,
    long ActiveAdminCount,
    IReadOnlyList<InternalRoleCountApiDto> InternalRoleCounts);

public sealed record AdminSelfProfileApiResponse(
    AdminSelfAccountApiDto Account,
    IReadOnlyList<AdminAccountRoleApiDto> ActiveRoles,
    AdminStaffProfileDetailApiDto? StaffProfile,
    PrivilegedProvisioningPolicyApiDto PrivilegedPolicy);

public sealed record UpdateAdminSelfProfileApiRequest(
    string? PhoneNumber = null,
    string? FullName = null,
    DateTime? BirthDateUtc = null,
    bool ClearBirthDate = false,
    string? Gender = null,
    string? Address = null,
    string? Note = null);

public sealed record UpdateAdminSelfProfileApiResponse(
    AdminSelfProfileApiResponse Profile,
    string AuditLogId,
    string Message);

public sealed record AdminDashboardRoleBreakdownApiDto(
    string RoleCode,
    string RoleName,
    long ActiveAccountCount,
    long TotalAssignedCount);

public sealed record AdminDashboardAccountMetricsApiDto(
    long Total,
    long Active,
    long Locked,
    long TemporarilyLocked,
    IReadOnlyList<AdminDashboardRoleBreakdownApiDto> ByRole);

public sealed record AdminDashboardCatalogMetricsApiDto(
    long DepartmentsTotal,
    long DepartmentsActive,
    long TourTypesTotal,
    long TourTypesActive,
    long CountriesTotal,
    long ProvincesTotal,
    long PlacesTotal,
    long LanguagesTotal);

public sealed record AdminDashboardOperationMetricsApiDto(
    long ToursTotal,
    Dictionary<string, long> ToursByStatus,
    long DeparturesTotal,
    Dictionary<string, long> DeparturesByStatus,
    long BookingsTotal,
    Dictionary<string, long> BookingsByStatus);

public sealed record AdminDashboardSummaryApiResponse(
    DateTime GeneratedAtUtc,
    AdminDashboardAccountMetricsApiDto Accounts,
    AdminDashboardCatalogMetricsApiDto OrganizationAndCatalogs,
    AdminDashboardOperationMetricsApiDto Operations,
    long TotalAuditLogs,
    IReadOnlyList<AdminAuditLogSummaryApiDto> RecentAuditLogs);

public sealed record AdminCatalogItemApiDto(
    string Id,
    string? Code,
    string Name,
    string Status,
    string? Description,
    string? Category,
    string? ParentId,
    string? ParentName,
    string? Address,
    DateTime? CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public string CodeDisplay => string.IsNullOrWhiteSpace(Code) ? "—" : Code;
    public string ParentOrCategoryDisplay => !string.IsNullOrWhiteSpace(ParentName) ? ParentName : (!string.IsNullOrWhiteSpace(Category) ? Category : "—");
}

public sealed record PagedAdminCatalogApiResponse(
    string CatalogType,
    string CollectionName,
    IReadOnlyList<AdminCatalogItemApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

// ============================================================================
// DEPARTMENT HEAD CONTRACTS (TB-01..TB-06: /api/v1/department-head/*)
// ============================================================================

public sealed record AssignedDepartmentApiDto(string DepartmentId, string Code, string Name)
{
    public string DisplayLabel => $"{Code} — {Name}";
}

public sealed record TourReviewSummaryApiDto(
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
    int ActiveDepartureCount)
{
    public string DurationDisplay => $"{Days}N{Nights}Đ";
    public string AdultPriceDisplay => $"{AdultPrice:N0} đ";
    public string CreatedAtDisplay => CreatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record PagedDepartmentToursApiResponse(
    IReadOnlyList<TourReviewSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record TourPlaceDetailApiDto(
    string PlaceId,
    string PlaceName,
    string? ProvinceName,
    int Order,
    string? Note);

public sealed record TourDepartureBriefApiDto(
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

public sealed record TourReviewHistoryItemApiDto(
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

public sealed record TourLastReviewApiDto(
    string? ReviewerName,
    DateTime? ReviewedAtUtc,
    string? RejectionReason);

public sealed record TourImageApiDto(
    string Url,
    string? Title,
    string? Caption,
    string Placement,
    int Order);

public sealed record TourReviewDetailApiResponse(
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
    TourLastReviewApiDto LastReview,
    IReadOnlyList<TourPlaceDetailApiDto> Places,
    IReadOnlyList<TourDepartureBriefApiDto> DeparturesSummary,
    IReadOnlyList<TourReviewHistoryItemApiDto> ReviewHistory,
    IReadOnlyList<string> AllowedActions,
    string? CoverImageUrl = null,
    IReadOnlyList<TourImageApiDto>? Images = null)
{
    public string DurationDisplay => $"{Days} ngày {Nights} đêm";
    public string AdultPriceDisplay => $"{AdultPrice:N0} đ";
    public bool CanApprove => AllowedActions?.Contains("APPROVE", StringComparer.OrdinalIgnoreCase) == true;
    public bool CanRequestChanges => AllowedActions?.Contains("REQUEST_CHANGES", StringComparer.OrdinalIgnoreCase) == true;
}

public sealed record RequestTourChangesApiRequest(string Reason);

public sealed record TourReviewActionApiResponse(
    string TourId,
    string Code,
    string PreviousStatus,
    string Status,
    string ReviewerName,
    DateTime ReviewedAtUtc,
    string? Reason,
    string AuditLogId,
    string Message);

public sealed record DepartmentDepartureSummaryApiDto(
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
    string Status,
    long BookingCount,
    long GuestCount)
{
    public string DateRangeDisplay => $"{StartDateUtc.ToLocalTime():dd/MM/yyyy} → {EndDateUtc.ToLocalTime():dd/MM/yyyy}";
    public string SeatsDisplay => $"{BookedSeats}/{Capacity} (còn {AvailableSeats})";
}

public sealed record PagedDepartmentDeparturesApiResponse(
    IReadOnlyList<DepartmentDepartureSummaryApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record DepartmentHeadDashboardApiResponse(
    IReadOnlyList<AssignedDepartmentApiDto> Departments,
    Dictionary<string, long> TourCountsByStatus,
    long PendingReviewCount,
    IReadOnlyList<TourReviewSummaryApiDto> PendingReviews,
    IReadOnlyList<DepartmentDepartureSummaryApiDto> UpcomingDepartures,
    long SeatsBooked,
    long SeatsCapacity);

// ============================================================================
// GUIDE (HDV) CONTRACTS (HDV-01..HDV-03: /api/v1/guides/*, /api/v1/departures/*)
// ============================================================================

public sealed record GuideStaffProfileApiDto(
    string StaffProfileId,
    string StaffCode,
    string FullName,
    string Status);

public sealed record GuideAssignedDepartureItemApiDto(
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
    string? AssignmentNote)
{
    public string DateRangeDisplay => $"{StartDateUtc.ToLocalTime():dd/MM/yyyy} → {EndDateUtc.ToLocalTime():dd/MM/yyyy}";
    public string DurationDisplay => $"{DurationDays}N{DurationNights}Đ";
    public string CapacityDisplay => $"{BookedCount}/{MaxCapacity}";
}

public sealed record PagedGuideDeparturesApiResponse(
    bool HasStaffProfile,
    GuideStaffProfileApiDto? GuideProfile,
    IReadOnlyList<GuideAssignedDepartureItemApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record GuideMyAssignmentApiDto(
    string AssignmentId,
    string GuideRole,
    string AssignmentStatus,
    DateTime AssignedAtUtc,
    string? Note);

public sealed record GuideCoGuideApiDto(
    string StaffCode,
    string FullName,
    string GuideRole,
    string? PhoneNumber);

public sealed record GuideDepartmentContactApiDto(
    string RoleLabel,
    string FullName,
    string? PhoneNumber);

public sealed record GuideItineraryItemApiDto(
    string ItineraryId,
    int DayNumber,
    int Order,
    string Title,
    string? Content,
    string? StartTime,
    string? EndTime,
    string? PlaceName,
    string? PlaceAddress,
    string? ProvinceName)
{
    public string DayOrderDisplay => $"Ngày {DayNumber} • #{Order}";
    public string TimeWindowDisplay =>
        !string.IsNullOrWhiteSpace(StartTime) || !string.IsNullOrWhiteSpace(EndTime)
            ? $"{StartTime ?? "--:--"} - {EndTime ?? "--:--"}"
            : "Theo lịch trình";
}

public sealed record GuideTourPlaceApiDto(
    int Order,
    string PlaceName,
    string? ProvinceName,
    string? Note);

public sealed record GuideOperationalNoteApiDto(
    string NoteId,
    string AuthorName,
    string? ItineraryId,
    string Content,
    DateTime UpdatedAtUtc)
{
    public string UpdatedAtDisplay => UpdatedAtUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}

public sealed record GuideDepartureDetailApiResponse(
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
    GuideMyAssignmentApiDto MyAssignment,
    IReadOnlyList<GuideCoGuideApiDto> CoGuides,
    IReadOnlyList<GuideDepartmentContactApiDto> DepartmentContacts,
    IReadOnlyList<GuideItineraryItemApiDto> Itinerary,
    IReadOnlyList<GuideTourPlaceApiDto> TourPlaces,
    IReadOnlyList<GuideOperationalNoteApiDto> OperationalNotes)
{
    public string DateRangeDisplay => $"{StartDateUtc.ToLocalTime():dd/MM/yyyy} → {EndDateUtc.ToLocalTime():dd/MM/yyyy}";
    public string DurationDisplay => $"{DurationDays} ngày {DurationNights} đêm";
    public string CapacityDisplay => $"{BookedCount}/{MaxCapacity}";
}

public sealed record GuideDeparturePassengersHeaderApiDto(
    string DepartureId,
    string DepartureCode,
    string TourName,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int TotalConfirmedBookings,
    int TotalPassengers);

public sealed record GuidePassengerItemApiDto(
    string PassengerId,
    string BookingCode,
    string FullName,
    string PassengerType,
    string? Gender,
    string? Nationality,
    bool IsContactPerson,
    string? ContactPhone,
    string? MaskedDocumentNumber,
    string? SpecialNote)
{
    public string ContactDisplay => IsContactPerson ? $"Liên hệ: {ContactPhone ?? "—"}" : "—";
    public string DocumentDisplay => string.IsNullOrWhiteSpace(MaskedDocumentNumber) ? "—" : MaskedDocumentNumber;
}

public sealed record PagedGuidePassengersApiResponse(
    GuideDeparturePassengersHeaderApiDto Departure,
    IReadOnlyList<GuidePassengerItemApiDto> Items,
    long TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record KeyValueDisplayItem(string Key, string Value);
