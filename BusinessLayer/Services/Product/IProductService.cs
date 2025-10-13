using BusinessLayer.DTOs.Product;

namespace BusinessLayer.Services.Products
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDTO>> GetAllAsync(
            string? name,
            string? description,
            decimal? minPrice,
            decimal? maxPrice,
            int? manufacturerId,
            string? manufacturer,
            ICollection<int>? categoryIds,
            bool onlyInStock,
            bool onlyActive,
            CancellationToken ct);

        Task<ProductDetailDTO?> GetDetailAsync(int id, CancellationToken ct);
        Task<int> CreateAsync(ProductCreateDTO dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, ProductUpdateDTO dto, CancellationToken ct);
        Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    }
}
