using BusinessLayer.DTOs.Category;
using BusinessLayer.DTOs.Search;

namespace BusinessLayer.Services.Category
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDTO>> GetAllAsync(CancellationToken ct);
        Task<IReadOnlyList<CategoryDTO>> GetAllActiveAsync(CancellationToken ct);
        Task<PagedResultDTO<CategoryDTO>> GetPaginatedAsync(bool onlyActive, PaginationDTO pagination, CancellationToken ct);
        Task<IReadOnlyList<CategoryDetailDTO>> GetActiveParentCategoriesAsync(CancellationToken ct);
        Task<CategoryDetailDTO?> GetActiveDetailAsync(int id, CancellationToken ct);
        Task<CategoryDetailDTO?> GetDetailAsync(int id, CancellationToken ct);
        Task<int> CreateAsync(CategoryCreateDTO dto, CancellationToken ct);
        Task<bool> UpdateAsync(int id, CategoryUpdateDTO dto, bool allowInactive, CancellationToken ct);
        Task<bool> SoftDeleteAsync(int id, CancellationToken ct);
        Task<IReadOnlyList<int>> GetAllDescendantCategoryIdsAsync(int categoryId, CancellationToken ct);
    }
}
