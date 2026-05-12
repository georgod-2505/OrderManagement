using Microsoft.Extensions.DependencyInjection;
using OrderManagement.WPF.ViewModels;

namespace OrderManagement.WPF.Helpers
{

    public class ViewModelLocator
    {
        public MainViewModel Main => App.Services.GetRequiredService<MainViewModel>();
        public ProductsViewModel Products => App.Services.GetRequiredService<ProductsViewModel>();
        public CustomersViewModel Customers => App.Services.GetRequiredService<CustomersViewModel>();
        public OrdersViewModel Orders => App.Services.GetRequiredService<OrdersViewModel>();
        public ReportsViewModel Reports => App.Services.GetRequiredService<ReportsViewModel>();
        public AuditLogViewModel AuditLog => App.Services.GetRequiredService<AuditLogViewModel>();
    }
}