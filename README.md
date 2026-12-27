# E-Commerce Web Application

A collaborative ASP.NET Core MVC e-commerce web application built with Entity Framework Core and ASP.NET Core Identity, targeting **.NET 10 (`net10.0`)**.

## Tech Stack

- **Framework:** ASP.NET Core MVC (`net10.0`)
- **ORM / Database:** Entity Framework Core 10 + SQL Server (`localhost\SQLEXPRESS` / LocalDB)
- **Authentication:** ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`)
- **IDE / Tools:** Visual Studio, VS Code, .NET 10 SDK, Git / GitHub

## Project Structure

```text
E-Commerce web application/
├── E-Commerce web application.slnx
└── E-Commerce web application/
    ├── Controllers/        # Account, Cart, Checkout, Home, Orders
    ├── Data/               # AppDbContext, DbInitializer
    ├── Migrations/         # EF Core migrations (InitialCreate)
    ├── Models/             # ApplicationUser, Category, Product, Order, OrderItem, OrderStatus, ShoppingCartItem
    ├── ViewModels/         # Login, Register, Cart, Checkout view models
    ├── Views/              # Razor views
    ├── wwwroot/            # Static assets
    ├── appsettings.json    # Configuration & connection strings
    ├── Program.cs          # App startup & middleware pipeline
    └── E-Commerce web application.csproj
