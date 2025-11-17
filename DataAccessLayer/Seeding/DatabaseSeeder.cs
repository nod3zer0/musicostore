using Bogus;
using DataAccessLayer.Data;
using DataAccessLayer.Enums;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Seeding
{
    public class DatabaseSeeder
    {
        public static async Task SeedAsync(MusicoStoreDBContext context)
        {
            // Check if data already exists to avoid duplicate seeding
            if (await context.Manufacturers.AnyAsync())
                return;

            var baseDate = new DateTime(2025, 1, 1);
            var now = DateTime.Now;
            var r = new Random();

            // 1. Seed Manufacturers
            var manufacturerFaker = new Faker<Manufacturer>()
                .RuleFor(m => m.Name, f => f.Company.CompanyName())
                .RuleFor(m => m.Description, f => f.Company.CatchPhrase())
                .RuleFor(m => m.Country, f => f.Address.Country())
                .RuleFor(m => m.Website, f => f.Internet.Url())
                .RuleFor(m => m.Created, baseDate)
                .RuleFor(m => m.IsActive, true);

            var manufacturers = manufacturerFaker.Generate(5);
            context.Manufacturers.AddRange(manufacturers);
            await context.SaveChangesAsync();

            // 2. Seed Categories
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Guitars", Description = "String instruments", Created = baseDate, IsActive = true },
                new Category { Id = 2, Name = "Electric Guitars", Description = "Electric string instruments", ParentCategoryID = 1, Created = baseDate, IsActive = true },
                new Category { Id = 3, Name = "Acoustic Guitars", Description = "Acoustic string instruments", ParentCategoryID = 1, Created = baseDate, IsActive = true },
                new Category { Id = 4, Name = "Keyboards", Description = "Keyboard instruments", Created = baseDate, IsActive = true },
                new Category { Id = 5, Name = "Pianos", Description = "Acoustic keyboard instruments", ParentCategoryID = 4, Created = baseDate, IsActive = true },
                new Category { Id = 6, Name = "Synthesizers", Description = "Electronic keyboard instruments", ParentCategoryID = 4, Created = baseDate, IsActive = true },
                new Category { Id = 7, Name = "Drums", Description = "Percussion instruments", Created = baseDate, IsActive = true },
                new Category { Id = 8, Name = "Accessories", Description = "Musical instrument accessories", Created = baseDate, IsActive = true }
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            // 3. Seed Products
            var productFaker = new Faker<Product>()
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
                .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price(100, 5000)))
                .RuleFor(p => p.Stock, f => f.Random.Int(1, 50))
                .RuleFor(p => p.ManufacturerId, f => f.PickRandom(manufacturers).Id)
                .RuleFor(p => p.ImageUrl, "")
                .RuleFor(p => p.Created, baseDate)
                .RuleFor(p => p.IsActive, true);

            var products = productFaker.Generate(10);
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            // 4. Seed Users
            var userFaker = new Faker<User>()
                .RuleFor(u => u.Username, f => f.Internet.UserName())
                .RuleFor(u => u.Email, f => f.Internet.Email())
                .RuleFor(u => u.FirstName, f => f.Person.FirstName)
                .RuleFor(u => u.LastName, f => f.Person.LastName)
                .RuleFor(u => u.Created, baseDate)
                .RuleFor(u => u.IsActive, true);

            var users = userFaker.Generate(5);
            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            // 5. Seed Addresses
            var addressFaker = new Faker<Address>()
                .RuleFor(a => a.Street, f => f.Address.StreetName())
                .RuleFor(a => a.HouseNumber, f => f.Address.BuildingNumber())
                .RuleFor(a => a.City, f => f.Address.City())
                .RuleFor(a => a.State, f => f.Address.State())
                .RuleFor(a => a.PostCode, f => r.Next(10000, 99999))
                .RuleFor(a => a.IsDefault, false)
                .RuleFor(a => a.Created, f => now.AddDays(-f.Random.Int(1, 30)))
                .RuleFor(a => a.IsActive, true);

            // Generate addresses starting with specific IDs to match order references
            var addresses = new List<Address>();


            for (var i = 0; i < 3; i++)
            {
                var address = addressFaker.Generate();
                address.Id = 10 + i;
                address.UserId = users[i].Id; // Assign to users
                address.Created = now.AddDays(-r.Next(30,60));
                addresses.Add(address);
            }
            context.Addresses.AddRange(addresses);
            await context.SaveChangesAsync();

            // 6. Seed Orders
            var orders = new List<Order>
            {
                new Order
                {
                    Id = 10,
                    OrderDate = now.AddDays(-10),
                    TotalAmount = 699.99m,
                    Status = OrderStatus.Delivered,
                    UserId = users[0].Id,
                    AddressId = 10,
                    Created = now.AddDays(-10),
                    Updated = now.AddDays(-8),
                    IsActive = true
                },
                new Order
                {
                    Id = 11,
                    OrderDate = now.AddDays(-5),
                    TotalAmount = 1399.98m,
                    Status = OrderStatus.Processing,
                    UserId = users[1].Id,
                    AddressId = 11,
                    Created = now.AddDays(-5),
                    Updated = now.AddDays(-3),
                    IsActive = true
                },
                new Order
                {
                    Id = 12,
                    OrderDate = now.AddDays(-2),
                    TotalAmount = 699.99m,
                    Status = OrderStatus.Pending,
                    UserId = users[2].Id,
                    AddressId = 12,
                    Created = now.AddDays(-2),
                    Updated = now.AddDays(-1),
                    IsActive = true
                }
            };
            context.Orders.AddRange(orders);
            await context.SaveChangesAsync();

            // 7. Seed OrderItems
            var orderItems = new List<OrderItem>
            {
                // Order 10 items
                new OrderItem
                {
                    OrderId = 10,
                    ProductId = products[0].Id,
                    Quantity = 1,
                    PriceAtPurchase = 699.99m,
                    Created = now.AddDays(-10),
                    IsActive = true
                },
                // Order 11 items
                new OrderItem
                {
                    OrderId = 11,
                    ProductId = products[1].Id,
                    Quantity = 2,
                    PriceAtPurchase = 699.99m,
                    Created = now.AddDays(-5),
                    IsActive = true
                },
                // Order 12 items
                new OrderItem
                {
                    OrderId = 12,
                    ProductId = products[2].Id,
                    Quantity = 1,
                    PriceAtPurchase = 699.99m,
                    Created = now.AddDays(-2),
                    IsActive = true
                }
            };
            context.OrderItems.AddRange(orderItems);
            await context.SaveChangesAsync();

            // 8. Seed ProductCategories
            var pcId = 1;

            // Assign each product to 2 random categories
            var productCategories = new List<ProductCategory>();
            foreach (var product in products)
            {
                List<Category> selectedCategories = categories.OrderBy(_ => Guid.NewGuid()).Take(2).ToList();
                foreach (var category in selectedCategories)
                    productCategories.Add(new ProductCategory
                    {
                        Id = pcId++,
                        ProductID = product.Id,
                        CategoryID = category.Id,
                        Created = baseDate,
                        IsActive = true
                    });
            }

            context.ProductCategories.AddRange(productCategories);
            await context.SaveChangesAsync();
        }
    }
}
