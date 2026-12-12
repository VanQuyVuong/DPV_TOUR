using System.Windows;
using DPV_DESKTOP.ViewModels.Manager;

namespace DPV_DESKTOP.Views.Manager;

public partial class ManagerMainWindow : Window
{
    public ManagerMainWindow()
    {
        InitializeComponent();
        DataContext = new ManagerMainViewModel();
    }
}
