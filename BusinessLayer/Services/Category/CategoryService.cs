using BusinessLayer.Constants;
using BusinessLayer.DTOs.Category;
using BusinessLayer.DTOs.Search;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<CategoryService> _logger;
        private readonly IMemoryCache _cache;

        public CategoryService(MusicoStoreDBContext db, ILogger<CategoryService> logger, IMemoryCache cache)
        {
            _db = db;
            _logger = logger;
            _cache = cache;
        }

        public async Task<IReadOnlyList<CategoryDTO>> GetAllAsync(CancellationToken ct)
        {
            return await _cache.GetOrCreateAsync(
                CategoryCacheKeys.AllCategories,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                    var items = await _db.Categories
                        .AsNoTracking()
                        .OrderBy(c => c.Id)
                        .Select(c => CategoryMapper.ToDto(c))
                        .ToListAsync(ct);

                    return (IReadOnlyList<CategoryDTO>)items;
                }) ?? new List<CategoryDTO>();
        }

        public async Task<IReadOnlyList<CategoryDTO>> GetAllActiveAsync(CancellationToken ct)
        {
            var cacheKey = CategoryCacheKeys.ActiveCategories;

            // Check if value exists in cache
            if (_cache.TryGetValue(cacheKey, out IReadOnlyList<CategoryDTO>? cachedValue))
            {
                _logger.LogInformation("Cache HIT for {CacheKey} - returning cached data", cacheKey);
                return cachedValue!;
            }

            _logger.LogInformation("Cache MISS for {CacheKey} - fetching from database", cacheKey);

            return await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                    var items = await _db.Categories
                        .AsNoTracking()
                        .Where(c => c.IsActive)
                        .OrderBy(c => c.Id)
                        .Select(c => CategoryMapper.ToDto(c))
                        .ToListAsync(ct);

                    _logger.LogInformation("Cached {Count} active categories for {CacheKey}", items.Count, cacheKey);
                    return (IReadOnlyList<CategoryDTO>)items;
                }) ?? new List<CategoryDTO>();
        }

        public async Task<PagedResultDTO<CategoryDTO>> GetPaginatedAsync(
            bool onlyActive,
            PaginationDTO pagination,
            CancellationToken ct)
        {
            // Build base query with optional active filter
            var baseQuery = _db.Categories.AsNoTracking();

            if (onlyActive)
            {
                baseQuery = baseQuery.Where(c => c.IsActive);
            }

            // Get total count before pagination
            var totalCount = await baseQuery.CountAsync(ct);

            // Apply ordering and pagination at database level
            var items = await baseQuery
                .OrderBy(c => c.Id)
                .Skip(pagination.Skip)
                .Take(pagination.PageSize)
                .Select(c => CategoryMapper.ToDto(c))
                .ToListAsync(ct);

            return new PagedResultDTO<CategoryDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<IReadOnlyList<CategoryDetailDTO>> GetActiveParentCategoriesAsync(CancellationToken ct)
        {
            var cacheKey = "Category_ActiveParentCategories";

            return await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                    var parentCategories = await _db.Categories
                        .AsNoTracking()
                        .Where(c => c.IsActive && c.ParentCategoryID == null)
                        .Include(c => c.SubCategories!)
                        .OrderBy(c => c.Name)
                        .Select(c => CategoryMapper.ToDetailDto(c))
                        .ToListAsync(ct);

                    _logger.LogInformation("Cached {Count} active parent categories with subcategories", parentCategories.Count);
                    return (IReadOnlyList<CategoryDetailDTO>)parentCategories;
                }) ?? new List<CategoryDetailDTO>();
        }

        public async Task<CategoryDetailDTO?> GetActiveDetailAsync(int id, CancellationToken ct)
        {
            var cacheKey = CategoryCacheKeys.GetDetailKey(id);

            return await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                    var result = await _db.Categories
                        .AsNoTracking()
                        .Include(c => c.ParentCategory)
                        .Include(c => c.SubCategories)
                        .Include(c => c.ProductCategories)
                        .Where(c => c.Id == id && c.IsActive)
                        .Select(c => CategoryMapper.ToDetailDto(c))
                        .FirstOrDefaultAsync(ct);

                    if (result == null)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                    }

                    return result;
                });
        }

        public async Task<CategoryDetailDTO?> GetDetailAsync(int id, CancellationToken ct)
        {
            var cacheKey = $"Category_Detail_{id}_IncludeInactive";

            return await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

                    var result = await _db.Categories
                        .AsNoTracking()
                        .Include(c => c.ParentCategory)
                        .Include(c => c.SubCategories)
                        .Include(c => c.ProductCategories)
                        .Where(c => c.Id == id)
                        .Select(c => CategoryMapper.ToDetailDto(c))
                        .FirstOrDefaultAsync(ct);

                    if (result == null)
                    {
                        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(10);
                    }

                    return result;
                });
        }

        /// <summary>
        /// Invalidates all category caches
        /// </summary>
        private void InvalidateAllCaches()
        {
            _cache.Remove(CategoryCacheKeys.AllCategories);
            _cache.Remove(CategoryCacheKeys.ActiveCategories);
            _cache.Remove("Category_ActiveParentCategories");
            _logger.LogInformation("Cache INVALIDATED - All category caches cleared");
        }

        public async Task<int> CreateAsync(CategoryCreateDTO dto, CancellationToken ct)
        {
            try
            {
                var entity = CategoryMapper.FromCreateDto(dto);
                _db.Categories.Add(entity);
                await _db.SaveChangesAsync(ct);

                // Invalidate caches after successful creation
                InvalidateAllCaches();

                _logger.LogInformation("Created category with ID {CategoryId}", entity.Id);
                return entity.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create category");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, CategoryUpdateDTO dto, bool allowInactive, CancellationToken ct)
        {
            var entity = await _db.Categories
                .Where(c => c.Id == id && (allowInactive || c.IsActive))
                .FirstOrDefaultAsync(ct);

            if (entity is null)
            {
                return false;
            }

            // Validate that category is not set as its own parent
            if (dto.ParentCategoryID.HasValue && dto.ParentCategoryID.Value == id)
            {
                _logger.LogWarning("Attempted to set category {CategoryId} as its own parent", id);
                return false;
            }

            CategoryMapper.ApplyUpdate(entity, dto);
            await _db.SaveChangesAsync(ct);

            // Invalidate caches after successful update
            InvalidateAllCaches();
            _cache.Remove(CategoryCacheKeys.GetDetailKey(id));

            _logger.LogInformation("Updated category with ID {CategoryId}", id);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.IsActive, ct);
            if (entity is null)
            {
                return false;
            }

            // Get all descendant categories recursively
            var allCategories = await _db.Categories.Where(c => c.IsActive).ToListAsync(ct);
            var descendantIds = GetDescendantIds(id, allCategories);

            // Collect all category IDs being deleted (parent + descendants)
            var allDeletedCategoryIds = new HashSet<int>(descendantIds) { id };

            // Soft delete the category and all its descendants
            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;

            var deletedCategoriesCount = 1; // The parent category itself
            if (descendantIds.Any())
            {
                var descendants = await _db.Categories
                    .Where(c => descendantIds.Contains(c.Id) && c.IsActive)
                    .ToListAsync(ct);

                foreach (var descendant in descendants)
                {
                    descendant.IsActive = false;
                    descendant.Updated = DateTime.UtcNow;
                    deletedCategoriesCount++;
                }
            }

            // Find all products in the deleted categories
            var productsInDeletedCategories = await _db.Products
                .Include(p => p.ProductCategories!)
                .ThenInclude(pc => pc.Category)
                .Where(p => p.IsActive && p.ProductCategories!.Any(pc => allDeletedCategoryIds.Contains(pc.CategoryID)))
                .ToListAsync(ct);

            var deletedProductsCount = 0;
            foreach (var product in productsInDeletedCategories)
            {
                // Check if product has any other active categories (not in the deleted set)
                var hasOtherActiveCategories = product.ProductCategories!
                    .Any(pc => pc.Category?.IsActive == true && !allDeletedCategoryIds.Contains(pc.CategoryID));

                // Only soft delete if product belongs ONLY to deleted categories
                if (!hasOtherActiveCategories)
                {
                    product.IsActive = false;
                    product.Updated = DateTime.UtcNow;
                    deletedProductsCount++;
                }
            }

            await _db.SaveChangesAsync(ct);

            // Invalidate caches after successful deletion
            InvalidateAllCaches();
            _cache.Remove(CategoryCacheKeys.GetDetailKey(id));

            // Invalidate cache for all descendants
            foreach (var descendantId in descendantIds)
            {
                _cache.Remove(CategoryCacheKeys.GetDetailKey(descendantId));
            }

            _logger.LogInformation(
                "Soft deleted category {CategoryId} and {DescendantCount} descendant(s). " +
                "Total categories deleted: {CategoriesDeleted}. " +
                "Orphaned products deleted: {ProductsDeleted}",
                id, descendantIds.Count, deletedCategoriesCount, deletedProductsCount);

            return true;
        }

        /// <summary>
        /// Recursively gets all descendant category IDs for a given category
        /// </summary>
        private HashSet<int> GetDescendantIds(int categoryId, List<DataAccessLayer.Models.Category> allCategories)
        {
            var descendants = new HashSet<int>();
            var directChildren = allCategories.Where(c => c.ParentCategoryID == categoryId).ToList();

            foreach (var child in directChildren)
            {
                descendants.Add(child.Id);

                // Recursively get descendants of this child
                var childDescendants = GetDescendantIds(child.Id, allCategories);
                foreach (var descendantId in childDescendants)
                {
                    descendants.Add(descendantId);
                }
            }

            return descendants;
        }

        public async Task<IReadOnlyList<int>> GetAllDescendantCategoryIdsAsync(int categoryId, CancellationToken ct)
        {
            // Get all categories to work with them in memory
            var allCategories = await _db.Categories
                .AsNoTracking()
                .ToListAsync(ct);

            // Get the requested category
            var category = allCategories.FirstOrDefault(c => c.Id == categoryId && c.IsActive);
            if (category == null)
            {
                return new List<int> { categoryId }; // Return just the category itself if it doesn't exist
            }

            var descendants = new List<int> { categoryId }; // Include the category itself

            // Get direct children
            var directChildren = allCategories.Where(c => c.ParentCategoryID == categoryId && c.IsActive).ToList();
            foreach (var child in directChildren)
            {
                descendants.Add(child.Id);

                // Recursively get descendants of this child
                var childDescendants = GetDescendantIds(child.Id, allCategories);
                foreach (var descendantId in childDescendants)
                {
                    descendants.Add(descendantId);
                }
            }

            return descendants.AsReadOnly();
        }
    }
}
