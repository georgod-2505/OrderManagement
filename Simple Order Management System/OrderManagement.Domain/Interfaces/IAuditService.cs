namespace OrderManagement.Domain.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(string action, string entity, string details, int? userId = null, bool isFailure = false);
    }
}
