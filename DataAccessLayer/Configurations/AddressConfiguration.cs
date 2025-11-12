using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            // Configure relationships
            builder.HasMany(a => a.Orders)
                   .WithOne(o => o.Address)
                   .HasForeignKey(o => o.AddressId)
                   .OnDelete(DeleteBehavior.Restrict);

            var now = new DateTime(2025, 10, 11, 10, 0, 0, DateTimeKind.Local);

            builder.HasData(
                new Address
                {
                    Id = 10,
                    State = "California",
                    PostCode = 90210,
                    City = "Beverly Hills",
                    Street = "Rodeo Drive",
                    HouseNumber = "123",
                    Created = now.AddDays(-30),
                    IsActive = true
                },
                new Address
                {
                    Id = 11,
                    State = "New York",
                    PostCode = 10001,
                    City = "New York",
                    Street = "Broadway",
                    HouseNumber = "456",
                    Created = now.AddDays(-25),
                    IsActive = true
                },
                new Address
                {
                    Id = 12,
                    State = "Texas",
                    PostCode = 75201,
                    City = "Dallas",
                    Street = "Main Street",
                    HouseNumber = "789",
                    Created = now.AddDays(-20),
                    IsActive = true
                }
            );
        }
    }
}