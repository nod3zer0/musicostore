using BusinessLayer.DTOs.Search;

namespace BusinessLayer.Services.Search
{
    public interface ISearchService
    {
        Task<UnifiedSearchResultDTO> QuickSearchAsync(
            string searchTerm,
            CancellationToken ct = default);

        Task<PagedResultDTO<ProductSearchResultDTO>> SearchProductsAsync(
            string searchTerm,
            PaginationDTO pagination,
            CancellationToken ct = default);

        Task<PagedResultDTO<CategorySearchResultDTO>> SearchCategoriesAsync(
            string searchTerm,
            PaginationDTO pagination,
            CancellationToken ct = default);

        Task<PagedResultDTO<ManufacturerSearchResultDTO>> SearchManufacturersAsync(
            string searchTerm,
            PaginationDTO pagination,
            CancellationToken ct = default);
    }
}
