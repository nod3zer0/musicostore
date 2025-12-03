using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;

namespace BusinessLayer.Services.Products
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductDTO>> GetAllAsync(
            ProductFilterDTO filter,
            CancellationToken ct);

        Task<ProductDetailDTO?> GetDetailAsync(int id, CancellationToken ct);
        Task<int> CreateAsync(ProductCreateDTO dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, ProductUpdateDTO dto, bool allowInactive, CancellationToken ct);
        Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
    }
}
