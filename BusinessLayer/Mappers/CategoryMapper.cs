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
    }
}
