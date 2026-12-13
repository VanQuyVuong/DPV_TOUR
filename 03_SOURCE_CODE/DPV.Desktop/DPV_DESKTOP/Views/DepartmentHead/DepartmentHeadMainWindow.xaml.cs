using System.Windows;
using DPV_DESKTOP.ViewModels.DepartmentHead;

namespace DPV_DESKTOP.Views.DepartmentHead;

public partial class DepartmentHeadMainWindow : Window
{
    public DepartmentHeadMainWindow()
    {
        InitializeComponent();
        DataContext = new DepartmentHeadMainViewModel();
    }
}
