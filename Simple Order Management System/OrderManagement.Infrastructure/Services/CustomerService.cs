using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Infrastructure.Data;

namespace OrderManagement.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public CustomerService(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address,
                IsActive = c.IsActive
            })
            .ToListAsync();
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var c = await _context.Customers.FindAsync(id);
        if (c is null) return null;

        return new CustomerDto
        {
            Id = c.Id,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Email = c.Email,
            Phone = c.Phone,
            Address = c.Address,
            IsActive = c.IsActive
        };
    }

    public async Task AddAsync(CustomerDto dto)
    {
        var customer = new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            IsActive = dto.IsActive
        };

        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Create", "Customer",
            $"Added customer '{customer.FirstName} {customer.LastName}'");
    }

    public async Task UpdateAsync(CustomerDto dto)
    {
        var customer = await _context.Customers.FindAsync(dto.Id);
        if (customer is null) return;

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;
        customer.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Update", "Customer",
            $"Updated customer '{customer.FirstName} {customer.LastName}'");
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null) return;

        var hasOrders = await _context.Orders.AnyAsync(o => o.CustomerId == id);
        if (hasOrders)
        {
            await _auditService.LogAsync("Delete", "Customer",
                $"Blocked deletion of customer '{customer.FullName}' — has existing orders",
                isFailure: true);
            throw new InvalidOperationException(
                $"Cannot delete customer '{customer.FullName}' because they have existing orders.");
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        await _auditService.LogAsync("Delete", "Customer",
            $"Deleted customer '{customer.FullName}'");
    }
}