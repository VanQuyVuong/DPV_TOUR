using DPV_DESKTOP.ViewModels;

namespace DPV_DESKTOP.Models.Manager;

public sealed record ManagerHistoryEntry(
    string Timestamp,
    string Actor,
    string ActorRole,
    string ActionSummary,
    string Note = "");

public sealed record TourItineraryDayModel(
    int DayNumber,
    string Title,
    string TimeRange,
    string Destination,
    string Description);

public sealed record CancellationRuleModel(
    string DaysBeforeText,
    string RefundPercentText,
    string Note);

public sealed class ManagerTourModel : ObservableObject
{
    private string _name = string.Empty;
    private string _tourType = string.Empty;
    private string _departmentName = string.Empty;
    private string _destinationsSummary = string.Empty;
    private string _durationText = string.Empty;
    private decimal _referenceAdultPrice;
    private string _statusCode = "NHAP";
    private string _statusLabel = "Bản nháp";
    private string _statusTone = "NEUTRAL";
    private string _submittedBy = "—";
    private string _approvedBy = "Chưa phê duyệt";
    private string _approvedAt = "—";
    private string _rejectionReason = string.Empty;
    private string _description = string.Empty;
    private string _cancellationPolicyName = "Chính sách tiêu chuẩn DPV";
    private string _updatedAt = string.Empty;

    public required string Code { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByRole { get; init; }
    public required string CreatedAt { get; init; }
    public int Days { get; set; }
    public int Nights { get; set; }
    public int MinGuests { get; set; } = 10;
    public int MaxGuests { get; set; } = 30;
    public int LinkedDeparturesCount { get; set; }
    public List<string> Destinations { get; init; } = new();
    public List<TourItineraryDayModel> Itinerary { get; init; } = new();
    public List<CancellationRuleModel> CancellationRules { get; init; } = new();
    public List<ManagerHistoryEntry> History { get; init; } = new();

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string TourType { get => _tourType; set => SetProperty(ref _tourType, value); }
    public string DepartmentName { get => _departmentName; set => SetProperty(ref _departmentName, value); }
    public string DestinationsSummary { get => _destinationsSummary; set => SetProperty(ref _destinationsSummary, value); }
    public string DurationText { get => _durationText; set => SetProperty(ref _durationText, value); }
    public decimal ReferenceAdultPrice
    {
        get => _referenceAdultPrice;
        set
        {
            if (SetProperty(ref _referenceAdultPrice, value))
                OnPropertyChanged(nameof(ReferencePriceFormatted));
        }
    }
    public string ReferencePriceFormatted => $"{ReferenceAdultPrice:N0} đ";
    public string StatusCode { get => _statusCode; set => SetProperty(ref _statusCode, value); }
    public string StatusLabel { get => _statusLabel; set => SetProperty(ref _statusLabel, value); }
    public string StatusTone { get => _statusTone; set => SetProperty(ref _statusTone, value); }
    public string SubmittedBy { get => _submittedBy; set => SetProperty(ref _submittedBy, value); }
    public string ApprovedBy { get => _approvedBy; set => SetProperty(ref _approvedBy, value); }
    public string ApprovedAt { get => _approvedAt; set => SetProperty(ref _approvedAt, value); }
    public string RejectionReason { get => _rejectionReason; set => SetProperty(ref _rejectionReason, value); }
    public string Description { get => _description; set => SetProperty(ref _description, value); }
    public string CancellationPolicyName { get => _cancellationPolicyName; set => SetProperty(ref _cancellationPolicyName, value); }
    public string UpdatedAt { get => _updatedAt; set => SetProperty(ref _updatedAt, value); }
}

public sealed record PassengerManifestItem(
    int Index,
    string FullName,
    string PassengerRole,
    string BirthYearGender,
    string IdNumber,
    string Phone,
    string CabinOrSeat,
    string SpecialNote);

public sealed record DepartureChecklistItem(
    string Title,
    string Detail,
    bool IsCompleted);

public sealed record DepartureExpenseItem(
    string Category,
    string Vendor,
    decimal PlannedAmount,
    decimal ActualAmount,
    string Status)
{
    public string PlannedFormatted => $"{PlannedAmount:N0} đ";
    public string ActualFormatted => $"{ActualAmount:N0} đ";
}

public sealed record DepartureProgressItem(
    string Milestone,
    string TimeText,
    string ReportedBy,
    string Note,
    bool IsDone);

public sealed class ManagerDepartureModel : ObservableObject
{
    private int _bookedSeats;
    private string _statusCode = "MO_DANG_KY";
    private string _statusLabel = "Mở bán";
    private string _statusTone = "SUCCESS";
    private string _primaryGuideName = "Chưa gán HDV chính";
    private string _primaryGuideCode = string.Empty;
    private string _assistantGuideName = "Chưa gán HDV phụ";
    private string _assistantGuideCode = string.Empty;

    public required string Code { get; init; }
    public required string TourCode { get; init; }
    public required string TourName { get; init; }
    public required string DepartmentName { get; init; }
    public required string Region { get; init; }
    public required DateTime StartDate { get; init; }
    public required DateTime EndDate { get; init; }
    public required string PickupTime { get; init; }
    public required string PickupPoint { get; init; }
    public required string TransportInfo { get; init; }
    public required string HotelOrCruiseInfo { get; init; }
    public required int MaxCapacity { get; init; }
    public required int MinCapacity { get; init; }
    public required decimal AdultPrice { get; init; }
    public required decimal ChildPrice { get; init; }
    public required decimal InfantPrice { get; init; }
    public required decimal SingleSupplementPrice { get; init; }
    public required decimal EstimatedCost { get; init; }
    public string RequiredGuideQualification { get; init; } = "Thẻ HDV Nội địa còn hạn";
    public string ManagerNote { get; init; } = string.Empty;
    public List<PassengerManifestItem> Passengers { get; init; } = new();
    public List<DepartureChecklistItem> Checklist { get; init; } = new();
    public List<DepartureProgressItem> ProgressLogs { get; init; } = new();
    public List<DepartureExpenseItem> Expenses { get; init; } = new();

    public int BookedSeats
    {
        get => _bookedSeats;
        set
        {
            if (SetProperty(ref _bookedSeats, value))
            {
                OnPropertyChanged(nameof(RemainingSeats));
                OnPropertyChanged(nameof(OccupancyPercent));
                OnPropertyChanged(nameof(OccupancyText));
                OnPropertyChanged(nameof(ProjectedRevenueFormatted));
            }
        }
    }

    public int RemainingSeats => Math.Max(0, MaxCapacity - BookedSeats);
    public double OccupancyPercent => MaxCapacity == 0 ? 0 : Math.Round((double)BookedSeats / MaxCapacity * 100, 1);
    public string OccupancyText => $"{BookedSeats}/{MaxCapacity} chỗ ({OccupancyPercent:0}%)";
    public string DateRangeText => $"{StartDate:dd/MM/yyyy} – {EndDate:dd/MM/yyyy}";
    public string AdultPriceFormatted => $"{AdultPrice:N0} đ";
    public string ChildPriceFormatted => $"{ChildPrice:N0} đ";
    public string ProjectedRevenueFormatted => $"{BookedSeats * AdultPrice:N0} đ";
    public bool NeedsPrimaryGuide => string.IsNullOrWhiteSpace(PrimaryGuideCode);

    public string StatusCode { get => _statusCode; set => SetProperty(ref _statusCode, value); }
    public string StatusLabel { get => _statusLabel; set => SetProperty(ref _statusLabel, value); }
    public string StatusTone { get => _statusTone; set => SetProperty(ref _statusTone, value); }

    public string PrimaryGuideName { get => _primaryGuideName; set => SetProperty(ref _primaryGuideName, value); }
    public string PrimaryGuideCode
    {
        get => _primaryGuideCode;
        set
        {
            if (SetProperty(ref _primaryGuideCode, value))
                OnPropertyChanged(nameof(NeedsPrimaryGuide));
        }
    }

    public string AssistantGuideName { get => _assistantGuideName; set => SetProperty(ref _assistantGuideName, value); }
    public string AssistantGuideCode { get => _assistantGuideCode; set => SetProperty(ref _assistantGuideCode, value); }
}

public sealed class GuideCandidateModel : ObservableObject
{
    private bool _hasScheduleConflict;
    private string _availabilityNote = "Trống lịch – Sẵn sàng điều phối";
    private string _availabilityTone = "SUCCESS";

    public required string Code { get; init; }
    public required string FullName { get; init; }
    public required string Initials { get; init; }
    public required string DepartmentName { get; init; }
    public required string Region { get; init; }
    public required string CardType { get; init; }
    public required string Languages { get; init; }
    public required string Specialties { get; init; }
    public required double Rating { get; init; }
    public required int CompletedTours { get; init; }
    public required bool IsActive { get; init; }
    public required string Phone { get; init; }
    public string ConflictDetail { get; set; } = string.Empty;

    public bool HasScheduleConflict
    {
        get => _hasScheduleConflict;
        set
        {
            if (SetProperty(ref _hasScheduleConflict, value))
                OnPropertyChanged(nameof(CanAssign));
        }
    }

    public bool CanAssign => IsActive && !HasScheduleConflict;
    public string RatingDisplay => $"{Rating:0.00} ★ ({CompletedTours} đoàn)";
    public string AvailabilityNote { get => _availabilityNote; set => SetProperty(ref _availabilityNote, value); }
    public string AvailabilityTone { get => _availabilityTone; set => SetProperty(ref _availabilityTone, value); }
}

public sealed record QuotationLineItemModel(
    string ItemName,
    decimal Quantity,
    decimal UnitPrice,
    string Note)
{
    public decimal LineTotal => Quantity * UnitPrice;
    public string UnitPriceFormatted => $"{UnitPrice:N0} đ";
    public string LineTotalFormatted => $"{LineTotal:N0} đ";
}

public sealed class CustomTourRequestModel : ObservableObject
{
    private string _assignedDepartment = "Chưa phân công";
    private string _proposedGuide = "Chưa đề xuất";
    private string _statusCode = "MOI_TAO";
    private string _statusLabel = "Mới tiếp nhận";
    private string _statusTone = "WARNING";
    private string _departmentFeedback = string.Empty;
    private string _managerNote = string.Empty;
    private decimal _quotedTotal;

    public required string Code { get; init; }
    public required string CustomerOrOrgName { get; init; }
    public required string ContactPerson { get; init; }
    public required string ContactPhone { get; init; }
    public required string CustomerSegment { get; init; }
    public required string DestinationSummary { get; init; }
    public required string ExpectedDates { get; init; }
    public required int AdultCount { get; init; }
    public required int ChildCount { get; init; }
    public required decimal ExpectedBudget { get; init; }
    public required string SpecialRequirements { get; init; }
    public required string SubmittedAt { get; init; }
    public required string SlaHint { get; init; }
    public List<string> RequestedPlaces { get; init; } = new();
    public List<QuotationLineItemModel> QuotationItems { get; init; } = new();
    public List<ManagerHistoryEntry> History { get; init; } = new();

    public int TotalGuests => AdultCount + ChildCount;
    public string GuestSummary => $"{TotalGuests} khách ({CustomerSegment})";
    public string ExpectedBudgetFormatted => $"{ExpectedBudget:N0} đ";
    public decimal QuotedTotal
    {
        get => _quotedTotal;
        set
        {
            if (SetProperty(ref _quotedTotal, value))
                OnPropertyChanged(nameof(QuotedTotalFormatted));
        }
    }
    public string QuotedTotalFormatted => QuotedTotal > 0 ? $"{QuotedTotal:N0} đ" : "Chưa chốt báo giá";

    public string AssignedDepartment { get => _assignedDepartment; set => SetProperty(ref _assignedDepartment, value); }
    public string ProposedGuide { get => _proposedGuide; set => SetProperty(ref _proposedGuide, value); }
    public string StatusCode { get => _statusCode; set => SetProperty(ref _statusCode, value); }
    public string StatusLabel { get => _statusLabel; set => SetProperty(ref _statusLabel, value); }
    public string StatusTone { get => _statusTone; set => SetProperty(ref _statusTone, value); }
    public string DepartmentFeedback { get => _departmentFeedback; set => SetProperty(ref _departmentFeedback, value); }
    public string ManagerNote { get => _managerNote; set => SetProperty(ref _managerNote, value); }
}

public sealed class IncidentModel : ObservableObject
{
    private string _statusCode = "DANG_XU_LY";
    private string _statusLabel = "Đang xử lý";
    private string _statusTone = "ERROR";
    private string _resolutionNote = string.Empty;
    private bool _itineraryChangeApproved;

    public required string Code { get; init; }
    public required string DepartureCode { get; init; }
    public required string TourSummary { get; init; }
    public required string ReportedByGuide { get; init; }
    public required string GuidePhone { get; init; }
    public required string ReportedAt { get; init; }
    public required string Category { get; init; }
    public required string SeverityCode { get; init; } // NGHIEM_TRONG, TRUNG_BINH, NHE
    public required string SeverityLabel { get; init; }
    public required string SeverityTone { get; init; }
    public required string SituationSummary { get; init; }
    public required string OriginalItineraryPlan { get; init; }
    public required string ProposedAdjustedPlan { get; init; }
    public required decimal EstimatedExtraBudget { get; init; }
    public required string BudgetNote { get; init; }

    public string ExtraBudgetFormatted => $"{EstimatedExtraBudget:N0} đ";
    public string StatusCode { get => _statusCode; set => SetProperty(ref _statusCode, value); }
    public string StatusLabel { get => _statusLabel; set => SetProperty(ref _statusLabel, value); }
    public string StatusTone { get => _statusTone; set => SetProperty(ref _statusTone, value); }
    public string ResolutionNote { get => _resolutionNote; set => SetProperty(ref _resolutionNote, value); }
    public bool ItineraryChangeApproved { get => _itineraryChangeApproved; set => SetProperty(ref _itineraryChangeApproved, value); }
}

public sealed record DepartmentProposalSummary(
    string Code,
    string Name,
    string CreatedBy,
    string SubmittedAt,
    string StatusLabel,
    string StatusTone,
    string LinkedToursSummary);
