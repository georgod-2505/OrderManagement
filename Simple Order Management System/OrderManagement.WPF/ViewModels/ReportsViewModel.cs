using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using System.Collections.ObjectModel;

namespace OrderManagement.WPF.ViewModels
{

    public partial class ReportsViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;

        [ObservableProperty]
        private ObservableCollection<CustomerDto> _customers = new();

        [ObservableProperty]
        private CustomerDto? _selectedCustomer;

        [ObservableProperty]
        private ObservableCollection<OrderDto> _customerOrders = new();

        [ObservableProperty]
        private decimal _totalValue;

        [ObservableProperty]
        private bool _hasResults;

        [ObservableProperty]
        private int _orderCount;

        public ReportsViewModel(IOrderService orderService, ICustomerService customerService)
        {
            _orderService = orderService;
            _customerService = customerService;
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            try
            {
                var customers = await _customerService.GetAllAsync();
                Customers = new ObservableCollection<CustomerDto>(customers);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load customers: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RunReportAsync()
        {
            if (SelectedCustomer is null) return;

            IsBusy = true;
            ErrorMessage = string.Empty;
            HasResults = false;
            try
            {
                var orders = await _orderService
                    .GetOrdersByCustomerAsync(SelectedCustomer.Id);

                var total = await _orderService
                    .GetTotalValueByCustomerAsync(SelectedCustomer.Id);

                CustomerOrders = new ObservableCollection<OrderDto>(orders);
                TotalValue = total;
                OrderCount = CustomerOrders.Count;
                HasResults = true;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load report: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ClearReport()
        {
            SelectedCustomer = null;
            CustomerOrders = new ObservableCollection<OrderDto>();
            TotalValue = 0;
            OrderCount = 0;
            HasResults = false;
            ErrorMessage = string.Empty;
        }
    }
}