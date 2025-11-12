using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                new Category
                {
                    Id = 1,
                    Name = "Guitars",
                    Description = "String instruments",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 2,
                    Name = "Electric Guitars",
                    Description = "Electric string instruments",
                    ParentCategoryID = 1,
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 3,
                    Name = "Acoustic Guitars",
                    Description = "Acoustic string instruments",
                    ParentCategoryID = 1,
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 4,
                    Name = "Keyboards",
                    Description = "Keyboard instruments",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 5,
                    Name = "Pianos",
                    Description = "Acoustic keyboard instruments",
                    ParentCategoryID = 4,
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 6,
                    Name = "Synthesizers",
                    Description = "Electronic keyboard instruments",
                    ParentCategoryID = 4,
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 7,
                    Name = "Drums",
                    Description = "Percussion instruments",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                },
                new Category
                {
                    Id = 8,
                    Name = "Accessories",
                    Description = "Musical instrument accessories",
                    Created = new DateTime(2025, 1, 1),
                    IsActive = true
                }
            );
        }
    }
}