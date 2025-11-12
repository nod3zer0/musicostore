using BusinessLayer.DTOs.Product;
using DataAccessLayer.Data;
using Infrastructure;
using Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ProductService> _logger;

        public ProductService(MusicoStoreDBContext db, IUnitOfWork uow, ILogger<ProductService> logger)
        {
            _db = db;
            _uow = uow;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ProductDTO>> GetAllAsync(
            string? name,
            string? description,
            decimal? minPrice,
            decimal? maxPrice,
            int? manufacturerId,
            string? manufacturer,
            ICollection<int>? categoryIds,
            bool onlyInStock,
            bool onlyActive,
            CancellationToken ct)
        {
            var q = _db.Products
                .AsNoTracking()
                .Include(p => p.Manufacturer)
                .AsQueryable();

            if (onlyActive)
                q = q.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(name))
            {
                var n = name.Trim();
                q = q.Where(p => p.Name.Contains(n));
            }

            if (!string.IsNullOrWhiteSpace(description))
            {
                var d = description.Trim();
                q = q.Where(p => p.Description != null && p.Description.Contains(d));
            }

            if (minPrice.HasValue) q = q.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue) q = q.Where(p => p.Price <= maxPrice.Value);

            if (manufacturerId.HasValue) q = q.Where(p => p.ManufacturerId == manufacturerId.Value);

            if (!string.IsNullOrWhiteSpace(manufacturer))
            {
                var m = manufacturer.Trim();
                q = q.Where(p => p.Manufacturer != null && p.Manufacturer.Name.Contains(m));
            }

            if (categoryIds?.Count > 0)
            {
                q = q.Where(p => p.ProductCategories != null && p.ProductCategories.Any(pc => categoryIds.Contains(pc.CategoryID)));
            }

            if (onlyInStock)
                q = q.Where(p => p.Stock > 0);

            var items = await q
                .OrderBy(p => p.Id)
                .Select(p => ProductMapper.ToDto(p))
                .ToListAsync(ct);

            return items;
        }

        public async Task<ProductDetailDTO?> GetDetailAsync(int id, CancellationToken ct)
        {
            return await _db.Products
                .AsNoTracking()
                .Include(p => p.Manufacturer)
                .Where(p => p.Id == id && p.IsActive)
                .Select(p => ProductMapper.ToDetailDto(p))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<int> CreateAsync(ProductCreateDTO dto, CancellationToken ct)
        {
            var imageUrl = await SaveImageAsync(dto.Image, ct);

            var entity = ProductMapper.FromCreateDto(dto, imageUrl);
            _db.Products.Add(entity);
            await _db.SaveChangesAsync(ct);

            // Add product categories
            if (dto.CategoryIds != null && dto.CategoryIds.Any())
            {
                foreach (var categoryId in dto.CategoryIds)
                {
                    var productCategory = new DataAccessLayer.Models.ProductCategory
                    {
                        ProductID = entity.Id,
                        CategoryID = categoryId,
                        Created = DateTime.UtcNow,
                        IsActive = true
                    };
                    _db.ProductCategories.Add(productCategory);
                }
                await _db.SaveChangesAsync(ct);
            }

            return entity.Id;
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDTO dto, CancellationToken ct)
        {
            var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct);
            if (entity is null) return false;

            string? newImageUrl = null;
            if (dto.Image is not null)
            {
                TryDeleteExistingFile(entity.ImageUrl);

                newImageUrl = await SaveImageAsync(dto.Image, ct);
            }

            ProductMapper.ApplyUpdate(entity, dto, newImageUrl);

            // Update product categories
            if (dto.CategoryIds != null)
            {
                // Get existing product categories
                var existingCategories = await _db.ProductCategories
                    .Where(pc => pc.ProductID == id)
                    .ToListAsync(ct);

                // Soft delete categories that are no longer in the list
                foreach (var existing in existingCategories)
                {
                    if (!dto.CategoryIds.Contains(existing.CategoryID))
                    {
                        existing.IsActive = false;
                        existing.Updated = DateTime.UtcNow;
                    }
                }

                // Add new categories
                foreach (var categoryId in dto.CategoryIds)
                {
                    var existing = existingCategories.FirstOrDefault(pc => pc.CategoryID == categoryId);
                    if (existing == null)
                    {
                        var productCategory = new DataAccessLayer.Models.ProductCategory
                        {
                            ProductID = id,
                            CategoryID = categoryId,
                            Created = DateTime.UtcNow,
                            IsActive = true
                        };
                        _db.ProductCategories.Add(productCategory);
                    }
                    else if (!existing.IsActive)
                    {
                        // Reactivate if it was soft deleted
                        existing.IsActive = true;
                        existing.Updated = DateTime.UtcNow;
                    }
                }
            }

            await _db.SaveChangesAsync(ct);
            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct);
            if (entity is null) return false;

            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return true;
        }



        private async Task<string> SaveImageAsync(IFormFile? file, CancellationToken ct)
        {
            if (file == null || file.Length == 0) return string.Empty;

            try
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms, ct);

                var ext = Path.GetExtension(file.FileName);
                
                if (string.IsNullOrWhiteSpace(ext))
                {
                    ext = ".jpg";
                }

                var image = new Image
                {
                    Data = ms.ToArray(),
                    FilePath = Guid.NewGuid().ToString() + ext
                };

                _uow.ImageRepository.Add(image);
                _uow.Commit();

                var fileName = Path.GetFileName(image.FilePath);

                return $"/files/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save image file");
                _uow.Rollback();
                return string.Empty;
            }
        }

        private void TryDeleteExistingFile(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            try
            {
                var id = TryParseImageIdFromUrl(url);
                if (id is null)
                {
                    _logger.LogWarning("Could not parse image id from url: {Url}", url);
                    return;
                }

                var img = _uow.ImageRepository.GetById(id.Value);
                if (img is null)
                {
                    _logger.LogInformation("Image with id {Id} not found for deletion (url: {Url})", id, url);
                    return;
                }

                _uow.ImageRepository.Delete(img);
                _uow.Commit();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete existing image file: {Url}", url);
                _uow.Rollback();
            }
        }

        private static int? TryParseImageIdFromUrl(string url)
        {
            try
            {
                var fileName = Path.GetFileName(url);
                if (string.IsNullOrWhiteSpace(fileName)) return null;

                var nameNoExt = Path.GetFileNameWithoutExtension(fileName);
                return int.TryParse(nameNoExt, out var id) ? id : (int?)null;
            }
            catch
            {
                return null;
            }
        }
    }
}
