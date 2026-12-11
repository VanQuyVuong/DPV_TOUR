using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DPV_DESKTOP.Controls;

public partial class SidebarControl : UserControl
{
    public static readonly DependencyProperty NavigationGroupsProperty =
        DependencyProperty.Register(nameof(NavigationGroups), typeof(IEnumerable), typeof(SidebarControl), new PropertyMetadata(null));

    public static readonly DependencyProperty NavigateCommandProperty =
        DependencyProperty.Register(nameof(NavigateCommand), typeof(ICommand), typeof(SidebarControl), new PropertyMetadata(null));

    public static readonly DependencyProperty IsCollapsedProperty =
        DependencyProperty.Register(nameof(IsCollapsed), typeof(bool), typeof(SidebarControl), new PropertyMetadata(false));

    public static readonly DependencyProperty BrandSubtitleProperty =
        DependencyProperty.Register(nameof(BrandSubtitle), typeof(string), typeof(SidebarControl), new PropertyMetadata("ADMIN OPERATIONS"));

    public static readonly DependencyProperty RoleBadgeTextProperty =
        DependencyProperty.Register(nameof(RoleBadgeText), typeof(string), typeof(SidebarControl), new PropertyMetadata("ADMIN"));

    public SidebarControl()
    {
        InitializeComponent();
    }

    public IEnumerable? NavigationGroups { get => (IEnumerable?)GetValue(NavigationGroupsProperty); set => SetValue(NavigationGroupsProperty, value); }
    public ICommand? NavigateCommand { get => (ICommand?)GetValue(NavigateCommandProperty); set => SetValue(NavigateCommandProperty, value); }
    public bool IsCollapsed { get => (bool)GetValue(IsCollapsedProperty); set => SetValue(IsCollapsedProperty, value); }
    public string BrandSubtitle { get => (string)GetValue(BrandSubtitleProperty); set => SetValue(BrandSubtitleProperty, value); }
    public string RoleBadgeText { get => (string)GetValue(RoleBadgeTextProperty); set => SetValue(RoleBadgeTextProperty, value); }
}
