using DPV_DESKTOP.Models.Auth;
using DPV_DESKTOP.ViewModels;

namespace DPV_DESKTOP.Navigation;

public interface IDesktopAuthNavigationService
{
    ViewModelBase? CurrentViewModel { get; }
    DesktopAuthRoute CurrentRoute { get; }
    DesktopAuthFlowContext FlowContext { get; }

    event EventHandler? CurrentViewModelChanged;
    event EventHandler<DesktopAuthUser>? Authenticated;

    void RegisterRoute(DesktopAuthRoute route, Func<ViewModelBase> factory);
    void NavigateTo(DesktopAuthRoute route);
    void CompleteAuthentication(DesktopAuthUser user);
}

public sealed class DesktopAuthNavigationService : IDesktopAuthNavigationService
{
    private readonly Dictionary<DesktopAuthRoute, Func<ViewModelBase>> _factories = new();

    public ViewModelBase? CurrentViewModel { get; private set; }
    public DesktopAuthRoute CurrentRoute { get; private set; } = DesktopAuthRoute.Login;
    public DesktopAuthFlowContext FlowContext { get; } = new();

    public event EventHandler? CurrentViewModelChanged;
    public event EventHandler<DesktopAuthUser>? Authenticated;

    public void RegisterRoute(DesktopAuthRoute route, Func<ViewModelBase> factory)
    {
        _factories[route] = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public void NavigateTo(DesktopAuthRoute route)
    {
        CurrentRoute = route;
        if (_factories.TryGetValue(route, out var factory))
        {
            var nextVm = factory();
            CurrentViewModel = nextVm;
            nextVm.OnNavigatedTo();
            CurrentViewModelChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public void CompleteAuthentication(DesktopAuthUser user)
    {
        Authenticated?.Invoke(this, user);
    }
}
