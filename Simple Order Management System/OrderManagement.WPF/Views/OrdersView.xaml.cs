using OrderManagement.WPF.ViewModels;
using System.Windows.Controls;

namespace OrderManagement.WPF.Views
{

    public partial class OrdersView : UserControl
    {
        public OrdersView()
        {
            InitializeComponent();
            Loaded += async (s, e) =>
            {
                if (DataContext is OrdersViewModel vm)
                    await vm.LoadAsync();
            };
        }
    }
}