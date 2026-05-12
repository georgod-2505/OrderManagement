using OrderManagement.WPF.ViewModels;
using System.Windows.Controls;

namespace OrderManagement.WPF.Views
{
    /// <summary>
    /// Interaction logic for ProductsView.xaml
    /// </summary>

    public partial class ProductsView : UserControl
    {
        public ProductsView()
        {
            InitializeComponent();
            Loaded += async (s, e) =>
            {
                if (DataContext is ProductsViewModel vm)
                    await vm.LoadAsync();
            };
        }
    }
}