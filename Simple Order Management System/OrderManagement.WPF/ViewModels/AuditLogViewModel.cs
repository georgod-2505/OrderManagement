using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Interfaces;
using Serilog;
using System.Collections.ObjectModel;

namespace OrderManagement.WPF.ViewModels
{

    public partial class AuditLogViewModel : BaseViewModel
    {
        private readonly IAuditLogService _auditLogService;

        [ObservableProperty]
        private ObservableCollection<AuditLogDto> _logs = new();

        [ObservableProperty]
        private bool _showFailuresOnly;

        [ObservableProperty]
        private string _filterText = string.Empty;

        private IEnumerable<AuditLogDto> _allLogs = new List<AuditLogDto>();

        public AuditLogViewModel(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            try
            {
                var logs = await _auditLogService.GetAllAsync();

                _allLogs = logs.Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    Action = a.Action,
                    Entity = a.Entity,
                    Details = a.Details,
                    IsFailure = a.IsFailure,
                    Timestamp = a.Timestamp,
                    Username = a.User?.Username ?? "system"
                }).ToList();

                ApplyFilter();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to load audit logs: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            await LoadAsync();
        }

        [RelayCommand]
        private void ApplyFilter()
        {
            var filtered = _allLogs.AsEnumerable();

            if (ShowFailuresOnly)
                filtered = filtered.Where(l => l.IsFailure);

            if (!string.IsNullOrWhiteSpace(FilterText))
                filtered = filtered.Where(l =>
                    l.Action.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
                    l.Entity.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
                    l.Details.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
                    l.Username.Contains(FilterText, StringComparison.OrdinalIgnoreCase));

            Logs = new ObservableCollection<AuditLogDto>(filtered);
        }

        partial void OnShowFailuresOnlyChanged(bool value) => ApplyFilter();
        partial void OnFilterTextChanged(string value) => ApplyFilter();
    }
}