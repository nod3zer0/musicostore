using BusinessLayer.DTOs.Search;
using MusicoStore.Models.Search;

namespace MusicoStore.Mappers
{
    public static class SearchApiMapper
    {
        public static UnifiedSearchResultModel ToModel(UnifiedSearchResultDTO dto)
        {
            return new UnifiedSearchResultModel
            {
                Products = dto.Products.Select(ToProductModel).ToList(),
                Categories = dto.Categories.Select(ToCategoryModel).ToList(),
                Manufacturers = dto.Manufacturers.Select(ToManufacturerModel).ToList()
            };
        }

        public static ProductSearchResultModel ToProductModel(ProductSearchResultDTO dto)
        {
            return new ProductSearchResultModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,
                ManufacturerName = dto.ManufacturerName
            };
        }

        public static CategorySearchResultModel ToCategoryModel(CategorySearchResultDTO dto)
        {
            return new CategorySearchResultModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                ProductCount = dto.ProductCount
            };
        }

        public static ManufacturerSearchResultModel ToManufacturerModel(ManufacturerSearchResultDTO dto)
        {
            return new ManufacturerSearchResultModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                Country = dto.Country,
                ProductCount = dto.ProductCount
            };
        }

        public static PagedResultModel<TModel> ToPagedModel<TDto, TModel>(
            PagedResultDTO<TDto> dto,
            Func<TDto, TModel> mapper)
        {
            return new PagedResultModel<TModel>
            {
                Items = dto.Items.Select(mapper).ToList(),
                TotalCount = dto.TotalCount,
                PageNumber = dto.PageNumber,
                PageSize = dto.PageSize,
                TotalPages = dto.TotalPages,
                HasPreviousPage = dto.HasPreviousPage,
                HasNextPage = dto.HasNextPage
            };
        }

        public static PaginationDTO ToPaginationDto(PaginationModel model)
        {
            return new PaginationDTO
            {
                PageNumber = model.PageNumber,
                PageSize = model.PageSize
            };
        }
    }
}
