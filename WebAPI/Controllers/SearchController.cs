using BusinessLayer.Services.Search;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.Search;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : Controller
    {
        private readonly ISearchService _searchService;

        public SearchController(ISearchService searchService)
        {
            _searchService = searchService;
        }

        /// <summary>
        /// Quick search endpoint for dropdown - returns top 5 of each entity type
        /// </summary>
        /// <param name="q">Search term (minimum 2 characters)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Unified search results with products, categories, and manufacturers</returns>
        [HttpGet("quick")]
        public async Task<IActionResult> QuickSearch(
            [FromQuery] string q,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            {
                return BadRequest(new { message = "Search term must be at least 2 characters" });
            }

            var dto = await _searchService.QuickSearchAsync(q, ct);
            var model = SearchApiMapper.ToModel(dto);

            return Ok(model);
        }

        /// <summary>
        /// Full search for products with pagination
        /// </summary>
        /// <param name="q">Search term</param>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 20)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Paginated product search results</returns>
        [HttpGet("products")]
        public async Task<IActionResult> SearchProducts(
            [FromQuery] string q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest(new { message = "Search term is required" });
            }

            var pagination = new PaginationModel { PageNumber = page, PageSize = pageSize };
            var dto = await _searchService.SearchProductsAsync(
                q,
                SearchApiMapper.ToPaginationDto(pagination),
                ct);
            var model = SearchApiMapper.ToPagedModel(dto, SearchApiMapper.ToProductModel);

            return Ok(model);
        }

        /// <summary>
        /// Full search for categories with pagination
        /// </summary>
        /// <param name="q">Search term</param>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 20)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Paginated category search results</returns>
        [HttpGet("categories")]
        public async Task<IActionResult> SearchCategories(
            [FromQuery] string q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest(new { message = "Search term is required" });
            }

            var pagination = new PaginationModel { PageNumber = page, PageSize = pageSize };
            var dto = await _searchService.SearchCategoriesAsync(
                q,
                SearchApiMapper.ToPaginationDto(pagination),
                ct);
            var model = SearchApiMapper.ToPagedModel(dto, SearchApiMapper.ToCategoryModel);

            return Ok(model);
        }

        /// <summary>
        /// Full search for manufacturers with pagination
        /// </summary>
        /// <param name="q">Search term</param>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 20)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Paginated manufacturer search results</returns>
        [HttpGet("manufacturers")]
        public async Task<IActionResult> SearchManufacturers(
            [FromQuery] string q,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return BadRequest(new { message = "Search term is required" });
            }

            var pagination = new PaginationModel { PageNumber = page, PageSize = pageSize };
            var dto = await _searchService.SearchManufacturersAsync(
                q,
                SearchApiMapper.ToPaginationDto(pagination),
                ct);
            var model = SearchApiMapper.ToPagedModel(dto, SearchApiMapper.ToManufacturerModel);

            return Ok(model);
        }
    }
}
