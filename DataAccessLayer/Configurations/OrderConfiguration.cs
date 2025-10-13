using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            // Configure relationships
            builder.HasMany(o => o.OrderItems)
                   .WithOne(oi => oi.Order)
                   .HasForeignKey(oi => oi.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);

            var now = new DateTime(2025, 10, 11, 10, 0, 0, DateTimeKind.Local);

            builder.HasData(
                new Order
                {
                    Id = 10,
                    OrderDate = now.AddDays(-10),
                    State = "California",
                    TotalAmount = 69999, // $699.99 in cents
                    Status = "Completed",
                    CreatedAt = now.AddDays(-10),
                    UpdatedAt = now.AddDays(-8),
                    UserId = 1,
                    AddressId = 10,
                    Created = now.AddDays(-10),
                    IsActive = true
                },
                new Order
                {
                    Id = 11,
                    OrderDate = now.AddDays(-5),
                    State = "New York",
                    TotalAmount = 139998, // $1399.98 in cents (2 guitars)
                    Status = "Processing",
                    CreatedAt = now.AddDays(-5),
                    UpdatedAt = now.AddDays(-3),
                    UserId = 2,
                    AddressId = 11,
                    Created = now.AddDays(-5),
                    IsActive = true
                },
                new Order
                {
                    Id = 12,
                    OrderDate = now.AddDays(-2),
                    State = "Texas",
                    TotalAmount = 69999, // $699.99 in cents
                    Status = "Pending",
                    CreatedAt = now.AddDays(-2),
                    UpdatedAt = now.AddDays(-1),
                    UserId = 3,
                    AddressId = 12,
                    Created = now.AddDays(-2),
                    IsActive = true
                }
            );
        }
    }
}