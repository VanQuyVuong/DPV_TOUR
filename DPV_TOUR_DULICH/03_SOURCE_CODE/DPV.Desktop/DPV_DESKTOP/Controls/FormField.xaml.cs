using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace DPV_DESKTOP.Controls;

[ContentProperty(nameof(FieldContent))]
public partial class FormField : UserControl
{
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(FormField), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IsRequiredProperty =
        DependencyProperty.Register(nameof(IsRequired), typeof(bool), typeof(FormField), new PropertyMetadata(false));

    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(FormField), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty FieldContentProperty =
        DependencyProperty.Register(nameof(FieldContent), typeof(object), typeof(FormField), new PropertyMetadata(null));

    public FormField()
    {
        InitializeComponent();
    }

    public string Label { get => (string)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    public bool IsRequired { get => (bool)GetValue(IsRequiredProperty); set => SetValue(IsRequiredProperty, value); }
    public string HelperText { get => (string)GetValue(HelperTextProperty); set => SetValue(HelperTextProperty, value); }
    public object? FieldContent { get => GetValue(FieldContentProperty); set => SetValue(FieldContentProperty, value); }
}
