namespace MusicoStore.Models.Category
{
    public class CategoryDetailModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public CategoryBasicModel? ParentCategory { get; set; }

        // Hierarchy
        public int SubCategoryCount { get; set; }
        public List<CategoryBasicModel>? SubCategories { get; set; }

        // Products
        public int ProductCount { get; set; }

        // Status
        public bool IsActive { get; set; }
        public bool IsRootCategory { get; set; }

        // Audit trail
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
    }
}
