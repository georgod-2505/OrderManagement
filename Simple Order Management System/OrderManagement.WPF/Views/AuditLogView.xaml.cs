using OrderManagement.WPF.ViewModels;
using System.Windows.Controls;

namespace OrderManagement.WPF.Views
{

    public partial class AuditLogView : UserControl
    {
        public AuditLogView()
        {
            InitializeComponent();
            Loaded += async (s, e) =>
            {
                if (DataContext is AuditLogViewModel vm)
                    await vm.LoadAsync();
            };
        }
    }
}