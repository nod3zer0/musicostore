using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicoStore.Web.Areas.Admin.ViewModels.ProductManagement
{
    public abstract class ProductFormViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(200, ErrorMessage = "Name is too long (max 200 chars).")]
        public string Name { get; set; } = string.Empty;

        [StringLength(4000, ErrorMessage = "Description is too long (max 4000 chars).")]
        public string? Description { get; set; }

        [Range(0, 1_000_000, ErrorMessage = "Price must be >= 0.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock must be >= 0.")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Manufacturer is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Manufacturer is required.")]
        public int ManufacturerId { get; set; }

        [Required(ErrorMessage = "Primary category is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Primary category is required.")]
        public int PrimaryCategoryId { get; set; }

        public List<int> CategoryIds { get; set; } = new();

        public List<SelectListItem> Manufacturers { get; set; } = new();
        public List<SelectListItem> PrimaryCategories { get; set; } = new();
        public List<SelectListItem> Categories { get; set; } = new();
    }
}
