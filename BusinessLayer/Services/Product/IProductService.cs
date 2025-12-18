using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;

namespace BusinessLayer.Services.Products
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDTO>> GetAllAsync(
            ProductFilterDTO filter,
            CancellationToken ct);

        Task<PaginatedResultDTO<ProductDTO>> GetAllAsyncPaginated(
            ProductFilterDTO filter,
            CancellationToken ct,
            int page = 1,
            int? pageSize = null);

        Task<ProductDetailDTO?> GetDetailAsync(int id, CancellationToken ct);
        Task<int> CreateAsync(ProductCreateDTO dto, CancellationToken ct, int? UserId = null);
        Task<bool> UpdateAsync(int id, ProductUpdateDTO dto, bool allowInactive, CancellationToken ct, int? UserId = null);
        Task<bool> SoftDeleteAsync(int id, CancellationToken ct, int? UserId = null);
    }
}
