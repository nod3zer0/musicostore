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
    }
}
