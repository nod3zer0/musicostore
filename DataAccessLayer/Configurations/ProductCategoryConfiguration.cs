using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.HasData(
                // Fender Stratocaster - Electric Guitar
                new ProductCategory { Id = 1, ProductID = 1, CategoryID = 2, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 2, ProductID = 1, CategoryID = 1, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Gibson Les Paul - Electric Guitar
                new ProductCategory { Id = 3, ProductID = 2, CategoryID = 2, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 4, ProductID = 2, CategoryID = 1, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Yamaha FG800 - Acoustic Guitar
                new ProductCategory { Id = 5, ProductID = 3, CategoryID = 3, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 6, ProductID = 3, CategoryID = 1, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Fender Telecaster - Electric Guitar
                new ProductCategory { Id = 7, ProductID = 4, CategoryID = 2, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 8, ProductID = 4, CategoryID = 1, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Roland FP-30X - Digital Piano/Keyboard
                new ProductCategory { Id = 9, ProductID = 5, CategoryID = 5, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 10, ProductID = 5, CategoryID = 4, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Yamaha P-125 - Digital Piano/Keyboard
                new ProductCategory { Id = 11, ProductID = 6, CategoryID = 5, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 12, ProductID = 6, CategoryID = 4, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Roland JUNO-DS88 - Synthesizer/Keyboard
                new ProductCategory { Id = 13, ProductID = 7, CategoryID = 6, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 14, ProductID = 7, CategoryID = 4, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Steinway Model D - Piano/Keyboard
                new ProductCategory { Id = 15, ProductID = 8, CategoryID = 5, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 16, ProductID = 8, CategoryID = 4, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Yamaha Pacifica 112V - Electric Guitar
                new ProductCategory { Id = 17, ProductID = 9, CategoryID = 2, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 18, ProductID = 9, CategoryID = 1, Created = new DateTime(2025, 1, 1), IsActive = true },

                // Gibson SG Standard - Electric Guitar
                new ProductCategory { Id = 19, ProductID = 10, CategoryID = 2, Created = new DateTime(2025, 1, 1), IsActive = true },
                new ProductCategory { Id = 20, ProductID = 10, CategoryID = 1, Created = new DateTime(2025, 1, 1), IsActive = true }
            );
        }
    }
}