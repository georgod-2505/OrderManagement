# Order Management System

A WPF desktop application built as a portfolio project demonstrating 
clean architecture, Entity Framework Core, and MVVM.

---

## Tech stack

| Technology | Purpose |
|---|---|
| .NET 9 / WPF | Desktop UI |
| Entity Framework Core 9 | ORM and migrations |
| SQLite | Embedded database |
| CommunityToolkit.Mvvm | MVVM source generators |
| BCrypt.Net-Next | Password hashing |
| Serilog | File-based logging |

---

## Architecture

Four-layer clean architecture — dependencies flow inward only:
Domain → Application → Infrastructure → WPF

- **Domain** — entities, enums, interfaces
- **Application** — DTOs, service interfaces  
- **Infrastructure** — EF Core, service implementations, seeder
- **WPF** — views, viewmodels, DI wiring

---

## Getting started

1. Clone the repository
2. Open `OrderManagement.sln` in Visual Studio 2022
3. Set `OrderManagement.WPF` as startup project
4. Press **F5** — database is created and seeded automatically

### Default credentials

| Username | Password | Role |
|---|---|---|
| admin | Admin123! | Admin |
| sales1 | Sales123! | Salesperson |
| viewer1 | Viewer123! | Viewerperson |
---

## Features

- Product and customer CRUD
- Orders with multiple order lines and stock management
- Order status workflow (Draft → Confirmed → Shipped → Delivered)
- Reports — all orders by customer with total value
- Role-based UI (Admin / Salesperson / Viewer)
- Audit log with failure highlighting

---

## License

MIT
