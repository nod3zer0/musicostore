namespace BusinessLayer.Services.Category
{
    /// <summary>
    /// Centralized cache key management for category caching
    /// </summary>
    internal static class CategoryCacheKeys
    {
        /// <summary>
        /// Cache key for all categories (including inactive)
        /// </summary>
        public const string AllCategories = "Categories_All";

        /// <summary>
        /// Cache key for active categories only
        /// </summary>
        public const string ActiveCategories = "Categories_Active";

        /// <summary>
        /// Prefix for category detail cache keys
        /// </summary>
        public const string DetailKeyPrefix = "Category_Detail_";

        /// <summary>
        /// Generate cache key for specific category detail
        /// </summary>
        public static string GetDetailKey(int categoryId)
            => $"{DetailKeyPrefix}{categoryId}";
    }
}
