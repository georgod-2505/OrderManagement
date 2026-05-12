using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.WPF.Helpers;
using System.Collections.ObjectModel;
using System.Windows;

namespace OrderManagement.WPF.ViewModels
{

    public partial class ProductsViewModel : BaseViewModel
    {
        private readonly IProductService _productService;

        [ObservableProperty]
        private ObservableCollection<ProductDto> _products = new();

        [ObservableProperty]
        private ProductDto? _selectedProduct;

        [ObservableProperty]
        private bool _isDialogOpen;

        [ObservableProperty]
        private ProductDto _editingProduct = new();

        [ObservableProperty]
        private bool _isEditing;
        public bool IsNotViewer => !CurrentSession.Instance.IsViewer;
        public bool CanEditOrDelete => SelectedProduct is not null;
        public ProductsViewModel(IProductService productService)
        {
            _productService = productService;
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            try
            {
                var products = await _productService.GetAllAsync();
                Products = new ObservableCollection<ProductDto>(products);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load products: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void OpenAddDialog()
        {
            IsEditing = false;
            EditingProduct = new ProductDto { IsActive = true };
            IsDialogOpen = true;
        }

        [RelayCommand]
        private void OpenEditDialog()
        {
            if (SelectedProduct is null) return;
            IsEditing = true;
            EditingProduct = new ProductDto
            {
                Id = SelectedProduct.Id,
                Name = SelectedProduct.Name,
                Description = SelectedProduct.Description,
                Price = SelectedProduct.Price,
                Stock = SelectedProduct.Stock,
                IsActive = SelectedProduct.IsActive
            };
            IsDialogOpen = true;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(EditingProduct.Name))
            {
                MessageBox.Show("Product name is required.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (EditingProduct.Price < 0)
            {
                MessageBox.Show("Price cannot be negative.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsBusy = true;
            try
            {
                if (IsEditing)
                    await _productService.UpdateAsync(EditingProduct);
                else
                    await _productService.AddAsync(EditingProduct);

                IsDialogOpen = false;
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}",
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
            if (SelectedProduct is null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{SelectedProduct.Name}'?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            IsBusy = true;
            try
            {
                await _productService.DeleteAsync(SelectedProduct.Id);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting product: {ex.Message}",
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
            EditingProduct = new ProductDto();
        }
        partial void OnSelectedProductChanged(ProductDto? value)
        {
            OnPropertyChanged(nameof(CanEditOrDelete));
        }
    }
}