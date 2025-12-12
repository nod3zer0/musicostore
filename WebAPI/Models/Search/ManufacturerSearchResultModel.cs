namespace MusicoStore.Models.Search
{
    public class ManufacturerSearchResultModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Country { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }
}
