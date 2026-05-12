using System.Windows;
using System.Windows.Controls;

namespace OrderManagement.WPF.Views
{
    /// <summary>
    /// Interaction logic for CustomersView.xaml
    /// </summary>
    public partial class CustomersView : UserControl
    {
        public CustomersView()
        {
            InitializeComponent();
            Loaded += async (s, e) =>
            {
                if (DataContext is ViewModels.CustomersViewModel vm)
                {
                    await vm.LoadAsync();
                }
            };
        }
    }
}   
