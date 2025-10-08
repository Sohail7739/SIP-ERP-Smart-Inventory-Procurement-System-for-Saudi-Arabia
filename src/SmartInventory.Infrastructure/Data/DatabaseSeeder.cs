using Microsoft.EntityFrameworkCore;
using SmartInventory.Core.Entities;

namespace SmartInventory.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Seed Roles
        if (!await context.Roles.AnyAsync())
        {
            var roles = new[]
            {
                new Role { Name = "Admin" },
                new Role { Name = "BranchManager" },
                new Role { Name = "Storekeeper" },
                new Role { Name = "Procurement" }
            };
            context.Roles.AddRange(roles);
            await context.SaveChangesAsync();
        }

        // Seed Branches
        if (!await context.Branches.AnyAsync())
        {
            var branches = new[]
            {
                new Branch 
                { 
                    Name = "Riyadh Headquarters", 
                    City = "Riyadh", 
                    Address = "King Fahd Road, Riyadh 12345", 
                    Phone = "+966-11-123-4567",
                    IsCentral = true
                },
                new Branch 
                { 
                    Name = "Jeddah Branch", 
                    City = "Jeddah", 
                    Address = "Prince Mohammed Street, Jeddah 21432", 
                    Phone = "+966-12-234-5678",
                    IsCentral = false
                },
                new Branch 
                { 
                    Name = "Makkah Branch", 
                    City = "Makkah", 
                    Address = "Al Haramain Road, Makkah 24231", 
                    Phone = "+966-12-345-6789",
                    IsCentral = false
                }
            };
            context.Branches.AddRange(branches);
            await context.SaveChangesAsync();
        }

        // Seed Admin User
        if (!await context.Users.AnyAsync())
        {
            var adminRole = await context.Roles.FirstAsync(r => r.Name == "Admin");
            var centralBranch = await context.Branches.FirstAsync(b => b.IsCentral);

            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@smartinventory.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FullName = "System Administrator",
                RoleId = adminRole.Id,
                BranchId = centralBranch.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(adminUser);
            await context.SaveChangesAsync();
        }

        // Seed Sample Products
        if (!await context.Products.AnyAsync())
        {
            var products = new[]
            {
                new Product
                {
                    Sku = "LAPTOP-001",
                    Barcode = "1234567890123",
                    Name = "Dell Laptop XPS 13",
                    Description = "High-performance laptop for business use",
                    Category = "Electronics",
                    Unit = "Piece",
                    CostPrice = 2500.00m,
                    RetailPrice = 3200.00m,
                    ReorderThreshold = 5,
                    ReorderQuantity = 10,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Sku = "MOUSE-001",
                    Barcode = "1234567890124",
                    Name = "Wireless Mouse",
                    Description = "Ergonomic wireless mouse",
                    Category = "Electronics",
                    Unit = "Piece",
                    CostPrice = 25.00m,
                    RetailPrice = 45.00m,
                    ReorderThreshold = 20,
                    ReorderQuantity = 50,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Sku = "PAPER-A4",
                    Barcode = "1234567890125",
                    Name = "A4 Paper Ream",
                    Description = "White A4 paper, 500 sheets",
                    Category = "Office Supplies",
                    Unit = "Ream",
                    CostPrice = 8.50m,
                    RetailPrice = 15.00m,
                    ReorderThreshold = 10,
                    ReorderQuantity = 25,
                    CreatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Sku = "PEN-BLUE",
                    Barcode = "1234567890126",
                    Name = "Blue Ballpoint Pen",
                    Description = "Blue ink ballpoint pen",
                    Category = "Office Supplies",
                    Unit = "Piece",
                    CostPrice = 0.50m,
                    RetailPrice = 1.00m,
                    ReorderThreshold = 100,
                    ReorderQuantity = 200,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }

        // Seed Sample Vendors
        if (!await context.Vendors.AnyAsync())
        {
            var vendors = new[]
            {
                new Vendor
                {
                    Name = "Tech Solutions Ltd",
                    ContactName = "Ahmed Al-Rashid",
                    Phone = "+966-11-111-1111",
                    Email = "ahmed@techsolutions.com",
                    Address = "King Abdulaziz Road, Riyadh",
                    Rating = 4.5m,
                    CreatedAt = DateTime.UtcNow
                },
                new Vendor
                {
                    Name = "Office Supplies Co",
                    ContactName = "Fatima Al-Zahra",
                    Phone = "+966-11-222-2222",
                    Email = "fatima@officesupplies.com",
                    Address = "Prince Faisal Street, Jeddah",
                    Rating = 4.2m,
                    CreatedAt = DateTime.UtcNow
                },
                new Vendor
                {
                    Name = "Electronics World",
                    ContactName = "Mohammed Al-Sheikh",
                    Phone = "+966-11-333-3333",
                    Email = "mohammed@electronicsworld.com",
                    Address = "Al-Madinah Road, Makkah",
                    Rating = 4.8m,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Vendors.AddRange(vendors);
            await context.SaveChangesAsync();
        }
    }
}
