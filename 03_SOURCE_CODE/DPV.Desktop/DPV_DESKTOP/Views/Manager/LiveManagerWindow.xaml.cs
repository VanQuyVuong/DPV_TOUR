using System.Windows;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;
using DPV_DESKTOP.ViewModels.Manager;
using Microsoft.Win32;

namespace DPV_DESKTOP.Views.Manager;

public partial class LiveManagerWindow : Window
{
    public LiveManagerWorkspaceViewModel ViewModel { get; }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public LiveManagerWindow(IManagerApiService api, DesktopSessionState session)
    {
        InitializeComponent();
        ViewModel = new LiveManagerWorkspaceViewModel(api, session);
        ViewModel.SwitchRoleRequested += (_, _) => SwitchRoleRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SignOutRequested += (_, _) => SignOutRequested?.Invoke(this, EventArgs.Empty);
        ViewModel.SessionExpired += (_, msg) => SessionExpired?.Invoke(this, msg);
        DataContext = ViewModel;

        Loaded += async (_, _) => await ViewModel.InitializeAsync();
    }

    private async void OnUploadTourImageClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Chọn ảnh bìa tour (tối đa 5MB)",
            Filter = "Ảnh tour (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp"
        };

        if (dialog.ShowDialog(this) == true && !string.IsNullOrWhiteSpace(dialog.FileName))
        {
            await ViewModel.UploadTourCoverImageAsync(dialog.FileName);
        }
    }
}
