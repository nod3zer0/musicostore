namespace MusicoStore.Models.Product
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public string PrimaryCategoryName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
