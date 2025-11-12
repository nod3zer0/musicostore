using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            var now = new DateTime(2025, 10, 11, 10, 0, 0, DateTimeKind.Local);

            builder.HasData(
                // Order 10 items
                new OrderItem
                {
                    Id = 10,
                    Quantity = 1,
                    PriceAtPurchase = 699.99m,
                    ProductId = 1, // Fender Stratocaster
                    OrderId = 10,
                    Created = now.AddDays(-10),
                    IsActive = true
                },
                // Order 11 items (2 guitars)
                new OrderItem
                {
                    Id = 11,
                    Quantity = 2,
                    PriceAtPurchase = 699.99m,
                    ProductId = 1, // Fender Stratocaster
                    OrderId = 11,
                    Created = now.AddDays(-5),
                    IsActive = true
                },
                // Order 12 items
                new OrderItem
                {
                    Id = 12,
                    Quantity = 1,
                    PriceAtPurchase = 699.99m,
                    ProductId = 1, // Fender Stratocaster
                    OrderId = 12,
                    Created = now.AddDays(-2),
                    IsActive = true
                }
            );
        }
    }
}