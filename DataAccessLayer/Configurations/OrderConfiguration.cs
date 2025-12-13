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

            // CouponCode relationship - SET NULL (delete CouponCode → AppliedCouponCodeId = NULL)
            builder.HasOne(o => o.AppliedCouponCode)
                   .WithMany()
                   .HasForeignKey(o => o.AppliedCouponCodeId)
                   .OnDelete(DeleteBehavior.SetNull)
                   .IsRequired(false);

            builder.Property(o => o.DiscountAmount)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0);

            // Data seeding is now handled by DatabaseSeeder using Bogus
        }
    }
}