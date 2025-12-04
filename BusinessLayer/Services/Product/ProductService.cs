using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.AuditLog;
using BusinessLayer.Services.Image;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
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
        private readonly ILogger<ProductService> _logger;
        private readonly IImageService _imageService;
        private readonly IAuditLogService _auditLogService;

        public ProductService(
            MusicoStoreDBContext db, 
            ILogger<ProductService> logger, 
            IImageService imageService, 
            IAuditLogService auditLogService)
        {
            _db = db;
            _logger = logger;
            _imageService = imageService;
            _auditLogService = auditLogService;
        }

        public async Task<IReadOnlyList<ProductDTO>> GetAllAsync(
            ProductFilterDTO filter,
            CancellationToken ct)
        {
            var query = ProductQueryBuilder.BuildQuery(_db.Products, filter)
                .Include(p => p.Manufacturer);


            var items = await query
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
            await using var transaction = await _db.Database.BeginTransactionAsync(ct);

            try
            {
                var imageUrl = await _imageService.SaveImageAsync(dto.Image, ct);

                var entity = ProductMapper.FromCreateDto(dto, imageUrl);
                _db.Products.Add(entity);
                await _db.SaveChangesAsync(ct); // potřebujeme Id produktu

                if (dto.CategoryIds != null && dto.CategoryIds.Any())
                {
                    var productCategories = dto.CategoryIds.Select(cid => new ProductCategory
                    {
                        ProductID = entity.Id,
                        CategoryID = cid,
                        Created = DateTime.UtcNow,
                        IsActive = true
                    });

                    _db.ProductCategories.AddRange(productCategories);
                }

                await _db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Failed to create product");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDTO dto, bool allowInactive, CancellationToken ct)
        {
            var entity = await _db.Products
                .Include(p => p.ProductCategories)
                .Where(p => p.Id == id && (allowInactive || p.IsActive))
                .FirstOrDefaultAsync(ct);

            if (entity is null)
            {
                return false;
            }

            var beforeJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                entity.Id,
                entity.Name,
                entity.Description,
                entity.Price,
                entity.Stock,
                entity.ImageUrl,
                entity.ManufacturerId,
                Categories = entity.ProductCategories?.Select(pc => pc.CategoryID).ToList()
            });

            string? newImageUrl = null;

            if (dto.Image is not null)
            {
                await _imageService.DeleteImageByUrlAsync(entity.ImageUrl, ct);
                newImageUrl = await _imageService.SaveImageAsync(dto.Image, ct);
            }

            ProductMapper.ApplyUpdate(entity, dto, newImageUrl);

            if (dto.CategoryIds != null)
            {
                _db.ProductCategories.RemoveRange(entity.ProductCategories ?? Enumerable.Empty<ProductCategory>());

                var newRelations = dto.CategoryIds.Select(cid => new ProductCategory
                {
                    ProductID = entity.Id,
                    CategoryID = cid,
                    Created = DateTime.UtcNow,
                    IsActive = true
                });

                _db.ProductCategories.AddRange(newRelations);
            }

            await _db.SaveChangesAsync(ct);

            var logDto = new AuditLogCreateDTO
            {
                EntityId = entity.Id,
                EditedBy = "system", // TODO: replace with Identity username
                EntityJson = beforeJson
            };

            await _auditLogService.LogAsync(logDto, ct);

            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct)
        {
            var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct);
            if (entity is null)
            {
                return false;
            }

            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return true;
        }     
    }
}
