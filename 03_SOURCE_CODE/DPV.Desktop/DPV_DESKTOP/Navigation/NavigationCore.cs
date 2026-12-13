using DPV_DESKTOP.ViewModels;

namespace DPV_DESKTOP.Navigation;

public enum AdminRouteKey
{
    Dashboard,
    Accounts,
    Departments,
    RolesAndPermissions,
    Categories,
    Tours,
    Approvals,
    StaffAssignments,
    Reports,
    AuditLogs
}

public sealed class NavigationItem : ObservableObject
{
    private bool _isSelected;
    private int _badgeCount;

    public required AdminRouteKey RouteKey { get; init; }
    public required string Title { get; init; }
    public required string IconKey { get; init; }
    public required string GroupTitle { get; init; }
    public string Description { get; init; } = string.Empty;
    public bool IsTemplatePlaceholder { get; init; }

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

public sealed class NavigationGroup
{
    public required string Header { get; init; }
    public required IReadOnlyList<NavigationItem> Items { get; init; }
}

public interface INavigationService
{
    AdminRouteKey CurrentRoute { get; }
    ViewModelBase? CurrentViewModel { get; }
    event EventHandler? NavigationChanged;
    void NavigateTo(AdminRouteKey routeKey);
}

public sealed class NavigationService : INavigationService
{
    private readonly Func<AdminRouteKey, ViewModelBase> _viewModelFactory;
    private readonly Dictionary<AdminRouteKey, ViewModelBase> _cache = new();

    public NavigationService(Func<AdminRouteKey, ViewModelBase> viewModelFactory)
    {
        _viewModelFactory = viewModelFactory ?? throw new ArgumentNullException(nameof(viewModelFactory));
    }

    public AdminRouteKey CurrentRoute { get; private set; }
    public ViewModelBase? CurrentViewModel { get; private set; }
    public event EventHandler? NavigationChanged;

    public void NavigateTo(AdminRouteKey routeKey)
    {
        if (!_cache.TryGetValue(routeKey, out var viewModel))
        {
            viewModel = _viewModelFactory(routeKey);
            _cache[routeKey] = viewModel;
        }

        CurrentRoute = routeKey;
        CurrentViewModel = viewModel;
        viewModel.OnNavigatedTo();
        NavigationChanged?.Invoke(this, EventArgs.Empty);
    }
}
