using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using MusicoStore.Models.Common;
using MusicoStore.Models.Product;

namespace MusicoStore.Mappers
{
    public static class ProductApiMapper
    {
        public static ProductModel ToModel(ProductDTO dto)
        {
            if (dto == null)
                return new ProductModel();

            return new ProductModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl,
                ManufacturerName = dto.Manufacturer?.Name ?? string.Empty,
                PrimaryCategoryName = dto.PrimaryCategory?.Name ?? string.Empty,
                IsActive = dto.IsActive
            };
        }

        public static PaginatedResultModel<ProductModel> ToPaginatedModel(PaginatedResultDTO<ProductDTO> dto)
        {
            return new PaginatedResultModel<ProductModel>
            {
                Items = dto.Items.Select(ToModel).ToList(),
                Page = dto.Page,
                PageSize = dto.PageSize,
                TotalPages = dto.TotalPages,
                TotalCount = dto.TotalCount
            };
        }

        public static List<ProductModel> ToModelList(IEnumerable<ProductDTO> dtos)
        {
            if (dtos == null)
            {
                return new List<ProductModel>();
            }

            return dtos.Select(ToModel).ToList();
        }

        public static ProductDetailModel ToDetailModel(ProductDetailDTO dto)
        {
            if (dto == null)
                return new ProductDetailModel();

            return new ProductDetailModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl,
                Manufacturer = dto.Manufacturer != null
                    ? ManufacturerApiMapper.ToModel(dto.Manufacturer)
                    : null,
                PrimaryCategory = dto.PrimaryCategory != null
                    ? CategoryApiMapper.ToModel(dto.PrimaryCategory)
                    : null,
                Categories = CategoryApiMapper.ToModelList(dto.Categories),
                Created = dto.Created,
                Updated = dto.Updated,
                IsActive = dto.IsActive
            };
        }

        public static ProductBasicModel ToBasicModel(ProductBasicDTO dto)
        {
            if (dto == null)
                return new ProductBasicModel();

            return new ProductBasicModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                IsActive = dto.IsActive
            };
        }

        public static List<ProductBasicModel> ToBasicModelList(IEnumerable<ProductBasicDTO> dtos)
        {
            if (dtos == null)
                return new List<ProductBasicModel>();

            return dtos.Select(ToBasicModel).ToList();
        }


        /* ------- To DTOs ------- */
        public static ProductCreateDTO ToCreateDto(ProductCreateModel model)
        {
            return new ProductCreateDTO
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Stock = model.Stock,
                Image = model.Image,
                ManufacturerId = model.ManufacturerId,
                PrimaryCategoryId = model.PrimaryCategoryId,
                CategoryIds = model.CategoryIds
            };
        }

        public static ProductUpdateDTO ToUpdateDto(ProductUpdateModel model)
        {
            return new ProductUpdateDTO
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                Stock = model.Stock,
                Image = model.Image,
                ManufacturerId = model.ManufacturerId,
                PrimaryCategoryId = model.PrimaryCategoryId,
                CategoryIds = model.CategoryIds,
                IsActive = model.IsActive
            };
        }

        public static ProductFilterDTO ToFilterDto(ProductFilterModel model)
        {
            return new ProductFilterDTO
            {
                Name = model.Name,
                Description = model.Description,
                MinPrice = model.MinPrice,
                MaxPrice = model.MaxPrice,
                ManufacturerId = model.ManufacturerId,
                Manufacturer = model.Manufacturer,
                CategoryIds = model.CategoryIds,
                OnlyInStock = model.OnlyInStock,
                OnlyActive = model.OnlyActive
            };
        }
    }
}
