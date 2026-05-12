using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Data.Seed
{

    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            await context.Database.MigrateAsync();

            if (await context.Roles.AnyAsync()) return;

            var roles = new List<Role>
        {
            new() { Name = "Admin",       Description = "Full access to all features" },
            new() { Name = "Salesperson", Description = "Can create and manage orders" },
            new() { Name = "Viewer",      Description = "Read-only access" }
        };
            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();

            var adminRole = roles[0];
            var salesRole = roles[1];
            var viewerRole = roles[2];

            var users = new List<User>
        {
            new()
            {
                Username = "admin",
                Email = "admin@orders.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                RoleId = adminRole.Id
            },
            new()
            {
                Username = "sales1",
                Email = "sales1@orders.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Sales123!"),
                RoleId = salesRole.Id
            },
            new()
            {
                Username = "viewer1",
                Email = "viewer1@simple.user",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Viewer123!"),
                RoleId = viewerRole.Id
            }
        };
            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();

            var customers = new List<Customer>
        {
            new() { FirstName = "Anna",  LastName = "Müller",  Email = "anna.mueller@example.de",  Phone = "+49 157 1234567" },
            new() { FirstName = "Klaus", LastName = "Schmidt", Email = "k.schmidt@example.de",      Phone = "+49 157 1231234" },
            new() { FirstName = "Maria", LastName = "Weber",   Email = "m.weber@example.de",        Phone = "+49 157 9999999" }
        };
            await context.Customers.AddRangeAsync(customers);

            var products = new List<Product>
        {
            new() { Name = "Laptop Pro 15",    Description = "High-performance laptop", Price = 1299.99m, Stock = 25 },
            new() { Name = "Wireless Mouse",   Description = "Ergonomic wireless mouse",Price = 39.99m,   Stock = 150 },
            new() { Name = "USB-C Hub 7-in-1", Description = "Multi-port USB-C hub",    Price = 59.99m,   Stock = 80 },
            new() { Name = "Mechanical Keyboard", Description = "TKL mechanical keyboard", Price = 119.99m, Stock = 45 },
            new() { Name = "27\" Monitor",     Description = "4K IPS display",          Price = 449.99m,  Stock = 30 }
        };
            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            var order1 = new Order
            {
                CustomerId = customers[0].Id,
                CreatedByUserId = users[1].Id,
                Status = Domain.Enums.OrderStatus.Confirmed,
                Notes = "Express delivery requested",
                OrderLines = new List<OrderLine>
            {
                new() { ProductId = products[0].Id, Quantity = 1, UnitPrice = products[0].Price },
                new() { ProductId = products[2].Id, Quantity = 2, UnitPrice = products[2].Price }
            }
            };

            var order2 = new Order
            {
                CustomerId = customers[0].Id,
                CreatedByUserId = users[1].Id,
                Status = Domain.Enums.OrderStatus.Draft,
                OrderLines = new List<OrderLine>
            {
                new() { ProductId = products[3].Id, Quantity = 1, UnitPrice = products[3].Price }
            }
            };

            var order3 = new Order
            {
                CustomerId = customers[1].Id,
                CreatedByUserId = users[0].Id,
                Status = Domain.Enums.OrderStatus.Delivered,
                OrderLines = new List<OrderLine>
            {
                new() { ProductId = products[1].Id, Quantity = 3, UnitPrice = products[1].Price },
                new() { ProductId = products[4].Id, Quantity = 1, UnitPrice = products[4].Price }
            }
            };

            await context.Orders.AddRangeAsync(order1, order2, order3);
            await context.SaveChangesAsync();
        }
    }
}