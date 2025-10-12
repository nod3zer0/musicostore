using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product
                {
                    Id = 1,
                    Name = "Fender Stratocaster",
                    Description = "Classic electric guitar",
                    Price = 1299.99m,
                    Stock = 15,
                    ManufacturerId = 1,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 2,
                    Name = "Gibson Les Paul",
                    Description = "Legendary electric guitar",
                    Price = 2499.99m,
                    Stock = 8,
                    ManufacturerId = 2,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 3,
                    Name = "Yamaha FG800",
                    Description = "Acoustic guitar for beginners",
                    Price = 199.99m,
                    Stock = 25,
                    ManufacturerId = 3,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 4,
                    Name = "Fender Telecaster",
                    Description = "Versatile electric guitar",
                    Price = 1099.99m,
                    Stock = 12,
                    ManufacturerId = 1,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 5,
                    Name = "Roland FP-30X",
                    Description = "Digital piano with weighted keys",
                    Price = 699.99m,
                    Stock = 10,
                    ManufacturerId = 4,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 6,
                    Name = "Yamaha P-125",
                    Description = "Portable digital piano",
                    Price = 649.99m,
                    Stock = 14,
                    ManufacturerId = 3,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 7,
                    Name = "Roland JUNO-DS88",
                    Description = "88-key synthesizer",
                    Price = 999.99m,
                    Stock = 6,
                    ManufacturerId = 4,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 8,
                    Name = "Steinway Model D",
                    Description = "Concert grand piano",
                    Price = 175000.00m,
                    Stock = 2,
                    ManufacturerId = 5,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 9,
                    Name = "Yamaha Pacifica 112V",
                    Description = "Versatile electric guitar",
                    Price = 299.99m,
                    Stock = 20,
                    ManufacturerId = 3,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Product
                {
                    Id = 10,
                    Name = "Gibson SG Standard",
                    Description = "Rock electric guitar",
                    Price = 1799.99m,
                    Stock = 7,
                    ManufacturerId = 2,
                    ImageUrl = "",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                }
            );
        }
    }
}