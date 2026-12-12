using DPV_DESKTOP.ViewModels;

namespace DPV_DESKTOP.Navigation;

public enum ManagerRouteKey
{
    Dashboard,
    TourManagement,
    CreateTour,
    TourDetail,
    DepartureManagement,
    CreateDeparture,
    DepartureDetail,
    GuideAssignment,
    CustomTourRequests,
    CustomTourRequestDetail,
    IncidentManagement
}

public sealed class ManagerNavigationItem : ObservableObject
{
    private bool _isSelected;
    private int _badgeCount;

    public required ManagerRouteKey RouteKey { get; init; }
    public required string Title { get; init; }
    public required string IconKey { get; init; }
    public required string GroupTitle { get; init; }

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

public sealed class ManagerNavigationGroup
{
    public required string Header { get; init; }
    public required IReadOnlyList<ManagerNavigationItem> Items { get; init; }
}

public interface IManagerNavigationService
{
    ManagerRouteKey CurrentRoute { get; }
    ViewModelBase? CurrentViewModel { get; }
    bool CanGoBack { get; }
    event EventHandler? NavigationChanged;
    void NavigateTo(ManagerRouteKey routeKey, object? parameter = null);
    void GoBack();
}

public sealed class ManagerNavigationService : IManagerNavigationService
{
    private readonly Func<ManagerRouteKey, object?, ViewModelBase> _viewModelFactory;
    private readonly Stack<(ManagerRouteKey Route, object? Parameter)> _history = new();
    private object? _currentParameter;

    public ManagerNavigationService(Func<ManagerRouteKey, object?, ViewModelBase> viewModelFactory)
    {
        _viewModelFactory = viewModelFactory ?? throw new ArgumentNullException(nameof(viewModelFactory));
    }

    public ManagerRouteKey CurrentRoute { get; private set; }
    public ViewModelBase? CurrentViewModel { get; private set; }
    public bool CanGoBack => _history.Count > 0;
    public event EventHandler? NavigationChanged;

    public void NavigateTo(ManagerRouteKey routeKey, object? parameter = null)
    {
        if (CurrentViewModel is not null)
            _history.Push((CurrentRoute, _currentParameter));

        CurrentRoute = routeKey;
        _currentParameter = parameter;
        CurrentViewModel = _viewModelFactory(routeKey, parameter);
        CurrentViewModel.OnNavigatedTo();
        NavigationChanged?.Invoke(this, EventArgs.Empty);
    }

    public void GoBack()
    {
        if (_history.Count == 0)
            return;

        var previous = _history.Pop();
        CurrentRoute = previous.Route;
        _currentParameter = previous.Parameter;
        CurrentViewModel = _viewModelFactory(previous.Route, previous.Parameter);
        CurrentViewModel.OnNavigatedTo();
        NavigationChanged?.Invoke(this, EventArgs.Empty);
    }
}
