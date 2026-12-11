using System.Windows;
using System.Windows.Controls;

namespace DPV_DESKTOP.Controls;

public partial class KpiStatCard : UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(KpiStatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(KpiStatCard), new PropertyMetadata("0"));

    public static readonly DependencyProperty UnitProperty =
        DependencyProperty.Register(nameof(Unit), typeof(string), typeof(KpiStatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty DeltaTextProperty =
        DependencyProperty.Register(nameof(DeltaText), typeof(string), typeof(KpiStatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(KpiStatCard), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IconKeyProperty =
        DependencyProperty.Register(nameof(IconKey), typeof(string), typeof(KpiStatCard), new PropertyMetadata("IconDashboard"));

    public static readonly DependencyProperty AccentToneProperty =
        DependencyProperty.Register(nameof(AccentTone), typeof(string), typeof(KpiStatCard), new PropertyMetadata("INFO"));

    public static readonly DependencyProperty ProgressPercentProperty =
        DependencyProperty.Register(nameof(ProgressPercent), typeof(double), typeof(KpiStatCard), new PropertyMetadata(0.0));

    public static readonly DependencyProperty HasProgressProperty =
        DependencyProperty.Register(nameof(HasProgress), typeof(bool), typeof(KpiStatCard), new PropertyMetadata(false));

    public KpiStatCard()
    {
        InitializeComponent();
    }

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Value { get => (string)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public string Unit { get => (string)GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public string DeltaText { get => (string)GetValue(DeltaTextProperty); set => SetValue(DeltaTextProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string IconKey { get => (string)GetValue(IconKeyProperty); set => SetValue(IconKeyProperty, value); }
    public string AccentTone { get => (string)GetValue(AccentToneProperty); set => SetValue(AccentToneProperty, value); }
    public double ProgressPercent { get => (double)GetValue(ProgressPercentProperty); set => SetValue(ProgressPercentProperty, value); }
    public bool HasProgress { get => (bool)GetValue(HasProgressProperty); set => SetValue(HasProgressProperty, value); }
}
