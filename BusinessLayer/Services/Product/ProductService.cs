using BusinessLayer.DTOs.Product;
using DataAccessLayer.Data;
using Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly IUnitOfWork _uof;
        private readonly ILogger<ProductService> _logger;

        public ProductService(MusicoStoreDBContext db, IUnitOfWork uof, ILogger<ProductService> logger)
        {
            _db = db;
            _uof = uof;
            _logger = logger;
        }

        public async Task<IReadOnlyList<ProductDTO>> GetAllAsync(
            string? name,
            string? description,
            decimal? minPrice,
            decimal? maxPrice,
            int? manufacturerId,
            string? manufacturer,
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

            /*
             ** TODO uof **
             */
            return $"/files/products/TODOOOOO";
        }

        private void TryDeleteExistingFile(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            try
            {
                /*
                 ** TODO uof **
                 */
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete existing image file: {Url}", url);
            }
        }
    }
}
