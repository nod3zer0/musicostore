namespace BusinessLayer.DTOs.Search
{
    public class ProductSearchResultDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
    }
}
