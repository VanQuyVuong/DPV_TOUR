namespace DPV_DESKTOP.Models.DepartmentHead;

/// <summary>
/// Mock models for the TRUONG_BAN (Department Head) desktop UI template.
/// Demo data only - no Backend/Database is connected at this stage.
/// </summary>
public sealed record DepartmentInfoModel(
    string Code,
    string Name,
    string Description,
    string HeadName,
    string Email,
    string Phone,
    string Office,
    string EstablishedDate,
    string StatusLabel,
    string StatusTone,
    string ScopeSummary);

public sealed class DepartmentStaffModel
{
    public required string Code { get; init; }
    public required string FullName { get; init; }
    public required string Initials { get; init; }
    public required string Position { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string JoinDate { get; init; }
    public required string StatusKey { get; init; }      // HOAT_DONG | NGHI_PHEP | DA_KHOA
    public required string StatusLabel { get; init; }
    public required string StatusTone { get; init; }
    public int WorkloadPercent { get; init; }
    public string CurrentFocus { get; init; } = string.Empty;
}

public sealed class DepartmentGuideModel
{
    public required string Code { get; init; }
    public required string FullName { get; init; }
    public required string Initials { get; init; }
    public required string Languages { get; init; }
    public required string Specialty { get; init; }
    public double Rating { get; init; }
    public int ToursThisYear { get; init; }
    public required string AvailabilityKey { get; init; } // SAN_SANG | DANG_DI_TOUR | NGHI_PHEP
    public required string AvailabilityLabel { get; init; }
    public required string AvailabilityTone { get; init; }
    public string CurrentAssignment { get; init; } = "Chưa có lịch";
    public string Phone { get; init; } = string.Empty;
}

public sealed class DepartmentTourModel
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Destination { get; init; }
    public required string Duration { get; init; }
    public required string Price { get; init; }
    public required string StatusKey { get; init; }   // DANG_BAN | TAM_DUNG | CHO_DUYET
    public required string StatusLabel { get; init; }
    public required string StatusTone { get; init; }
    public int ActiveDepartures { get; init; }
    public string Highlights { get; init; } = string.Empty;
}

public sealed class DepartmentDepartureModel : ViewModels.ObservableObject
{
    private string _guideName = string.Empty;
    private string _assignmentKey = "THIEU_HDV";
    private string _assignmentLabel = "Thiếu HDV";
    private string _assignmentTone = "ERROR";

    public required string Code { get; init; }
    public required string TourCode { get; init; }
    public required string TourName { get; init; }
    public required string StartDate { get; init; }
    public required string EndDate { get; init; }
    public int Booked { get; init; }
    public int Capacity { get; init; }
    public required string StatusLabel { get; init; }
    public required string StatusTone { get; init; }
    public int DaysUntilStart { get; init; }

    public string GuideName
    {
        get => _guideName;
        private set => SetProperty(ref _guideName, value);
    }

    public string AssignmentKey // DA_PHAN_CONG | CHO_PHE_DUYET | THIEU_HDV
    {
        get => _assignmentKey;
        private set => SetProperty(ref _assignmentKey, value);
    }

    public string AssignmentLabel
    {
        get => _assignmentLabel;
        private set => SetProperty(ref _assignmentLabel, value);
    }

    public string AssignmentTone
    {
        get => _assignmentTone;
        private set => SetProperty(ref _assignmentTone, value);
    }

    public string OccupancyText => $"{Booked}/{Capacity}";
    public int OccupancyPercent => Capacity == 0 ? 0 : (int)Math.Round(Booked * 100.0 / Capacity);
    public bool NeedsGuide => AssignmentKey == "THIEU_HDV";
    public string GuideDisplay => string.IsNullOrWhiteSpace(GuideName) ? "— Chưa phân công —" : GuideName;

    public void SetAssignment(string key, string label, string tone, string guideName)
    {
        GuideName = guideName;
        AssignmentKey = key;
        AssignmentLabel = label;
        AssignmentTone = tone;
        OnPropertyChanged(nameof(NeedsGuide));
        OnPropertyChanged(nameof(GuideDisplay));
    }
}

public sealed class DepartmentRequestModel : ViewModels.ObservableObject
{
    private string _statusKey = "CHO_XU_LY";
    private string _statusLabel = "Chờ xử lý";
    private string _statusTone = "WARNING";

    public required string Code { get; init; }
    public required string TypeKey { get; init; }     // PHAN_CONG_HDV | NGHI_PHEP | SU_CO | DIEU_CHINH
    public required string TypeLabel { get; init; }
    public required string Title { get; init; }
    public required string Detail { get; init; }
    public required string RequestedBy { get; init; }
    public required string CreatedAt { get; init; }
    public required string PriorityLabel { get; init; }
    public required string PriorityTone { get; init; }
    public bool RequiresUpperApproval { get; init; }

    public string StatusKey
    {
        get => _statusKey;
        private set
        {
            if (SetProperty(ref _statusKey, value))
                OnPropertyChanged(nameof(IsPending));
        }
    }

    public string StatusLabel
    {
        get => _statusLabel;
        private set => SetProperty(ref _statusLabel, value);
    }

    public string StatusTone
    {
        get => _statusTone;
        private set => SetProperty(ref _statusTone, value);
    }

    public bool IsPending => StatusKey == "CHO_XU_LY";

    public void SetStatus(string key, string label, string tone)
    {
        StatusKey = key;
        StatusLabel = label;
        StatusTone = tone;
    }
}

public sealed record DepartmentMonthlyStat(
    string Month,
    int Departures,
    int Guests,
    double OnTimeRate,
    int BarPercent);

public sealed record DepartmentPermissionItem(
    string Action,
    bool Allowed,
    string Note);
