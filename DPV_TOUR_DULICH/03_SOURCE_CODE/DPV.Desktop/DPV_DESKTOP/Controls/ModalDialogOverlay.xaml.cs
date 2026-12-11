using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DPV_DESKTOP.Models;

namespace DPV_DESKTOP.Controls;

public partial class ModalDialogOverlay : UserControl
{
    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(ModalDialogOverlay), new PropertyMetadata(false));

    public static readonly DependencyProperty DialogProperty =
        DependencyProperty.Register(nameof(Dialog), typeof(DialogRequest), typeof(ModalDialogOverlay), new PropertyMetadata(null));

    public static readonly DependencyProperty ConfirmCommandProperty =
        DependencyProperty.Register(nameof(ConfirmCommand), typeof(ICommand), typeof(ModalDialogOverlay), new PropertyMetadata(null));

    public static readonly DependencyProperty CloseCommandProperty =
        DependencyProperty.Register(nameof(CloseCommand), typeof(ICommand), typeof(ModalDialogOverlay), new PropertyMetadata(null));

    public ModalDialogOverlay()
    {
        InitializeComponent();
    }

    public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    public DialogRequest? Dialog { get => (DialogRequest?)GetValue(DialogProperty); set => SetValue(DialogProperty, value); }
    public ICommand? ConfirmCommand { get => (ICommand?)GetValue(ConfirmCommandProperty); set => SetValue(ConfirmCommandProperty, value); }
    public ICommand? CloseCommand { get => (ICommand?)GetValue(CloseCommandProperty); set => SetValue(CloseCommandProperty, value); }
}
