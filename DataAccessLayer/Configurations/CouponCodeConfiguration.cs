using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class CouponCodeConfiguration : IEntityTypeConfiguration<CouponCode>
    {
        public void Configure(EntityTypeBuilder<CouponCode> builder)
        {
            builder.HasKey(cc => cc.Id);

            builder.Property(cc => cc.Code)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(cc => cc.GiftCardId)
                   .IsRequired();

            builder.Property(cc => cc.IsUsed)
                   .IsRequired()
                   .HasDefaultValue(false);

            // Ensure coupon codes are unique
            builder.HasIndex(cc => cc.Code)
                   .IsUnique();

            // Configure relationship with GiftCard
            builder.HasOne(cc => cc.GiftCard)
                   .WithMany(gc => gc.CouponCodes)
                   .HasForeignKey(cc => cc.GiftCardId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Configure relationship with Order (nullable) - different from AppliedCouponCode
            builder.HasOne(cc => cc.UsedInOrder)
                   .WithMany()
                   .HasForeignKey(cc => cc.UsedInOrderId)
                   .OnDelete(DeleteBehavior.SetNull)
                   .IsRequired(false);

            // Index for performance on IsUsed queries
            builder.HasIndex(cc => cc.IsUsed);
        }
    }
}
