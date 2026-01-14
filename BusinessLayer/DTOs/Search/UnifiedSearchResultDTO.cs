namespace BusinessLayer.DTOs.Search
{
    public class UnifiedSearchResultDTO
    {
        public List<ProductSearchResultDTO> Products { get; set; } = new();
        public List<CategorySearchResultDTO> Categories { get; set; } = new();
        public List<ManufacturerSearchResultDTO> Manufacturers { get; set; } = new();
    }
}
