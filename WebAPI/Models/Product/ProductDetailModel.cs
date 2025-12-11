using MusicoStore.Models.Category;
using MusicoStore.Models.Manufacturer;

namespace MusicoStore.Models.Product
{
    public class ProductDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public ManufacturerModel? Manufacturer { get; set; }
        public CategoryModel? PrimaryCategory { get; set; }
        public List<CategoryModel>? Categories { get; set; }

        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
        public bool IsActive { get; set; }
    }
}
