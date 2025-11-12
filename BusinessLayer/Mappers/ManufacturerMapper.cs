using BusinessLayer.DTOs.Manufacturer;
using BusinessLayer.DTOs.Product;
using DataAccessLayer.Models;


namespace BusinessLayer.Mappers
{
    public static class ManufacturerMapper
    {
        public static ManufacturerDTO ToDto(Manufacturer manufacturer)
        {
            if (manufacturer == null)
            {
                throw new ArgumentNullException(nameof(manufacturer));
            }

            return new ManufacturerDTO
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Description = manufacturer.Description,
                Country = manufacturer.Country,
                Website = manufacturer.Website,
                IsActive = manufacturer.IsActive
            };
        }

        public static ManufacturerDetailDTO ToDetailDto(Manufacturer manufacturer)
        {
            if (manufacturer == null)
            {
                throw new ArgumentNullException(nameof(manufacturer));
            }

            return new ManufacturerDetailDTO
            {
                Id = manufacturer.Id,
                Name = manufacturer.Name,
                Description = manufacturer.Description,
                Country = manufacturer.Country,
                Website = manufacturer.Website,
                Created = manufacturer.Created,
                Updated = manufacturer.Updated,
                IsActive = manufacturer.IsActive,
                Products = manufacturer.Products?
                    .Where(p => p.IsActive)
                    .Select(ProductMapper.ToBasicDto)
                    .ToList() ?? new List<ProductBasicDTO>()
            };
        }

        public static Manufacturer FromCreateDto(ManufacturerCreateDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new ArgumentException("Manufacturer name is required.");
            }

            return new Manufacturer
            {
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                Country = dto.Country.Trim(),
                Website = dto.Website.Trim(),
                Created = DateTime.UtcNow,
                IsActive = true
            };
        }

        public static void ApplyUpdate(Manufacturer entity, ManufacturerUpdateDTO dto)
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
                throw new ArgumentException("Manufacturer name cannot be empty.");
            }

            entity.Name = dto.Name.Trim();
            entity.Description = dto.Description?.Trim();
            entity.Country = dto.Country.Trim();
            entity.Website = dto.Website.Trim();
            entity.IsActive = dto.IsActive;
            entity.Updated = dto.Updated ?? DateTime.UtcNow;
        }
    }
}
