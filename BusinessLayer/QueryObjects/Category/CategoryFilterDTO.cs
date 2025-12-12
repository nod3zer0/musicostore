namespace BusinessLayer.QueryObjects.Category
{
    public class CategoryFilterDTO
    {
        public string? SearchTerm { get; set; }
        public bool OnlyActive { get; set; } = true;
    }
}
