using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Interfaces
{

    public interface IAuditLogService
    {
        Task<IEnumerable<AuditLog>> GetAllAsync();
        Task<IEnumerable<AuditLog>> GetFailuresAsync();
        Task<IEnumerable<AuditLog>> GetByUserAsync(int userId);
    }
}