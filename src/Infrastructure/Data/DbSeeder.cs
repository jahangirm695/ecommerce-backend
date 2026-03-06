using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if data already exists
        if (await context.Users.AnyAsync())
            return;

        // Seed Admin User
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@ecommerce.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FirstName = "Admin",
            LastName = "User",
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Seed Customer User
        var customerUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "customer@ecommerce.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer123!"),
            FirstName = "John",
            LastName = "Doe",
            Role = "Customer",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(adminUser, customerUser);

        // Seed Products
        var products = new List<Product>
        {
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "MacBook Pro 16\"",
                Description = "Apple M3 Max chip, 36GB RAM, 1TB SSD",
                Price = 2499.99m,
                StockQuantity = 15,
                Category = "Electronics",
                ImageUrl = "https://example.com/macbook.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "iPhone 15 Pro",
                Description = "256GB, Titanium, A17 Pro chip",
                Price = 1099.99m,
                StockQuantity = 50,
                Category = "Electronics",
                ImageUrl = "https://example.com/iphone.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Sony WH-1000XM5",
                Description = "Premium noise-canceling wireless headphones",
                Price = 399.99m,
                StockQuantity = 30,
                Category = "Electronics",
                ImageUrl = "https://example.com/headphones.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "iPad Air",
                Description = "11-inch, M2 chip, 128GB",
                Price = 599.99m,
                StockQuantity = 25,
                Category = "Electronics",
                ImageUrl = "https://example.com/ipad.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Samsung Galaxy Watch 6",
                Description = "Smart watch with health tracking",
                Price = 299.99m,
                StockQuantity = 40,
                Category = "Wearables",
                ImageUrl = "https://example.com/watch.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Dell XPS 13",
                Description = "13th Gen Intel Core i7, 16GB RAM, 512GB SSD",
                Price = 1299.99m,
                StockQuantity = 20,
                Category = "Electronics",
                ImageUrl = "https://example.com/dell.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Logitech MX Master 3S",
                Description = "Wireless performance mouse",
                Price = 99.99m,
                StockQuantity = 100,
                Category = "Accessories",
                ImageUrl = "https://example.com/mouse.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Mechanical Keyboard RGB",
                Description = "Cherry MX switches, RGB backlight",
                Price = 149.99m,
                StockQuantity = 60,
                Category = "Accessories",
                ImageUrl = "https://example.com/keyboard.jpg",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Products.AddRange(products);

        await context.SaveChangesAsync();
    }
}
