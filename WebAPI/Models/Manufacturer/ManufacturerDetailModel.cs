using MusicoStore.Models.Product;

namespace MusicoStore.Models.Manufacturer
{
    public class ManufacturerDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Country { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public List<ProductBasicModel> Products { get; set; } = new();
    }
}
