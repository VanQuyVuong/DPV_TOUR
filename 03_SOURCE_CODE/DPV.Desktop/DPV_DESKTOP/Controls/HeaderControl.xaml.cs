using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DPV_DESKTOP.Controls;

public partial class HeaderControl : UserControl
{
    public static readonly DependencyProperty ScreenTitleProperty =
        DependencyProperty.Register(nameof(ScreenTitle), typeof(string), typeof(HeaderControl), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty BreadcrumbsProperty =
        DependencyProperty.Register(nameof(Breadcrumbs), typeof(IEnumerable), typeof(HeaderControl), new PropertyMetadata(null));

    public static readonly DependencyProperty GlobalSearchTextProperty =
        DependencyProperty.Register(
            nameof(GlobalSearchText),
            typeof(string),
            typeof(HeaderControl),
            new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public static readonly DependencyProperty UnreadNotificationsProperty =
        DependencyProperty.Register(nameof(UnreadNotifications), typeof(int), typeof(HeaderControl), new PropertyMetadata(0));

    public static readonly DependencyProperty AdminDisplayNameProperty =
        DependencyProperty.Register(nameof(AdminDisplayName), typeof(string), typeof(HeaderControl), new PropertyMetadata("Trần Đăng Khoa"));

    public static readonly DependencyProperty AdminRoleTitleProperty =
        DependencyProperty.Register(nameof(AdminRoleTitle), typeof(string), typeof(HeaderControl), new PropertyMetadata("ADMIN • Quản trị hệ thống"));

    public static readonly DependencyProperty UserInitialsProperty =
        DependencyProperty.Register(nameof(UserInitials), typeof(string), typeof(HeaderControl), new PropertyMetadata("TK"));

    public static readonly DependencyProperty ToggleSidebarCommandProperty =
        DependencyProperty.Register(nameof(ToggleSidebarCommand), typeof(ICommand), typeof(HeaderControl), new PropertyMetadata(null));

    public static readonly DependencyProperty ShowNotificationsCommandProperty =
        DependencyProperty.Register(nameof(ShowNotificationsCommand), typeof(ICommand), typeof(HeaderControl), new PropertyMetadata(null));

    public HeaderControl()
    {
        InitializeComponent();
    }

    public string ScreenTitle { get => (string)GetValue(ScreenTitleProperty); set => SetValue(ScreenTitleProperty, value); }
    public IEnumerable? Breadcrumbs { get => (IEnumerable?)GetValue(BreadcrumbsProperty); set => SetValue(BreadcrumbsProperty, value); }
    public string GlobalSearchText { get => (string)GetValue(GlobalSearchTextProperty); set => SetValue(GlobalSearchTextProperty, value); }
    public int UnreadNotifications { get => (int)GetValue(UnreadNotificationsProperty); set => SetValue(UnreadNotificationsProperty, value); }
    public string AdminDisplayName { get => (string)GetValue(AdminDisplayNameProperty); set => SetValue(AdminDisplayNameProperty, value); }
    public string AdminRoleTitle { get => (string)GetValue(AdminRoleTitleProperty); set => SetValue(AdminRoleTitleProperty, value); }
    public string UserInitials { get => (string)GetValue(UserInitialsProperty); set => SetValue(UserInitialsProperty, value); }
    public ICommand? ToggleSidebarCommand { get => (ICommand?)GetValue(ToggleSidebarCommandProperty); set => SetValue(ToggleSidebarCommandProperty, value); }
    public ICommand? ShowNotificationsCommand { get => (ICommand?)GetValue(ShowNotificationsCommandProperty); set => SetValue(ShowNotificationsCommandProperty, value); }
}
