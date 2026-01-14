using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.Product
{
    public class ProductUpdateModel
    {
        [Required, MinLength(2), MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0, int.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public IFormFile? Image { get; set; }

        [Required]
        public int ManufacturerId { get; set; }

        [Required(ErrorMessage = "Primary category is required")]
        public int PrimaryCategoryId { get; set; }

        public List<int> CategoryIds { get; set; } = new();

        public bool IsActive { get; set; } = true;
    }
}
