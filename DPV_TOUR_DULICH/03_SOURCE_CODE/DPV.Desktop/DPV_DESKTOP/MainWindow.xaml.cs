using System.Windows;
using DPV_DESKTOP.ViewModels;

namespace DPV_DESKTOP;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
