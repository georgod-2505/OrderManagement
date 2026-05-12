using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.WPF.Helpers;
using System.Windows;

namespace OrderManagement.WPF.ViewModels
{

    public partial class MainViewModel : BaseViewModel
    {
        [ObservableProperty]
        private BaseViewModel _currentView;

        [ObservableProperty]
        private string _welcomeMessage = string.Empty;

        private readonly ProductsViewModel _productsViewModel;
        private readonly CustomersViewModel _customersViewModel;
        private readonly OrdersViewModel _ordersViewModel;
        private readonly ReportsViewModel _reportsViewModel;
        private readonly AuditLogViewModel _auditLogViewModel;

        public bool IsAdmin => CurrentSession.Instance.IsAdmin;
        public bool IsNotViewer => !CurrentSession.Instance.IsViewer;

        public MainViewModel(
            ProductsViewModel productsViewModel,
            CustomersViewModel customersViewModel,
            OrdersViewModel ordersViewModel,
            ReportsViewModel reportsViewModel,
            AuditLogViewModel auditLogViewModel)
        {
            _productsViewModel = productsViewModel;
            _customersViewModel = customersViewModel;
            _ordersViewModel = ordersViewModel;
            _reportsViewModel = reportsViewModel;
            _auditLogViewModel = auditLogViewModel;

            WelcomeMessage = $"Welcome, {CurrentSession.Instance.CurrentUser?.Username} " +
                             $"({CurrentSession.Instance.Role})";

            _currentView = _productsViewModel;
        }

        [RelayCommand]
        private void NavigateTo(string view)
        {
            CurrentView = view switch
            {
                "Products" => _productsViewModel,
                "Customers" => _customersViewModel,
                "Orders" => _ordersViewModel,
                "Reports" => _reportsViewModel,
                "AuditLog" => _auditLogViewModel,
                _ => _productsViewModel
            };
        }

        [RelayCommand]
        private void Logout()
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            CurrentSession.Instance.Logout();
            var loginWindow = App.Services.GetRequiredService<LoginWindow>();
            loginWindow.Show();
            System.Windows.Application.Current.Windows
                .OfType<MainWindow>()
                .FirstOrDefault()
                ?.Close();
        }
    }
}