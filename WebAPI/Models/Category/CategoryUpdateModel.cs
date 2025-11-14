namespace MusicoStore.Models.Category
{
    public class CategoryUpdateModel
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ParentCategoryID { get; set; }
    }
}
