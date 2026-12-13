using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DPV_DESKTOP.Controls;

/// <summary>
/// Ô nhập mã OTP 6 chữ số dùng chung trên WPF Desktop:
/// hỗ trợ tự chuyển ô, Backspace lùi ô và dán (Ctrl+V) chuỗi 6 chữ số.
/// </summary>
public partial class AuthOtpInput : UserControl
{
    private readonly TextBox[] _boxes;
    private bool _isSyncing;

    public static readonly DependencyProperty OtpCodeProperty =
        DependencyProperty.Register(
            nameof(OtpCode),
            typeof(string),
            typeof(AuthOtpInput),
            new FrameworkPropertyMetadata(
                string.Empty,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                OnOtpCodeChanged));

    public AuthOtpInput()
    {
        InitializeComponent();
        _boxes = [Box0, Box1, Box2, Box3, Box4, Box5];

        foreach (var box in _boxes)
        {
            DataObject.AddPastingHandler(box, OnBoxPasting);
        }
    }

    public string OtpCode
    {
        get => (string)GetValue(OtpCodeProperty);
        set => SetValue(OtpCodeProperty, value);
    }

    private static void OnOtpCodeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not AuthOtpInput control || control._isSyncing)
            return;

        var digits = new string((e.NewValue as string ?? string.Empty).Where(char.IsDigit).Take(6).ToArray());
        control._isSyncing = true;
        try
        {
            for (var i = 0; i < control._boxes.Length; i++)
            {
                control._boxes[i].Text = i < digits.Length ? digits[i].ToString() : string.Empty;
            }
        }
        finally
        {
            control._isSyncing = false;
        }
    }

    private void Box_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void Box_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isSyncing || sender is not TextBox box)
            return;

        var index = Array.IndexOf(_boxes, box);
        SyncPropertyFromBoxes();

        if (!string.IsNullOrEmpty(box.Text) && index >= 0 && index < _boxes.Length - 1)
        {
            _boxes[index + 1].Focus();
            _boxes[index + 1].SelectAll();
        }
    }

    private void Box_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (sender is not TextBox box)
            return;

        var index = Array.IndexOf(_boxes, box);
        if (index < 0)
            return;

        if (e.Key == Key.Back && string.IsNullOrEmpty(box.Text) && index > 0)
        {
            _boxes[index - 1].Text = string.Empty;
            _boxes[index - 1].Focus();
            SyncPropertyFromBoxes();
            e.Handled = true;
        }
        else if (e.Key == Key.Left && index > 0)
        {
            _boxes[index - 1].Focus();
            e.Handled = true;
        }
        else if (e.Key == Key.Right && index < _boxes.Length - 1)
        {
            _boxes[index + 1].Focus();
            e.Handled = true;
        }
    }

    private void OnBoxPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (!e.DataObject.GetDataPresent(DataFormats.Text))
        {
            e.CancelCommand();
            return;
        }

        var pasted = e.DataObject.GetData(DataFormats.Text) as string ?? string.Empty;
        var digits = new string(pasted.Where(char.IsDigit).Take(6).ToArray());
        e.CancelCommand();

        if (digits.Length == 0)
            return;

        _isSyncing = true;
        try
        {
            for (var i = 0; i < _boxes.Length; i++)
            {
                _boxes[i].Text = i < digits.Length ? digits[i].ToString() : string.Empty;
            }
            OtpCode = digits;
        }
        finally
        {
            _isSyncing = false;
        }

        var focusIdx = Math.Min(digits.Length, _boxes.Length - 1);
        _boxes[focusIdx].Focus();
    }

    private void SyncPropertyFromBoxes()
    {
        _isSyncing = true;
        try
        {
            OtpCode = string.Concat(_boxes.Select(b => b.Text.Trim()));
        }
        finally
        {
            _isSyncing = false;
        }
    }
}
