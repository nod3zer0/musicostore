using BusinessLayer.DTOs.Category;
using MusicoStore.Models.Category;

namespace MusicoStore.Mappers
{
    public static class CategoryApiMapper
    {
        public static CategoryModel ToModel(CategoryDTO dto)
        {
            if (dto == null)
            {
                return new CategoryModel();
            }

            return new CategoryModel
            {
                Id = dto.Id,
                Name = dto.Name
            };
        }

        public static List<CategoryModel> ToModelList(IEnumerable<CategoryDTO>? dtos)
        {
            if (dtos == null)
            {
                return new List<CategoryModel>();
            }
            return dtos.Select(ToModel).ToList();
        }

        public static CategoryBasicModel ToBasicModel(CategoryBasicDTO dto)
        {
            if (dto == null)
            {
                return new CategoryBasicModel();
            }

            return new CategoryBasicModel
            {
                Id = dto.Id,
                Name = dto.Name,
                ProductCount = dto.ProductCount
            };
        }

        public static CategoryDetailModel ToDetailModel(CategoryDetailDTO dto)
        {
            if (dto == null)
            {
                return new CategoryDetailModel();
            }

            return new CategoryDetailModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                ParentCategory = dto.ParentCategory != null
                    ? ToBasicModel(dto.ParentCategory)
                    : null,
                SubCategoryCount = dto.SubCategoryCount,
                SubCategories = dto.SubCategories?
                    .Select(ToBasicModel)
                    .ToList(),
                ProductCount = dto.ProductCount,
                IsActive = dto.IsActive,
                IsRootCategory = dto.IsRootCategory,
                Created = dto.Created,
                Updated = dto.Updated
            };
        }

        public static CategoryCreateDTO ToCreateDto(CategoryCreateModel model)
        {
            if (model == null)
            {
                return new CategoryCreateDTO();
            }

            return new CategoryCreateDTO
            {
                Name = model.Name,
                Description = model.Description,
                ParentCategoryID = model.ParentCategoryID
            };
        }

        public static CategoryUpdateDTO ToUpdateDto(CategoryUpdateModel model)
        {
            if (model == null)
            {
                return new CategoryUpdateDTO();
            }

            return new CategoryUpdateDTO
            {
                Name = model.Name,
                Description = model.Description,
                ParentCategoryID = model.ParentCategoryID
            };
        }
    }
}
