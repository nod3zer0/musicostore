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

            // Set fixed seed for Bogus to ensure consistent data generation
            Randomizer.Seed = new Random(12345);

            var baseDate = new DateTime(2025, 1, 1);
            var now = DateTime.Now;
            var r = new Random(12345);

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
            // First, seed root categories (no parent)
            var rootCategoryFaker = new Faker<Category>()
                .RuleFor(c => c.Name, f => f.PickRandom("Guitars", "Keyboards", "Drums", "Wind Instruments", "Percussion", "Accessories", "Amplifiers", "Studio Equipment"))
                .RuleFor(c => c.Description, f => f.Lorem.Sentence())
                .RuleFor(c => c.ParentCategoryID, (int?)null)
                .RuleFor(c => c.Created, baseDate)
                .RuleFor(c => c.IsActive, true);

            var rootCategories = rootCategoryFaker.Generate(5);
            context.Categories.AddRange(rootCategories);
            await context.SaveChangesAsync();

            // Then, seed child categories (with parent)
            var childCategoryFaker = new Faker<Category>()
                .RuleFor(c => c.Name, f => f.Commerce.Department())
                .RuleFor(c => c.Description, f => f.Lorem.Sentence())
                .RuleFor(c => c.ParentCategoryID, f => f.PickRandom(rootCategories).Id)
                .RuleFor(c => c.Created, baseDate)
                .RuleFor(c => c.IsActive, true);

            var childCategories = childCategoryFaker.Generate(8);
            context.Categories.AddRange(childCategories);
            await context.SaveChangesAsync();

            // Combine for later use
            var categories = rootCategories.Concat(childCategories).ToList();

            // 3. Seed Products with PrimaryCategory
            // First, generate products without saving
            var productFaker = new Faker<Product>()
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
                .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price(100, 5000)))
                .RuleFor(p => p.Stock, f => f.Random.Int(1, 50))
                .RuleFor(p => p.ManufacturerId, f => f.PickRandom(manufacturers).Id)
                .RuleFor(p => p.PrimaryCategoryId, f => f.PickRandom(categories).Id) // Set primary category
                .RuleFor(p => p.ImageUrl, "")
                .RuleFor(p => p.Created, baseDate)
                .RuleFor(p => p.IsActive, true);

            var products = productFaker.Generate(10);
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            // 4. Seed Users
            var userFaker = new Faker<User>()
                .RuleFor(u => u.UserName, f => f.Internet.UserName())
                .RuleFor(u => u.NormalizedUserName, (f, u) => u.UserName!.ToUpper())
                .RuleFor(u => u.Email, f => f.Internet.Email())
                .RuleFor(u => u.NormalizedEmail, (f, u) => u.Email!.ToUpper())
                .RuleFor(u => u.FirstName, f => f.Person.FirstName)
                .RuleFor(u => u.LastName, f => f.Person.LastName)
                .RuleFor(u => u.SecurityStamp, f => Guid.NewGuid().ToString())
                .RuleFor(u => u.ConcurrencyStamp, f => Guid.NewGuid().ToString())
                .RuleFor(u => u.EmailConfirmed, true)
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
                .RuleFor(a => a.PostCode, f => f.Random.Int(10000, 99999))
                .RuleFor(a => a.UserId, f => f.PickRandom(users).Id)
                .RuleFor(a => a.IsDefault, f => f.Random.Bool())
                .RuleFor(a => a.Created, f => now.AddDays(-f.Random.Int(30, 90)))
                .RuleFor(a => a.IsActive, true);

            var addresses = addressFaker.Generate(8);
            context.Addresses.AddRange(addresses);
            await context.SaveChangesAsync();

            // 6. Seed Orders
            var orderFaker = new Faker<Order>()
                .RuleFor(o => o.OrderDate, f => now.AddDays(-f.Random.Int(1, 30)))
                .RuleFor(o => o.TotalAmount, f => f.Random.Decimal(100, 5000))
                .RuleFor(o => o.Status, f => f.PickRandom<OrderStatus>())
                .RuleFor(o => o.UserId, f => f.PickRandom(users).Id)
                .RuleFor(o => o.AddressId, f => f.PickRandom(addresses).Id)
                .RuleFor(o => o.Created, (f, o) => o.OrderDate)
                .RuleFor(o => o.Updated, (f, o) => o.OrderDate.AddDays(f.Random.Int(0, 5)))
                .RuleFor(o => o.IsActive, true);

            var orders = orderFaker.Generate(10);
            context.Orders.AddRange(orders);
            await context.SaveChangesAsync();

            // 7. Seed OrderItems
            var orderItems = new List<OrderItem>();
            foreach (var order in orders)
            {
                var itemsCount = r.Next(1, 4); // 1-3 items per order
                var orderItemFaker = new Faker<OrderItem>()
                    .RuleFor(oi => oi.OrderId, order.Id)
                    .RuleFor(oi => oi.ProductId, f => f.PickRandom(products).Id)
                    .RuleFor(oi => oi.Quantity, f => f.Random.Int(1, 5))
                    .RuleFor(oi => oi.PriceAtPurchase, (f, oi) => products.First(p => p.Id == oi.ProductId).Price)
                    .RuleFor(oi => oi.Created, order.OrderDate)
                    .RuleFor(oi => oi.IsActive, true);

                orderItems.AddRange(orderItemFaker.Generate(itemsCount));
            }
            context.OrderItems.AddRange(orderItems);
            await context.SaveChangesAsync();

            // 8. Seed ProductCategories
            var pcId = 1;

            // Assign each product to 2 random categories, ensuring primary category is included
            var productCategories = new List<ProductCategory>();
            foreach (var product in products)
            {
                // Always include the primary category first
                productCategories.Add(new ProductCategory
                {
                    Id = pcId++,
                    ProductID = product.Id,
                    CategoryID = product.PrimaryCategoryId,
                    Created = baseDate,
                    IsActive = true
                });

                // Add 1 additional random category (that's not the primary)
                var additionalCategory = categories
                    .Where(c => c.Id != product.PrimaryCategoryId)
                    .OrderBy(_ => r.Next())
                    .FirstOrDefault();

                if (additionalCategory != null)
                {
                    productCategories.Add(new ProductCategory
                    {
                        Id = pcId++,
                        ProductID = product.Id,
                        CategoryID = additionalCategory.Id,
                        Created = baseDate,
                        IsActive = true
                    });
                }
            }

            context.ProductCategories.AddRange(productCategories);
            await context.SaveChangesAsync();
        }
    }
}
