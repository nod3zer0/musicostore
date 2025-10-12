using BusinessLayer.DTOs.Product;
using DataAccessLayer.Models;
using Infrastructure.Models;
using Microsoft.AspNetCore.Http;

public static class ProductMapper
{
    public static ProductDTO ToDto(Product p) => new ProductDTO
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        ImageUrl = p.ImageUrl,
        ManufacturerId = p.ManufacturerId,
        CategoryIds = p.ProductCategories?.Where(pc => pc.IsActive).Select(pc => pc.CategoryID).ToList() ?? new List<int>(),
        Created = p.Created,
        Updated = p.Updated,
        IsActive = p.IsActive
    };

    public static ProductDetailDTO ToDetailDto(Product p) => new ProductDetailDTO
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        ImageUrl = p.ImageUrl,
        ManufacturerId = p.ManufacturerId,
        ManufacturerName = p.Manufacturer?.Name ?? string.Empty,
        ManufacturerDescription = p.Manufacturer?.Description ?? string.Empty,
        ManufacturerCountry = p.Manufacturer?.Country ?? string.Empty,
        ManufacturerWebsite = p.Manufacturer?.Website ?? string.Empty,
        Categories = p.ProductCategories?
            .Where(pc => pc.IsActive && pc.Category != null)
            .Select(pc => new CategoryInfo
            {
                Id = pc.Category!.Id,
                Name = pc.Category.Name,
                Description = pc.Category.Description
            })
            .ToList() ?? new List<CategoryInfo>(),
        Created = p.Created,
        Updated = p.Updated,
        IsActive = p.IsActive
    };

    public static Product FromCreateDto(ProductCreateDTO dto, string? imageUrl)
    {
        return new Product
        {
            Name = dto.Name?.Trim() ?? string.Empty,
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            ImageUrl = imageUrl ?? string.Empty,
            ManufacturerId = dto.ManufacturerId,
            Created = DateTime.UtcNow,
            IsActive = true
        };
    }

    public static void ApplyUpdate(Product entity, ProductUpdateDTO dto, string? newImageUrl)
    {
        entity.Name = dto.Name?.Trim() ?? entity.Name;
        entity.Description = dto.Description?.Trim();
        entity.Price = dto.Price;
        entity.Stock = dto.Stock;
        entity.ManufacturerId = dto.ManufacturerId;

        if (!string.IsNullOrWhiteSpace(newImageUrl))
            entity.ImageUrl = newImageUrl;

        entity.Updated = dto.Updated ?? DateTime.UtcNow;
        entity.IsActive = dto.IsActive;
    }

    public static Image? ToImageEntity(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return null;

        using var ms = new MemoryStream();
        file.CopyTo(ms);

        return new Image
        {
            Data = ms.ToArray(),
            FilePath = file.FileName
        };
    }
}