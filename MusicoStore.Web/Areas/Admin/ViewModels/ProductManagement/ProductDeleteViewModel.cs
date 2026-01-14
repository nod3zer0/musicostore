using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Web.Areas.Admin.ViewModels.ProductManagement
{
    public class ProductDeleteViewModel
    {
        [Required]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? ManufacturerName { get; set; }

        public bool IsActive { get; set; }
    }
}
