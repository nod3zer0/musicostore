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
                   .OnDelete(DeleteBehavior.Cascade); // Delete Order → delete OrderItems

            // User relationship - CASCADE (delete User → delete all Orders)
            builder.HasOne(o => o.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(o => o.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Address relationship - SET NULL (delete Address → AddressId = NULL)
            builder.HasOne(o => o.Address)
                   .WithMany(a => a.Orders)
                   .HasForeignKey(o => o.AddressId)
                   .OnDelete(DeleteBehavior.SetNull);

            var now = new DateTime(2025, 10, 11, 10, 0, 0, DateTimeKind.Local);

            builder.HasData(
                new Order
                {
                    Id = 10,
                    OrderDate = now.AddDays(-10),
                    TotalAmount = 699.99m,
                    Status = "Completed",
                    UserId = 1,
                    AddressId = 10,
                    Created = now.AddDays(-10),
                    Updated = now.AddDays(-8),
                    IsActive = true
                },
                new Order
                {
                    Id = 11,
                    OrderDate = now.AddDays(-5),
                    TotalAmount = 1399.98m, // 2 guitars
                    Status = "Processing",
                    UserId = 2,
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
                    Status = "Pending",
                    UserId = 3,
                    AddressId = 12,
                    Created = now.AddDays(-2),
                    Updated = now.AddDays(-1),
                    IsActive = true
                }
            );
        }
    }
}