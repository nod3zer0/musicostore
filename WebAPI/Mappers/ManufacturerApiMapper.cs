using BusinessLayer.DTOs.Manufacturer;
using MusicoStore.Models.Manufacturer;
using MusicoStore.Models.Product;

namespace MusicoStore.Mappers
{
    public static class ManufacturerApiMapper
    {
        public static ManufacturerModel ToModel(ManufacturerDTO dto)
        {
            if (dto == null)
            {
                return new ManufacturerModel();
            }

            return new ManufacturerModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Country = dto.Country,
                Website = dto.Website
            };
        }

        public static List<ManufacturerModel> ToModelList(IEnumerable<ManufacturerDTO> dtos)
        {
            if (dtos == null)
                return new List<ManufacturerModel>();

            return dtos.Select(ToModel).ToList();
        }

        public static ManufacturerDetailModel ToDetailModel(ManufacturerDetailDTO dto)
        {
            if (dto == null)
                return new ManufacturerDetailModel();

            return new ManufacturerDetailModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Country = dto.Country,
                Website = dto.Website,
                IsActive = dto.IsActive,
                Products = dto.Products?.Select(p => new ProductBasicModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    IsActive = p.IsActive
                }).ToList() ?? new List<ProductBasicModel>()
            };
        }

        /* ------- To DTOs ------- */
        public static ManufacturerCreateDTO ToCreateDto(ManufacturerCreateModel model)
        {
            return new ManufacturerCreateDTO
            {
                Name = model.Name,
                Description = model.Description,
                Country = model.Country,
                Website = model.Website
            };
        }

        public static ManufacturerUpdateDTO ToUpdateDto(ManufacturerUpdateModel model)
        {
            return new ManufacturerUpdateDTO
            {
                Name = model.Name,
                Description = model.Description,
                Country = model.Country,
                Website = model.Website,
                IsActive = model.IsActive
            };
        }
    }
}
