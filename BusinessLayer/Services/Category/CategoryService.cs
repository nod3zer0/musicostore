using BusinessLayer.DTOs.Category;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Category
{
    public class CategoryService : ICategoryService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(MusicoStoreDBContext db, ILogger<CategoryService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IReadOnlyList<CategoryDTO>> GetAllAsync(CancellationToken ct)
        {
            var items = await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .Select(c => CategoryMapper.ToDto(c))
                .ToListAsync(ct);
            
            return items;
        }

        public async Task<IReadOnlyList<CategoryDTO>> GetAllActiveAsync(CancellationToken ct)
        {
            var items = await _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Id)
                .Select(c => CategoryMapper.ToDto(c))
                .ToListAsync(ct);

            return items;
        }

        public async Task<CategoryDetailDTO?> GetActiveDetailAsync(int id, CancellationToken ct)
        {
            return await _db.Categories
                .AsNoTracking()
                .Include(c => c.SubCategories)
                .Include(c => c.ProductCategories)
                .Where(c => c.Id == id && c.IsActive)
                .Select(c => CategoryMapper.ToDetailDto(c))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int> CreateAsync(CategoryCreateDTO dto, CancellationToken ct)
        {
            try
            {
                var entity = CategoryMapper.FromCreateDto(dto);
                _db.Categories.Add(entity);
                await _db.SaveChangesAsync(ct);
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

            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Soft deleted category with ID {CategoryId}", id);
            return true;
        }
    }
}
