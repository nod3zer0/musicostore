namespace BusinessLayer.Constants
{
    /// <summary>
    /// Cache keys for category-related data
    /// </summary>
    public static class CategoryCacheKeys
    {
        public const string AllCategories = "Categories_All";
        public const string ActiveCategories = "Categories_Active";
        public const string ActiveParentCategories = "Category_ActiveParentCategories";

        public static string GetDetailKey(int categoryId) => $"Category_Detail_{categoryId}";
    }
}
