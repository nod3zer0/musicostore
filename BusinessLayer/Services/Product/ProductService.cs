using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.AuditLog;
using BusinessLayer.Services.Image;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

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
                .Include(p => p.Manufacturer)
                .Include(p => p.PrimaryCategory);


            var items = await query
                .OrderBy(p => p.Id)
                .Select(p => ProductMapper.ToDto(p))
                .ToListAsync(ct);

            return items;
        }

        public async Task<PaginatedResultDTO<ProductDTO>> GetAllPaginatedAsync(
            ProductFilterDTO filter,
            CancellationToken ct,
            int page = 1,
            int? pageSize = null)
        {
            var query = ProductQueryBuilder.BuildQuery(_db.Products, filter)
                .Include(p => p.Manufacturer)
                .Include(p => p.PrimaryCategory);

            var totalCount = await query.CountAsync(ct);

            if (!pageSize.HasValue)
            {
                pageSize = totalCount;
            }

            if (pageSize.Value <= 0)
            {
                pageSize = 1;
            }

            var totalPages = (int)Math.Ceiling((double)totalCount / pageSize.Value);

            if (totalPages <= 0)
            {
                return new PaginatedResultDTO<ProductDTO>
                {
                    Items = Array.Empty<ProductDTO>(),
                    Page = 1,
                    PageSize = pageSize.Value,
                    TotalPages = 0,
                    TotalCount = 0
                };
            }

            page = Math.Max(1, Math.Min(page, totalPages));

            var pagedQuery = query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize.Value)
                .Take(pageSize.Value);

            var items = await pagedQuery
                .Select(p => ProductMapper.ToDto(p))
                .ToListAsync(ct);

            return new PaginatedResultDTO<ProductDTO>
            {
                Items = items,
                Page = page,
                PageSize = pageSize.Value,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
        }


        public async Task<ProductDetailDTO?> GetDetailAsync(int id, CancellationToken ct)
        {
            var p = await _db.Products
                .AsNoTracking()
                .Include(x => x.Manufacturer)
                .Include(x => x.PrimaryCategory)
                .Include(x => x.ProductCategories!)
                    .ThenInclude(pc => pc.Category)
                .FirstOrDefaultAsync(x => x.Id == id, ct);

            return p == null ? null : ProductMapper.ToDetailDto(p);
        }

        public async Task<int> CreateAsync(ProductCreateDTO dto, CancellationToken ct, int? UserId = null)
        {
            // Input validation
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Product data is required");
            }

            ValidateProductEditDto(
                dto.Name,
                dto.Description,
                dto.Price,
                dto.Stock,
                dto.ManufacturerId,
                dto.PrimaryCategoryId);

            await using var transaction = await _db.Database.BeginTransactionAsync(ct);

            try
            {
                // Validate PrimaryCategoryId is in CategoryIds list
                if (dto.CategoryIds == null || !dto.CategoryIds.Any())
                {
                    throw new ArgumentException("At least one category must be specified.");
                }

                if (!dto.CategoryIds.Contains(dto.PrimaryCategoryId))
                {
                    throw new ArgumentException(
                        $"Primary category (ID: {dto.PrimaryCategoryId}) must be one of the assigned categories.");
                }

                // Verify the primary category exists and is active
                var primaryCategoryExists = await _db.Categories
                    .AnyAsync(c => c.Id == dto.PrimaryCategoryId && c.IsActive, ct);

                if (!primaryCategoryExists)
                {
                    throw new ArgumentException(
                        $"Primary category with ID {dto.PrimaryCategoryId} does not exist or is inactive.");
                }

                var imageUrl = await _imageService.SaveImageAsync(dto.Image, ct);

                var entity = ProductMapper.FromCreateDto(dto, imageUrl);
                _db.Products.Add(entity);
                await _db.SaveChangesAsync(ct);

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

                await AuditLog(entity, "Create", ct, UserId);

                return entity.Id;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Failed to create product");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, ProductUpdateDTO dto, bool allowInactive, CancellationToken ct, int? UserId = null)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto), "Product data is required");
            }

            ValidateProductEditDto(
                dto.Name,
                dto.Description,
                dto.Price,
                dto.Stock,
                dto.ManufacturerId,
                dto.PrimaryCategoryId);


            var entity = await _db.Products
                .Include(p => p.ProductCategories)
                .Where(p => p.Id == id && (allowInactive || p.IsActive))
                .FirstOrDefaultAsync(ct);

            if (entity is null)
            {
                return false;
            }

            // Validate PrimaryCategoryId if CategoryIds are being updated
            if (dto.CategoryIds != null && dto.CategoryIds.Any())
            {
                if (!dto.CategoryIds.Contains(dto.PrimaryCategoryId))
                {
                    throw new ArgumentException(
                        $"Primary category (ID: {dto.PrimaryCategoryId}) must be one of the assigned categories.");
                }

                // Verify the primary category exists and is active
                var primaryCategoryExists = await _db.Categories
                    .AnyAsync(c => c.Id == dto.PrimaryCategoryId && c.IsActive, ct);

                if (!primaryCategoryExists)
                {
                    throw new ArgumentException(
                        $"Primary category with ID {dto.PrimaryCategoryId} does not exist or is inactive.");
                }
            }
            else
            {
                // If no categories are being updated, verify primary category is in existing categories
                var existingCategoryIds = entity.ProductCategories?
                    .Where(pc => pc.IsActive)
                    .Select(pc => pc.CategoryID)
                    .ToList() ?? new List<int>();

                if (existingCategoryIds.Any() && !existingCategoryIds.Contains(dto.PrimaryCategoryId))
                {
                    throw new ArgumentException(
                        $"Primary category (ID: {dto.PrimaryCategoryId}) must be one of the existing categories.");
                }
            }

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

            await AuditLog(entity, "Update", ct, UserId);

            return true;
        }

        public async Task<bool> SoftDeleteAsync(int id, CancellationToken ct, int? UserId = null)
        {
            var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.IsActive, ct);
            if (entity is null)
            {
                return false;
            }

            entity.IsActive = false;
            entity.Updated = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await AuditLog(entity, "Delete", ct, UserId);
            return true;
        }

        private async Task AuditLog(Product product, string action, CancellationToken ct = default, int? author = null)
        {
            string entityJson = CreateProductSnapshot(product);
            var logDto = new AuditLogCreateDTO
            {
                EntityId = product.Id,
                EditedBy = author,
                EntityJson = entityJson,
                Action = action
            };

            await _auditLogService.LogAsync(logDto, ct);
        }

        private string CreateProductSnapshot(Product entity)
        {
            var snapshot = new
            {
                entity.Id,
                entity.Name,
                entity.Description,
                entity.Price,
                entity.Stock,
                entity.ImageUrl,
                entity.ManufacturerId,
                entity.PrimaryCategoryId,
                entity.Created,
                entity.Updated,
                entity.IsActive
            };
            return System.Text.Json.JsonSerializer.Serialize(snapshot);
        }

        private static void ValidateProductEditDto(string? name,
            string? description,
            decimal price,
            int stock,
            int manufacturerId,
            int primaryCategoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name is required and cannot be empty.", nameof(name));
            }

            if (name.Length < 1 || name.Length > 100)
            {
                throw new ArgumentException("Product name must be between 1 and 100 characters.", nameof(name));
            }

            if (description != null && description.Length > 500)
            {
                throw new ArgumentException("Product description cannot exceed 500 characters.", nameof(description));
            }

            if (price < 0.01m || price > 1000000)
            {
                throw new ArgumentException("Product price must be between 0.01 and 1,000,000.", nameof(price));
            }

            if (stock < 0 || stock > 100000)
            {
                throw new ArgumentException("Product stock must be between 0 and 100,000.", nameof(stock));
            }

            if (manufacturerId <= 0)
            {
                throw new ArgumentException("A valid manufacturer must be selected.", nameof(manufacturerId));
            }

            if (primaryCategoryId <= 0)
            {
                throw new ArgumentException("A valid primary category must be selected.", nameof(primaryCategoryId));
            }
        }
    }
}
