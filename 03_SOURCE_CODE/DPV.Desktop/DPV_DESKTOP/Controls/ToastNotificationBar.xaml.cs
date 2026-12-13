using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DPV_DESKTOP.Controls;

public partial class ToastNotificationBar : UserControl
{
    public static readonly DependencyProperty ToastsProperty =
        DependencyProperty.Register(nameof(Toasts), typeof(IEnumerable), typeof(ToastNotificationBar), new PropertyMetadata(null));

    public static readonly DependencyProperty DismissCommandProperty =
        DependencyProperty.Register(nameof(DismissCommand), typeof(ICommand), typeof(ToastNotificationBar), new PropertyMetadata(null));

    public ToastNotificationBar()
    {
        InitializeComponent();
    }

    public IEnumerable? Toasts { get => (IEnumerable?)GetValue(ToastsProperty); set => SetValue(ToastsProperty, value); }
    public ICommand? DismissCommand { get => (ICommand?)GetValue(DismissCommandProperty); set => SetValue(DismissCommandProperty, value); }
}
