using E_Commerce_web_application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_web_application.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = serviceProvider.GetRequiredService<AppDbContext>();

        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Unable to create the '{role}' role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                }
            }
        }

        const string adminEmail = "admin@ecommerce.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            var adminPassword = Environment.GetEnvironmentVariable("ECOMMERCE_ADMIN_PASSWORD");
            if (!string.IsNullOrWhiteSpace(adminPassword))
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Store Administrator",
                    EmailConfirmed = true
                };

                var userResult = await userManager.CreateAsync(adminUser, adminPassword);
                if (!userResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Unable to create the initial admin account: {string.Join(", ", userResult.Errors.Select(error => error.Description))}");
                }
            }
        }

        if (adminUser is not null && !await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Unable to assign the initial admin account to the Admin role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
            }
        }

        if (!await dbContext.Categories.AnyAsync() && !await dbContext.Products.AnyAsync())
        {
            var electronics = new Category
            {
                Name = "Electronics",
                Slug = "electronics",
                Description = "Everyday electronics and accessories"
            };

            var home = new Category
            {
                Name = "Home & Office",
                Slug = "home-office",
                Description = "Useful products for home and office spaces"
            };

            dbContext.Categories.AddRange(electronics, home);
            dbContext.Products.AddRange(
                new Product
                {
                    Name = "Wireless Headphones",
                    Slug = "wireless-headphones",
                    Description = "Comfortable wireless headphones for everyday listening.",
                    Price = 79.99m,
                    StockQuantity = 25,
                    Category = electronics
                },
                new Product
                {
                    Name = "Desk Organizer",
                    Slug = "desk-organizer",
                    Description = "A compact organizer for a tidy workspace.",
                    Price = 24.99m,
                    StockQuantity = 40,
                    Category = home
                });

            await dbContext.SaveChangesAsync();
        }
    }
}
