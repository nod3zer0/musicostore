using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
    {
        public void Configure(EntityTypeBuilder<Manufacturer> builder)
        {
            builder.HasData(
                new Manufacturer
                {
                    Id = 1,
                    Name = "Fender",
                    Description = "American guitar manufacturer founded in 1946",
                    Country = "USA",
                    Website = "https://www.fender.com",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Manufacturer
                {
                    Id = 2,
                    Name = "Gibson",
                    Description = "Iconic American guitar brand founded in 1902",
                    Country = "USA",
                    Website = "https://www.gibson.com",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Manufacturer
                {
                    Id = 3,
                    Name = "Yamaha",
                    Description = "Japanese musical instrument manufacturer founded in 1887",
                    Country = "Japan",
                    Website = "https://www.yamaha.com",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Manufacturer
                {
                    Id = 4,
                    Name = "Roland",
                    Description = "Electronic musical instrument manufacturer founded in 1972",
                    Country = "Japan",
                    Website = "https://www.roland.com",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Manufacturer
                {
                    Id = 5,
                    Name = "Steinway & Sons",
                    Description = "Premium piano manufacturer founded in 1853",
                    Country = "USA",
                    Website = "https://www.steinway.com",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                }
            );
        }
    }
}