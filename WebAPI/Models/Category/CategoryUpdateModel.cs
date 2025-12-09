using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.Category
{
    public class CategoryUpdateModel
    {
        [Required, MinLength(2), MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public int? ParentCategoryID { get; set; }
    }
}
