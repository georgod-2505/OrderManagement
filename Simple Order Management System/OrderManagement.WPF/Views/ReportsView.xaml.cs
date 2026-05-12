using OrderManagement.WPF.ViewModels;
using System.Windows.Controls;

namespace OrderManagement.WPF.Views;

public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
        Loaded += async (s, e) =>
        {
            if (DataContext is ReportsViewModel vm)
                await vm.LoadAsync();
        };
    }
}