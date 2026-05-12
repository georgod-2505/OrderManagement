    using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.WPF.Helpers;
using System.Collections.ObjectModel;
using System.Windows;

namespace OrderManagement.WPF.ViewModels
{

    public partial class OrdersViewModel : BaseViewModel
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;

        [ObservableProperty]
        private ObservableCollection<OrderDto> _orders = new();

        [ObservableProperty]
        private OrderDto? _selectedOrder;

        [ObservableProperty]
        private bool _isDialogOpen;

        [ObservableProperty]
        private bool _isDetailOpen;

        // New order state
        [ObservableProperty]
        private ObservableCollection<CustomerDto> _customers = new();

        [ObservableProperty]
        private ObservableCollection<ProductDto> _products = new();

        [ObservableProperty]
        private CustomerDto? _selectedCustomer;

        [ObservableProperty]
        private ProductDto? _selectedProduct;

        [ObservableProperty]
        private int _selectedQuantity = 1;

        [ObservableProperty]
        private string _orderNotes = string.Empty;

        [ObservableProperty]
        private ObservableCollection<OrderLineDto> _newOrderLines = new();

        public decimal NewOrderTotal => NewOrderLines.Sum(l => l.LineTotal);

        public bool IsAdmin => CurrentSession.Instance.IsAdmin;
        public bool IsNotViewer => !CurrentSession.Instance.IsViewer;
        public bool CanEditOrDelete => SelectedOrder is not null;

        public OrdersViewModel(
            IOrderService orderService,
            ICustomerService customerService,
            IProductService productService)
        {
            _orderService = orderService;
            _customerService = customerService;
            _productService = productService;
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            try
            {
                var orders = await _orderService.GetAllAsync();
                Orders = new ObservableCollection<OrderDto>(orders);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load orders: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task OpenAddDialog()
        {
            IsBusy = true;
            try
            {
                var customers = await _customerService.GetAllAsync();
                var products = await _productService.GetAllAsync();

                Customers = new ObservableCollection<CustomerDto>(
                    customers.Where(c => c.IsActive));
                Products = new ObservableCollection<ProductDto>(
                    products.Where(p => p.IsActive));

                SelectedCustomer = null;
                SelectedProduct = null;
                SelectedQuantity = 1;
                OrderNotes = string.Empty;
                NewOrderLines = new ObservableCollection<OrderLineDto>();

                IsDialogOpen = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void AddOrderLine()
        {
            if (SelectedProduct is null)
            {
                MessageBox.Show("Please select a product.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedQuantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedQuantity > SelectedProduct.Stock)
            {
                MessageBox.Show(
                    $"Not enough stock. Available: {SelectedProduct.Stock}",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // If product already in lines, just increase quantity
            var existing = NewOrderLines
                .FirstOrDefault(l => l.ProductId == SelectedProduct.Id);

            if (existing is not null)
            {
                var index = NewOrderLines.IndexOf(existing);
                NewOrderLines[index] = new OrderLineDto
                {
                    ProductId = existing.ProductId,
                    ProductName = existing.ProductName,
                    Quantity = existing.Quantity + SelectedQuantity,
                    UnitPrice = existing.UnitPrice
                };
            }
            else
            {
                NewOrderLines.Add(new OrderLineDto
                {
                    ProductId = SelectedProduct.Id,
                    ProductName = SelectedProduct.Name,
                    Quantity = SelectedQuantity,
                    UnitPrice = SelectedProduct.Price
                });
            }

            OnPropertyChanged(nameof(NewOrderTotal));
            SelectedQuantity = 1;
        }

        [RelayCommand]
        private void RemoveOrderLine(OrderLineDto line)
        {
            NewOrderLines.Remove(line);
            OnPropertyChanged(nameof(NewOrderTotal));
        }

        [RelayCommand]
        private async Task SaveOrderAsync()
        {
            if (SelectedCustomer is null)
            {
                MessageBox.Show("Please select a customer.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!NewOrderLines.Any())
            {
                MessageBox.Show("Please add at least one product.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsBusy = true;
            try
            {
                var orderDto = new OrderDto
                {
                    CustomerId = SelectedCustomer.Id,
                    Notes = OrderNotes,
                    OrderLines = NewOrderLines.ToList()
                };

                var userId = CurrentSession.Instance.CurrentUser!.Id;
                await _orderService.AddAsync(orderDto, userId);

                IsDialogOpen = false;
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating order: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ViewDetail()
        {
            if (SelectedOrder is null) return;
            IsDetailOpen = true;
        }

        [RelayCommand]
        private async Task UpdateStatusAsync(string status)
        {
            if (SelectedOrder is null) return;

            IsBusy = true;
            try
            {
                await _orderService.UpdateStatusAsync(SelectedOrder.Id, status);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating status: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (SelectedOrder is null) return;

            var result = MessageBox.Show(
                $"Delete order #{SelectedOrder.Id}?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            IsBusy = true;
            try
            {
                await _orderService.DeleteAsync(SelectedOrder.Id);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting order: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void CancelDialog()
        {
            IsDialogOpen = false;
            IsDetailOpen = false;
            NewOrderLines = new ObservableCollection<OrderLineDto>();
        }

        partial void OnSelectedOrderChanged(OrderDto? value)
        {
            OnPropertyChanged(nameof(CanEditOrDelete));
        }
    }
}