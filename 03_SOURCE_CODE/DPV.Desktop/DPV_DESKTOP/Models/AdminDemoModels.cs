using DPV_DESKTOP.ViewModels;

namespace DPV_DESKTOP.Models;

public sealed record KpiMetricItem(
    string Title,
    string Value,
    string Unit,
    string DeltaText,
    string Subtitle,
    string IconKey,
    string AccentTone,
    double? ProgressPercent = null);

public sealed record PendingTourItem(
    string Code,
    string TourName,
    string Category,
    string ListedPriceText,
    string DepartmentName,
    string CreatedByName,
    string CreatedByRole,
    string SubmittedAt,
    string StatusCode,
    string StatusLabel);

public sealed record DepartmentWorkloadItem(
    string DepartmentName,
    int StaffCount,
    string ActiveSummary,
    string CapacityLabel,
    double CapacityPercent,
    string AccentTone);

public sealed record RecentAuditItem(
    string Timestamp,
    string CategoryLabel,
    string CategoryTone,
    string Summary,
    string Detail);

public sealed record WeeklyChartPoint(
    string Label,
    string SubLabel,
    double PrimaryValue,
    double PrimaryHeight,
    double SecondaryValue,
    double SecondaryHeight,
    string TooltipText,
    bool IsHighlighted = false);

public sealed class AccountDemoItem : ObservableObject
{
    private string _statusCode = "HOAT_DONG";
    private string _statusLabel = "Hoạt động";
    private string _roleCode = "KHACH_HANG";
    private bool _isSelected;

    public required string Id { get; init; }
    public required string Username { get; init; }
    public required string FullName { get; init; }
    public required string Initials { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string DepartmentName { get; init; }
    public required string CreatedDate { get; init; }
    public string AvatarTone { get; init; } = "INFO";

    public string RoleCode
    {
        get => _roleCode;
        set => SetProperty(ref _roleCode, value);
    }

    public string StatusCode
    {
        get => _statusCode;
        set => SetProperty(ref _statusCode, value);
    }

    public string StatusLabel
    {
        get => _statusLabel;
        set => SetProperty(ref _statusLabel, value);
    }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

public sealed class DepartmentDemoItem : ObservableObject
{
    private string _name = string.Empty;
    private string _managerName = string.Empty;
    private string _managerUsername = string.Empty;
    private string _statusCode = "CHINH_THUC";
    private string _statusLabel = "Đang hoạt động";
    private string _scopeDescription = string.Empty;

    public required string Code { get; init; }
    public required string Region { get; init; }
    public required int StaffCount { get; init; }
    public required int GuideCount { get; init; }
    public required int ActiveTourCount { get; init; }
    public required string CreatedBy { get; init; }
    public required string CreatedByRole { get; init; }
    public required string ApprovedBy { get; init; }
    public required string IconKey { get; init; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string ManagerName
    {
        get => _managerName;
        set => SetProperty(ref _managerName, value);
    }

    public string ManagerUsername
    {
        get => _managerUsername;
        set => SetProperty(ref _managerUsername, value);
    }

    public string StatusCode
    {
        get => _statusCode;
        set => SetProperty(ref _statusCode, value);
    }

    public string StatusLabel
    {
        get => _statusLabel;
        set => SetProperty(ref _statusLabel, value);
    }

    public string ScopeDescription
    {
        get => _scopeDescription;
        set => SetProperty(ref _scopeDescription, value);
    }
}

public sealed class MasterCategoryDemoItem : ObservableObject
{
    private string _name = string.Empty;
    private string _groupOrParent = string.Empty;
    private string _classification = string.Empty;
    private string _statusCode = "ACTIVE";
    private string _statusLabel = "Đang dùng";
    private string _description = string.Empty;

    public required string CategoryKey { get; init; } // QUOC_GIA, TINH_THANH, DIA_DIEM, LOAI_TOUR, NGON_NGU, CHUYEN_MON_HDV
    public required string Code { get; init; }
    public required int LinkedTourCount { get; init; }
    public required string UpdatedBy { get; init; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string GroupOrParent
    {
        get => _groupOrParent;
        set => SetProperty(ref _groupOrParent, value);
    }

    public string Classification
    {
        get => _classification;
        set => SetProperty(ref _classification, value);
    }

    public string StatusCode
    {
        get => _statusCode;
        set => SetProperty(ref _statusCode, value);
    }

    public string StatusLabel
    {
        get => _statusLabel;
        set => SetProperty(ref _statusLabel, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }
}

public sealed record MasterCategoryTabItem(
    string CategoryKey,
    string Label,
    string IconKey,
    int Count);

public sealed record TourPerformanceDemoItem(
    string Code,
    string TourName,
    string DepartmentName,
    int DepartureCount,
    int GuestCount,
    string RevenueText,
    string RatingText,
    string StatusCode,
    string StatusLabel);

public sealed record RevenueSegmentDemoItem(
    string Name,
    double Percent,
    string AmountText,
    string AccentTone);

public sealed record ToastNotificationItem(
    Guid Id,
    string Title,
    string Message,
    string Tone);

public sealed record DialogRequest(
    string Title,
    string Subtitle,
    string Body,
    string PrimaryActionText,
    string? SecondaryActionText,
    string Tone,
    Action? OnPrimaryAction);
