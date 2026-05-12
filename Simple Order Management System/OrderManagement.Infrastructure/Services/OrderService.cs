using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Infrastructure.Data;

namespace OrderManagement.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public OrderService(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.CreatedByUser)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.CreatedByUser)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order is null ? null : MapToDto(order);
    }

    // Key query — all orders for a customer with total value
    public async Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(int customerId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Customer)
            .Include(o => o.CreatedByUser)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<decimal> GetTotalValueByCustomerAsync(int customerId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .SelectMany(o => o.OrderLines)
            .SumAsync(ol => ol.Quantity * ol.UnitPrice);
    }

    public async Task AddAsync(OrderDto dto, int createdByUserId)
    {
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            CreatedByUserId = createdByUserId,
            Status = OrderStatus.Draft,
            Notes = dto.Notes,
            OrderDate = DateTime.UtcNow,
            OrderLines = dto.OrderLines.Select(ol => new OrderLine
            {
                ProductId = ol.ProductId,
                Quantity = ol.Quantity,
                UnitPrice = ol.UnitPrice
            }).ToList()
        };

        // Decrement stock for each product
        foreach (var line in order.OrderLines)
        {
            var product = await _context.Products.FindAsync(line.ProductId);
            if (product is null) continue;

            if (product.Stock < line.Quantity)
            {
                await _auditService.LogAsync("Create", "Order",
                    $"Insufficient stock for product '{product.Name}'",
                    createdByUserId, isFailure: true);
                throw new InvalidOperationException(
                    $"Insufficient stock for product '{product.Name}'. " +
                    $"Available: {product.Stock}, requested: {line.Quantity}.");
            }

            product.Stock -= line.Quantity;
        }

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Create", "Order",
            $"Created order #{order.Id} for customer {dto.CustomerId}",
            createdByUserId);
    }

    public async Task UpdateStatusAsync(int orderId, string status)
    {
        var order = await _context.Orders
            .Include(o => o.OrderLines)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null) return;

        if (!Enum.TryParse<OrderStatus>(status, out var parsedStatus))
        {
            await _auditService.LogAsync("Update", "Order",
                $"Invalid status value '{status}' for order #{orderId}",
                isFailure: true);
            throw new ArgumentException($"'{status}' is not a valid order status.");
        }

        if (parsedStatus == OrderStatus.Canceled &&
            order.Status != OrderStatus.Canceled)
        {
            foreach (var line in order.OrderLines)
            {
                var product = await _context.Products.FindAsync(line.ProductId);
                if (product is not null)
                    product.Stock += line.Quantity;
            }
        }

        order.Status = parsedStatus;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Update", "Order",
            $"Order #{orderId} status changed to '{status}'");
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderLines)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return;

        foreach (var line in order.OrderLines)
        {
            var product = await _context.Products.FindAsync(line.ProductId);
            if (product is not null)
                product.Stock += line.Quantity;
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Delete", "Order", $"Deleted order #{id}");
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        OrderDate = o.OrderDate,
        Status = o.Status.ToString(),
        Notes = o.Notes,
        CustomerId = o.CustomerId,
        CustomerFullName = $"{o.Customer.FirstName} {o.Customer.LastName}",
        CreatedByUsername = o.CreatedByUser.Username,
        OrderLines = o.OrderLines.Select(ol => new OrderLineDto
        {
            Id = ol.Id,
            ProductId = ol.ProductId,
            ProductName = ol.Product.Name,
            Quantity = ol.Quantity,
            UnitPrice = ol.UnitPrice
        }).ToList()
    };
}