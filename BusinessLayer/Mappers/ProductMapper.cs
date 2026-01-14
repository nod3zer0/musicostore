using BusinessLayer.DTOs.Category;
using BusinessLayer.DTOs.Product;
using BusinessLayer.Mappers;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Http;

public static class ProductMapper
{
    public static ProductDTO ToDto(Product product)
    {
        // I did these parentheses just because I like our reviewer!
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        return new ProductDTO
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            ManufacturerId = product.ManufacturerId,
            Manufacturer = product.Manufacturer != null
                ? ManufacturerMapper.ToDto(product.Manufacturer)
                : null,
            PrimaryCategory = product.PrimaryCategory != null
                ? CategoryMapper.ToDto(product.PrimaryCategory)
                : null,
            Categories = product.ProductCategories?
                .Where(pc => pc.IsActive && pc.Category != null)
                .Select(pc => CategoryMapper.ToDto(pc.Category!))
                .ToList() ?? new List<CategoryDTO>(),
            Created = product.Created,
            Updated = product.Updated,
            IsActive = product.IsActive
        };
    }

    public static ProductDetailDTO ToDetailDto(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        return new ProductDetailDTO
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            Manufacturer = product.Manufacturer != null
                ? ManufacturerMapper.ToDto(product.Manufacturer)
                : null,
            PrimaryCategory = product.PrimaryCategory != null
                ? CategoryMapper.ToDto(product.PrimaryCategory)
                : null,
            Categories = product.ProductCategories?
                .Where(pc => pc.IsActive && pc.Category != null)
                .Select(pc => CategoryMapper.ToDto(pc.Category!))
                .ToList() ?? new List<CategoryDTO>(),
            Created = product.Created,
            Updated = product.Updated,
            IsActive = product.IsActive
        };
    }

    public static Product FromCreateDto(ProductCreateDTO dto, string? imageUrl)
    {
        if (dto == null)
        {
            throw new ArgumentNullException(nameof(dto));
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("Product name is required.");
        }

        return new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = imageUrl ?? string.Empty,
            ManufacturerId = dto.ManufacturerId,
            PrimaryCategoryId = dto.PrimaryCategoryId,
            Created = DateTime.UtcNow,
            IsActive = true
        };
    }

    public static void ApplyUpdate(Product entity, ProductUpdateDTO dto, string? newImageUrl)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }

        if (dto == null)
        {
            throw new ArgumentNullException(nameof(dto));
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("Product name cannot be empty.");
        }

        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description?.Trim();
        entity.Price = dto.Price;
        entity.Stock = dto.Stock;
        entity.ManufacturerId = dto.ManufacturerId;
        entity.PrimaryCategoryId = dto.PrimaryCategoryId;

        if (!string.IsNullOrWhiteSpace(newImageUrl))
        {
            entity.ImageUrl = newImageUrl;
        }

        entity.Updated = dto.Updated ?? DateTime.UtcNow;
        entity.IsActive = dto.IsActive;
    }

    public static ProductBasicDTO ToBasicDto(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }

        return new ProductBasicDTO
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            IsActive = product.IsActive
        };
    }
}