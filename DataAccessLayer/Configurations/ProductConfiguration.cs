using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Configure PrimaryCategory relationship with Restrict behavior
            builder.HasOne(p => p.PrimaryCategory)
                   .WithMany()
                   .HasForeignKey(p => p.PrimaryCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Create index on PrimaryCategoryId for query performance
            builder.HasIndex(p => p.PrimaryCategoryId)
                   .HasDatabaseName("IX_Products_PrimaryCategoryId");
        }
    }
}
