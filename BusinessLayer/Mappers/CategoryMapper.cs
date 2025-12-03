using BusinessLayer.DTOs.Category;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryDTO ToDto(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                IsActive = category.IsActive
            };
        }

        public static CategoryDetailDTO ToDetailDto(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            return new CategoryDetailDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                ParentCategory = category.ParentCategory != null
                    ? new CategoryBasicDTO
                    {
                        Id = category.ParentCategory.Id,
                        Name = category.ParentCategory.Name,
                        ProductCount = category.ParentCategory.ProductCategories?.Count ?? 0
                    }
                    : null,

                // Hierarchy
                SubCategoryCount = category.SubCategories?.Count ?? 0,
                SubCategories = category.SubCategories?
                    .Where(sc => sc.IsActive)
                    .Select(sc => new CategoryBasicDTO
                    {
                        Id = sc.Id,
                        Name = sc.Name,
                        ProductCount = sc.ProductCategories?.Count ?? 0
                    })
                    .ToList(),

                // Products
                ProductCount = category.ProductCategories?.Count ?? 0,

                // Status
                IsActive = category.IsActive,
                IsRootCategory = !category.ParentCategoryID.HasValue,

                // Audit trail
                Created = category.Created,
                Updated = category.Updated
            };
        }

        public static Category FromCreateDto(CategoryCreateDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            return new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                ParentCategoryID = dto.ParentCategoryID,
                IsActive = true,
                Created = DateTime.UtcNow,
                Updated = DateTime.UtcNow
            };
        }

        public static void ApplyUpdate(Category category, CategoryUpdateDTO dto)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category));
            }

            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.ParentCategoryID = dto.ParentCategoryID;
            category.Updated = DateTime.UtcNow;
        }
    }
}
