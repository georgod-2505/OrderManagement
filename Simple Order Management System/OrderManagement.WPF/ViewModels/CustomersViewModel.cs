using CommunityToolkit.Mvvm.ComponentModel; 
using CommunityToolkit.Mvvm.Input;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.WPF.Helpers;
using System.Collections.ObjectModel;
using System.Windows;

namespace OrderManagement.WPF.ViewModels
{

    public partial class CustomersViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;

        [ObservableProperty]
        private ObservableCollection<CustomerDto> _customers = new();

        [ObservableProperty]
        private CustomerDto? _selectedCustomer;

        [ObservableProperty]
        private bool _isDialogOpen;

        [ObservableProperty]
        private CustomerDto _editingCustomer = new();

        [ObservableProperty]
        private bool _isEditing;
        public bool IsNotViewer => !CurrentSession.Instance.IsViewer;
        public bool CanEditOrDelete => SelectedCustomer is not null;

        public CustomersViewModel(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            try
            {
                var customers = await _customerService.GetAllAsync();
                Customers = new ObservableCollection<CustomerDto>(customers);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading customers: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void OpenAddDialog()
        {
            EditingCustomer = new CustomerDto();
            IsEditing = false;
            IsDialogOpen = true;
        }

        [RelayCommand]
        private void OpenEditDialog()
        {
            if (SelectedCustomer != null)
            {
                IsEditing = true;
                EditingCustomer = new CustomerDto
                {
                    Id = SelectedCustomer.Id,
                    FirstName = SelectedCustomer.FirstName,
                    LastName = SelectedCustomer.LastName,
                    Email = SelectedCustomer.Email,
                    Phone = SelectedCustomer.Phone,
                    Address = SelectedCustomer.Address,
                    IsActive = SelectedCustomer.IsActive
                };
                IsDialogOpen = true;
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(EditingCustomer.FirstName) ||
                string.IsNullOrWhiteSpace(EditingCustomer.LastName))
            {
                MessageBox.Show("First and last name are required.",
                    "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsBusy = true;
            try
            {
                if (IsEditing)
                    await _customerService.UpdateAsync(EditingCustomer);
                else
                    await _customerService.AddAsync(EditingCustomer);

                IsDialogOpen = false;
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving customer: {ex.Message}",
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
            if (SelectedCustomer is null) return;

            var result = MessageBox.Show($"Are you sure you want to delete {SelectedCustomer.FirstName} {SelectedCustomer.LastName}?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            IsBusy = true;
            try
            {
                await _customerService.DeleteAsync(SelectedCustomer.Id);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting customer: {ex.Message}",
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
            EditingCustomer = new CustomerDto();
        }
        partial void OnSelectedCustomerChanged(CustomerDto? value)
        {
            OnPropertyChanged(nameof(CanEditOrDelete));
        }
    }
}