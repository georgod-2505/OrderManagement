using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
        Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(int customerId);
        Task<decimal> GetTotalValueByCustomerAsync(int customerId);
        Task AddAsync(OrderDto dto, int createdByUserId);
        Task UpdateStatusAsync(int orderId, string status);
        Task DeleteAsync(int id);
    }
}