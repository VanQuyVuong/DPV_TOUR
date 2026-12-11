using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace DPV_DESKTOP.Converters;

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var flag = value is bool b && b;
        if (Invert) flag = !flag;
        return flag ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is Visibility v && (Invert ? v != Visibility.Visible : v == Visibility.Visible);
}

public sealed class StringNotEmptyToVisibilityConverter : IValueConverter
{
    public bool Invert { get; set; }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var hasText = !string.IsNullOrWhiteSpace(value?.ToString());
        if (Invert) hasText = !hasText;
        return hasText ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class CountToVisibilityConverter : IValueConverter
{
    public bool ShowWhenZero { get; set; }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var count = value is int i ? i : 0;
        var visible = ShowWhenZero ? count == 0 : count > 0;
        return visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class InverseBoolConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}

public sealed class SidebarWidthConverter : IValueConverter
{
    public double ExpandedWidth { get; set; } = 256;
    public double CollapsedWidth { get; set; } = 72;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool isCollapsed && isCollapsed ? CollapsedWidth : ExpandedWidth;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class IconKeyToGeometryConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value as string;
        if (string.IsNullOrWhiteSpace(key))
            return null;

        return Application.Current?.TryFindResource(key) as Geometry;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class StatusToneToBrushConverter : IValueConverter
{
    public string Part { get; set; } = "Background"; // Background | Foreground | Dot

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var tone = (value?.ToString() ?? "Neutral").Trim().ToUpperInvariant();
        var (bg, fg, dot) = tone switch
        {
            "SUCCESS" or "HOAT_DONG" or "ACTIVE" or "DA_DUYET" or "CONG_KHAI" or "CHINH_THUC" =>
                ("#E7F8EE", "#15803D", "#16A34A"),
            "WARNING" or "CHO_DUYET" or "CHO_PHE_DUYET" or "PENDING" =>
                ("#FEF3C7", "#B45309", "#F59E0B"),
            "ERROR" or "DANGER" or "DA_KHOA" or "LOCKED" or "TU_CHOI" or "REJECTED" =>
                ("#FEE2E2", "#B91C1C", "#DC2626"),
            "INFO" or "PRIMARY" or "QUAN_LY_TONG" or "TRUONG_BAN" =>
                ("#EAF3FF", "#0050CC", "#0066FF"),
            "TEAL" or "HDV" or "GUIDE" =>
                ("#E0F7FA", "#006879", "#00C7E6"),
            "DARK" or "ADMIN" =>
                ("#121B2E", "#FFFFFF", "#00C7E6"),
            _ =>
                ("#F1F5F9", "#475569", "#94A3B8")
        };

        var hex = Part.Equals("Foreground", StringComparison.OrdinalIgnoreCase)
            ? fg
            : Part.Equals("Dot", StringComparison.OrdinalIgnoreCase)
                ? dot
                : bg;

        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class PercentToWidthConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Length >= 2
            && values[0] is double percent
            && values[1] is double containerWidth
            && containerWidth > 0)
        {
            var clamped = Math.Clamp(percent, 0, 100);
            return containerWidth * (clamped / 100.0);
        }

        return 0.0;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => Array.Empty<object>();
}
