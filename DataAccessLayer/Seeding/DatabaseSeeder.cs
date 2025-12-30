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

            // 2. Seed Categories with realistic music store hierarchy
            var rootCategoriesData = new Dictionary<string, string>
            {
                { "Guitars", "All types of guitars including acoustic and electric" },
                { "Keyboards", "Pianos, synthesizers, and keyboard instruments" },
                { "Drums & Percussion", "Drum kits, cymbals, and percussion instruments" },
                { "Wind Instruments", "Brass and woodwind instruments for musicians" },
                { "String Instruments", "Violins, cellos, basses, and other stringed instruments" },
                { "Audio & Recording", "Microphones, amplifiers, and studio equipment" },
                { "Accessories", "Picks, strings, stands, and other essentials" }
            };

            var rootCategories = new List<Category>();
            foreach (var rootCat in rootCategoriesData)
            {
                var category = new Category
                {
                    Name = rootCat.Key,
                    Description = rootCat.Value,
                    ParentCategoryID = null,
                    Created = baseDate,
                    IsActive = true
                };
                rootCategories.Add(category);
                context.Categories.Add(category);
            }
            await context.SaveChangesAsync();

            // Create child categories based on root categories
            var childCategoriesData = new Dictionary<string, (string parent, string[] children)>
            {
                { "Guitars", ("Guitars", new[] { "Electric Guitars", "Acoustic Guitars", "Bass Guitars", "Classical Guitars" }) },
                { "Keyboards", ("Keyboards", new[] { "Digital Pianos", "Synthesizers", "Stage Keyboards", "MIDI Controllers" }) },
                { "Drums & Percussion", ("Drums & Percussion", new[] { "Drum Kits", "Cymbals", "Snare Drums", "Percussion Sets" }) },
                { "Wind Instruments", ("Wind Instruments", new[] { "Saxophones", "Trumpets", "Trombones", "Woodwinds" }) },
                { "String Instruments", ("String Instruments", new[] { "Violins", "Cellos", "Violas", "Basses" }) },
                { "Audio & Recording", ("Audio & Recording", new[] { "Microphones", "Amplifiers", "Audio Interfaces", "Speakers" }) },
                { "Accessories", ("Accessories", new[] { "Strings & Picks", "Stands & Racks", "Cables & Connectors", "Cases & Bags" }) }
            };

            var childCategories = new List<Category>();
            foreach (var rootCatName in rootCategoriesData.Keys)
            {
                var rootCategory = rootCategories.First(r => r.Name == rootCatName);
                var (_, children) = childCategoriesData[rootCatName];

                foreach (var childName in children)
                {
                    var childCategory = new Category
                    {
                        Name = childName,
                        Description = $"{childName} and related equipment",
                        ParentCategoryID = rootCategory.Id,
                        Created = baseDate,
                        IsActive = true
                    };
                    childCategories.Add(childCategory);
                    context.Categories.Add(childCategory);
                }
            }
            await context.SaveChangesAsync();

            // Combine for later use
            var categories = rootCategories.Concat(childCategories).ToList();

            // 3. Seed Products with PrimaryCategory
            // Music instrument names for realistic product naming
            var instrumentAdjectives = new[]
            {
                "Classic", "Professional", "Studio", "Concert", "Digital", "Electric",
                "Acoustic", "Semi-Hollow", "Solid-Body", "Travel", "Beginner",
                "Advanced", "Premium", "Ultra", "Pro", "Elite", "Deluxe"
            };

            var instrumentBases = new[]
            {
                "Les Paul", "Stratocaster", "Telecaster", "Jazzmaster", "Jaguar",
                "SG", "Flying V", "Explorer", "Acoustic Guitar", "Bass Guitar",
                "Dreadnought", "Folk Guitar", "Ukulele", "Piano", "Keyboard",
                "Synthesizer", "Drum Kit", "Snare Drum", "Bass Drum", "Cymbal Set",
                "Saxophone", "Trumpet", "Trombone", "Clarinet", "Flute",
                "Violin", "Cello", "Viola", "Banjo", "Mandolin",
                "Microphone", "Amplifier", "Speaker", "Headphones", "Audio Interface"
            };

            var productFaker = new Faker<Product>()
                .RuleFor(p => p.Name, f => 
                    $"{f.PickRandom(instrumentAdjectives)} {f.PickRandom(instrumentBases)}")
                .RuleFor(p => p.Description, f => f.Hacker.IngVerb() + " " + 
                    f.Commerce.ProductDescription())
                .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price(100, 5000)))
                .RuleFor(p => p.Stock, f => f.Random.Int(1, 50))
                .RuleFor(p => p.ManufacturerId, f => f.PickRandom(manufacturers).Id)
                .RuleFor(p => p.PrimaryCategoryId, f => f.PickRandom(categories).Id) // Set primary category
                .RuleFor(p => p.ImageUrl, "")
                .RuleFor(p => p.Created, baseDate)
                .RuleFor(p => p.IsActive, true);

            var products = productFaker.Generate(20);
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

            // 8. Seed ProductCategories - Intelligently assign based on product names
            var pcId = 1;
            var productCategories = new List<ProductCategory>();

            // Define mapping of keywords to category names for smart assignment
            var keywordToCategoryMap = new Dictionary<string, List<string>>
            {
                // Guitar keywords
                { "Guitar", new List<string> { "Electric Guitars", "Acoustic Guitars", "Classical Guitars" } },
                { "Stratocaster", new List<string> { "Electric Guitars" } },
                { "Telecaster", new List<string> { "Electric Guitars" } },
                { "Jazzmaster", new List<string> { "Electric Guitars" } },
                { "Jaguar", new List<string> { "Electric Guitars" } },
                { "Dreadnought", new List<string> { "Acoustic Guitars" } },
                { "Folk", new List<string> { "Acoustic Guitars" } },
                { "Bass", new List<string> { "Bass Guitars" } },
                
                // Keyboard keywords
                { "Piano", new List<string> { "Digital Pianos" } },
                { "Keyboard", new List<string> { "Stage Keyboards" } },
                { "Synthesizer", new List<string> { "Synthesizers" } },
                
                // Drum keywords
                { "Drum Kit", new List<string> { "Drum Kits" } },
                { "Snare", new List<string> { "Snare Drums" } },
                { "Cymbal", new List<string> { "Cymbals" } },
                { "Percussion", new List<string> { "Percussion Sets" } },
                
                // Wind instrument keywords
                { "Saxophone", new List<string> { "Saxophones" } },
                { "Trumpet", new List<string> { "Trumpets" } },
                { "Trombone", new List<string> { "Trombones" } },
                { "Clarinet", new List<string> { "Woodwinds" } },
                { "Flute", new List<string> { "Woodwinds" } },
                
                // String instrument keywords
                { "Violin", new List<string> { "Violins" } },
                { "Cello", new List<string> { "Cellos" } },
                { "Viola", new List<string> { "Violas" } },
                { "Ukulele", new List<string> { "String Instruments" } },
                { "Banjo", new List<string> { "String Instruments" } },
                { "Mandolin", new List<string> { "String Instruments" } },
                
                // Audio keywords
                { "Microphone", new List<string> { "Microphones" } },
                { "Amplifier", new List<string> { "Amplifiers" } },
                { "Speaker", new List<string> { "Speakers" } },
                { "Headphones", new List<string> { "Audio Interfaces" } },
                { "Audio Interface", new List<string> { "Audio Interfaces" } },
            };

            foreach (var product in products)
            {
                var assignedCategories = new HashSet<int>();
                
                // Always include the primary category
                if (!assignedCategories.Contains(product.PrimaryCategoryId))
                {
                    productCategories.Add(new ProductCategory
                    {
                        Id = pcId++,
                        ProductID = product.Id,
                        CategoryID = product.PrimaryCategoryId,
                        Created = baseDate,
                        IsActive = true
                    });
                    assignedCategories.Add(product.PrimaryCategoryId);
                }

                // Try to find relevant categories based on product name
                var relevantCategories = new List<Category>();
                foreach (var kvp in keywordToCategoryMap)
                {
                    if (product.Name.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                    {
                        var matchingCats = categories
                            .Where(c => kvp.Value.Contains(c.Name) && !assignedCategories.Contains(c.Id))
                            .ToList();
                        relevantCategories.AddRange(matchingCats);
                    }
                }

                // Assign up to 2 additional relevant categories
                foreach (var category in relevantCategories.Distinct().Take(2))
                {
                    if (!assignedCategories.Contains(category.Id))
                    {
                        productCategories.Add(new ProductCategory
                        {
                            Id = pcId++,
                            ProductID = product.Id,
                            CategoryID = category.Id,
                            Created = baseDate,
                            IsActive = true
                        });
                        assignedCategories.Add(category.Id);
                    }
                }
            }

            context.ProductCategories.AddRange(productCategories);
            await context.SaveChangesAsync();
        }
    }
}
