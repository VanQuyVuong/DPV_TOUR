using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DPV_DESKTOP.ViewModels;

public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public abstract class ViewModelBase : ObservableObject
{
    private string _pageTitle = string.Empty;
    private string _pageSubtitle = string.Empty;
    private bool _isLoading;
    private IReadOnlyList<string> _breadcrumbs = Array.Empty<string>();

    public string PageTitle
    {
        get => _pageTitle;
        protected set => SetProperty(ref _pageTitle, value);
    }

    public string PageSubtitle
    {
        get => _pageSubtitle;
        protected set => SetProperty(ref _pageSubtitle, value);
    }

    public IReadOnlyList<string> Breadcrumbs
    {
        get => _breadcrumbs;
        protected set => SetProperty(ref _breadcrumbs, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public virtual void OnNavigatedTo()
    {
    }
}
