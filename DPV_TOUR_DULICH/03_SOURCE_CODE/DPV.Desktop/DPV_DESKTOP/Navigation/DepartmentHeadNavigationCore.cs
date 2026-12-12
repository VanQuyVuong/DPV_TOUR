namespace DPV_DESKTOP.Navigation;

public enum DepartmentHeadRouteKey
{
    Dashboard,
    Department,
    Staff,
    Guides,
    Tours,
    Departures,
    Reports
}

public sealed class DepartmentHeadNavigationItem : DPV_DESKTOP.ViewModels.ObservableObject
{
    private bool _isSelected;
    private int _badgeCount;

    public required DepartmentHeadRouteKey RouteKey { get; init; }
    public required string Title { get; init; }
    public required string IconKey { get; init; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public int BadgeCount
    {
        get => _badgeCount;
        set => SetProperty(ref _badgeCount, value);
    }
}

public sealed class DepartmentHeadNavigationGroup
{
    public required string Header { get; init; }
    public required IReadOnlyList<DepartmentHeadNavigationItem> Items { get; init; }
}
