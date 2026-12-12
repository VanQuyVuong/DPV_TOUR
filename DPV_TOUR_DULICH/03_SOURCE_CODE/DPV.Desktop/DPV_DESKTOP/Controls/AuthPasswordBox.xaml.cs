using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DPV_DESKTOP.Controls;

/// <summary>
/// Ô nhập mật khẩu dùng chung hỗ trợ Show/Hide và TwoWay Binding theo MVVM.
/// Chỉ xử lý đồng bộ hiển thị control, không chứa logic nghiệp vụ.
/// </summary>
public partial class AuthPasswordBox : UserControl
{
    private bool _isUpdating;

    public static readonly DependencyProperty PasswordProperty =
        DependencyProperty.Register(
            nameof(Password),
            typeof(string),
            typeof(AuthPasswordBox),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnPasswordPropertyChanged));

    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(
            nameof(Placeholder),
            typeof(string),
            typeof(AuthPasswordBox),
            new PropertyMetadata("Nhập mật khẩu"));

    public static readonly DependencyProperty IsPasswordVisibleProperty =
        DependencyProperty.Register(
            nameof(IsPasswordVisible),
            typeof(bool),
            typeof(AuthPasswordBox),
            new PropertyMetadata(false, OnIsPasswordVisibleChanged));

    public static readonly DependencyProperty HasErrorProperty =
        DependencyProperty.Register(
            nameof(HasError),
            typeof(bool),
            typeof(AuthPasswordBox),
            new PropertyMetadata(false, OnVisualBorderStateChanged));

    public AuthPasswordBox()
    {
        InitializeComponent();
    }

    public string Password
    {
        get => (string)GetValue(PasswordProperty);
        set => SetValue(PasswordProperty, value);
    }

    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public bool IsPasswordVisible
    {
        get => (bool)GetValue(IsPasswordVisibleProperty);
        set => SetValue(IsPasswordVisibleProperty, value);
    }

    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not AuthPasswordBox control || control._isUpdating)
            return;

        control._isUpdating = true;
        try
        {
            var newValue = e.NewValue as string ?? string.Empty;
            if (control.HiddenPasswordBox.Password != newValue)
            {
                control.HiddenPasswordBox.Password = newValue;
            }
        }
        finally
        {
            control._isUpdating = false;
        }
    }

    private static void OnIsPasswordVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not AuthPasswordBox control)
            return;

        var visible = e.NewValue is bool b && b;
        control.ToggleLabel.Text = visible ? "Ẩn" : "Hiện";
        if (!visible && control.HiddenPasswordBox.Password != control.Password)
        {
            control._isUpdating = true;
            try
            {
                control.HiddenPasswordBox.Password = control.Password ?? string.Empty;
            }
            finally
            {
                control._isUpdating = false;
            }
        }
    }

    private static void OnVisualBorderStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AuthPasswordBox control)
        {
            control.UpdateBorderBrush(control.IsKeyboardFocusWithin);
        }
    }

    private void HiddenPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_isUpdating)
            return;

        _isUpdating = true;
        try
        {
            Password = HiddenPasswordBox.Password;
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private void ToggleButton_Click(object sender, RoutedEventArgs e)
    {
        IsPasswordVisible = !IsPasswordVisible;
        if (IsPasswordVisible)
        {
            VisibleTextBox.Focus();
            VisibleTextBox.CaretIndex = VisibleTextBox.Text.Length;
        }
        else
        {
            HiddenPasswordBox.Focus();
        }
    }

    private void Input_GotKeyboardFocus(object sender, RoutedEventArgs e)
        => UpdateBorderBrush(true);

    private void Input_LostKeyboardFocus(object sender, RoutedEventArgs e)
        => UpdateBorderBrush(false);

    private void UpdateBorderBrush(bool focused)
    {
        if (HasError)
        {
            OuterBorder.BorderBrush = (Brush)FindResource("ErrorBrush");
        }
        else if (focused)
        {
            OuterBorder.BorderBrush = (Brush)FindResource("BrandPrimaryBrightBrush");
        }
        else
        {
            OuterBorder.BorderBrush = (Brush)FindResource("BorderStrongBrush");
        }
    }
}
