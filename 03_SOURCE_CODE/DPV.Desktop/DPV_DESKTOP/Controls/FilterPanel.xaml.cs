using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace DPV_DESKTOP.Controls;

[ContentProperty(nameof(FilterContent))]
public partial class FilterPanel : UserControl
{
    public static readonly DependencyProperty FilterContentProperty =
        DependencyProperty.Register(nameof(FilterContent), typeof(object), typeof(FilterPanel), new PropertyMetadata(null));

    public static readonly DependencyProperty ResetCommandProperty =
        DependencyProperty.Register(nameof(ResetCommand), typeof(ICommand), typeof(FilterPanel), new PropertyMetadata(null));

    public static readonly DependencyProperty ShowResetButtonProperty =
        DependencyProperty.Register(nameof(ShowResetButton), typeof(bool), typeof(FilterPanel), new PropertyMetadata(true));

    public FilterPanel()
    {
        InitializeComponent();
    }

    public object? FilterContent { get => GetValue(FilterContentProperty); set => SetValue(FilterContentProperty, value); }
    public ICommand? ResetCommand { get => (ICommand?)GetValue(ResetCommandProperty); set => SetValue(ResetCommandProperty, value); }
    public bool ShowResetButton { get => (bool)GetValue(ShowResetButtonProperty); set => SetValue(ShowResetButtonProperty, value); }
}
