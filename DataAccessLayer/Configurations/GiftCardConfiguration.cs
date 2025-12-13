using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class GiftCardConfiguration : IEntityTypeConfiguration<GiftCard>
    {
        public void Configure(EntityTypeBuilder<GiftCard> builder)
        {
            builder.HasKey(gc => gc.Id);

            builder.Property(gc => gc.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(gc => gc.DiscountAmount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(gc => gc.ValidFrom)
                   .IsRequired();

            builder.Property(gc => gc.ValidTo)
                   .IsRequired();

            // Configure relationship with CouponCodes
            builder.HasMany(gc => gc.CouponCodes)
                   .WithOne(cc => cc.GiftCard)
                   .HasForeignKey(cc => cc.GiftCardId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Index for better query performance
            builder.HasIndex(gc => gc.ValidFrom);
            builder.HasIndex(gc => gc.ValidTo);
        }
    }
}
