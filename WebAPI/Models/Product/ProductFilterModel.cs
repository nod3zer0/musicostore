namespace MusicoStore.Models.Product
{
    public class ProductFilterModel
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? ManufacturerId { get; set; }
        public string? Manufacturer { get; set; }
        public ICollection<int>? CategoryIds { get; set; }
        public bool OnlyInStock { get; set; } = true;
        public bool OnlyActive { get; set; } = true;
    }
}
