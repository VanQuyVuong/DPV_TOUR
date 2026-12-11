using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace DPV_DESKTOP.Controls;

public partial class BreadcrumbBar : UserControl
{
    public static readonly DependencyProperty ItemsProperty =
        DependencyProperty.Register(nameof(Items), typeof(IEnumerable), typeof(BreadcrumbBar), new PropertyMetadata(null));

    public BreadcrumbBar()
    {
        InitializeComponent();
    }

    public IEnumerable? Items
    {
        get => (IEnumerable?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }
}
