namespace MusicoStore.Models.Search
{
    public class UnifiedSearchResultModel
    {
        public List<ProductSearchResultModel> Products { get; set; } = new();
        public List<CategorySearchResultModel> Categories { get; set; } = new();
        public List<ManufacturerSearchResultModel> Manufacturers { get; set; } = new();
    }
}
