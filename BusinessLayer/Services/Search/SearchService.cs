using BusinessLayer.DTOs.Search;
using BusinessLayer.QueryObjects.Category;
using BusinessLayer.QueryObjects.Manufacturer;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BusinessLayer.Services.Search
{
    public class SearchService : ISearchService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<SearchService> _logger;

        public SearchService(MusicoStoreDBContext db, ILogger<SearchService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<UnifiedSearchResultDTO> QuickSearchAsync(
            string searchTerm,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new UnifiedSearchResultDTO();
            }

            var term = searchTerm.Trim();

            // Run all three queries in parallel
            var productsTask = SearchProductsInternalAsync(term, maxResults: 5, ct);
            var categoriesTask = SearchCategoriesInternalAsync(term, maxResults: 5, ct);
            var manufacturersTask = SearchManufacturersInternalAsync(term, maxResults: 5, ct);

            await Task.WhenAll(productsTask, categoriesTask, manufacturersTask);

            return new UnifiedSearchResultDTO
            {
                Products = await productsTask,
                Categories = await categoriesTask,
                Manufacturers = await manufacturersTask
            };
        }

        public async Task<PagedResultDTO<ProductSearchResultDTO>> SearchProductsAsync(
            string searchTerm,
            PaginationDTO pagination,
            CancellationToken ct = default)
        {
            var term = searchTerm?.Trim() ?? string.Empty;

            var baseQuery = _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(term))
            {
                var lowerTerm = term.ToLower();
                baseQuery = baseQuery.Where(p =>
                    p.Name.ToLower().Contains(lowerTerm) ||
                    (p.Description != null && p.Description.ToLower().Contains(lowerTerm)));
            }

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderBy(p => p.Name)
                .Skip(pagination.Skip)
                .Take(pagination.PageSize)
                .Select(p => new ProductSearchResultDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    ManufacturerName = p.Manufacturer != null ? p.Manufacturer.Name : ""
                })
                .ToListAsync(ct);

            return new PagedResultDTO<ProductSearchResultDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<PagedResultDTO<CategorySearchResultDTO>> SearchCategoriesAsync(
            string searchTerm,
            PaginationDTO pagination,
            CancellationToken ct = default)
        {
            var term = searchTerm?.Trim() ?? string.Empty;

            var filter = new CategoryFilterDTO
            {
                SearchTerm = term,
                OnlyActive = true
            };

            var baseQuery = CategoryQueryBuilder.BuildQuery(_db.Categories, filter);

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderBy(c => c.Name)
                .Skip(pagination.Skip)
                .Take(pagination.PageSize)
                .Select(c => new CategorySearchResultDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProductCount = _db.ProductCategories.Count(pc => pc.CategoryID == c.Id && pc.IsActive)
                })
                .ToListAsync(ct);

            return new PagedResultDTO<CategorySearchResultDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        public async Task<PagedResultDTO<ManufacturerSearchResultDTO>> SearchManufacturersAsync(
            string searchTerm,
            PaginationDTO pagination,
            CancellationToken ct = default)
        {
            var term = searchTerm?.Trim() ?? string.Empty;

            var filter = new ManufacturerFilterDTO
            {
                SearchTerm = term,
                OnlyActive = true
            };

            var baseQuery = ManufacturerQueryBuilder.BuildQuery(_db.Manufacturers, filter);

            var totalCount = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderBy(m => m.Name)
                .Skip(pagination.Skip)
                .Take(pagination.PageSize)
                .Select(m => new ManufacturerSearchResultDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Country = m.Country,
                    ProductCount = _db.Products.Count(p => p.ManufacturerId == m.Id && p.IsActive)
                })
                .ToListAsync(ct);

            return new PagedResultDTO<ManufacturerSearchResultDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize
            };
        }

        // Private helper methods for internal searches
        private async Task<List<ProductSearchResultDTO>> SearchProductsInternalAsync(
            string term,
            int maxResults,
            CancellationToken ct)
        {
            var lowerTerm = term.ToLower();
            return await _db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Where(p =>
                    p.Name.ToLower().Contains(lowerTerm) ||
                    (p.Description != null && p.Description.ToLower().Contains(lowerTerm)))
                .OrderBy(p => p.Name)
                .Take(maxResults)
                .Select(p => new ProductSearchResultDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    ManufacturerName = p.Manufacturer != null ? p.Manufacturer.Name : ""
                })
                .ToListAsync(ct);
        }

        private async Task<List<CategorySearchResultDTO>> SearchCategoriesInternalAsync(
            string term,
            int maxResults,
            CancellationToken ct)
        {
            var filter = new CategoryFilterDTO
            {
                SearchTerm = term,
                OnlyActive = true
            };

            return await CategoryQueryBuilder.BuildQuery(_db.Categories, filter)
                .OrderBy(c => c.Name)
                .Take(maxResults)
                .Select(c => new CategorySearchResultDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    ProductCount = _db.ProductCategories.Count(pc => pc.CategoryID == c.Id && pc.IsActive)
                })
                .ToListAsync(ct);
        }

        private async Task<List<ManufacturerSearchResultDTO>> SearchManufacturersInternalAsync(
            string term,
            int maxResults,
            CancellationToken ct)
        {
            var filter = new ManufacturerFilterDTO
            {
                SearchTerm = term,
                OnlyActive = true
            };

            return await ManufacturerQueryBuilder.BuildQuery(_db.Manufacturers, filter)
                .OrderBy(m => m.Name)
                .Take(maxResults)
                .Select(m => new ManufacturerSearchResultDTO
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Country = m.Country,
                    ProductCount = _db.Products.Count(p => p.ManufacturerId == m.Id && p.IsActive)
                })
                .ToListAsync(ct);
        }
    }
}
