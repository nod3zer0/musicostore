using BusinessLayer.DTOs.Search;
using BusinessLayer.Services.Search;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.Controllers
{
    public class SearchController : Controller
    {
        private readonly ISearchService _searchService;
        private readonly ILogger<SearchController> _logger;

        public SearchController(ISearchService searchService, ILogger<SearchController> logger)
        {
            _searchService = searchService;
            _logger = logger;
        }

        /// <summary>
        /// Quick search endpoint for AJAX dropdown
        /// Returns JSON with top 5 results per entity type
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Quick(string q, CancellationToken ct = default)
        {
            try
            {
                // Validate search term
                if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
                {
                    return BadRequest(new { message = "Search term must be at least 2 characters" });
                }

                // Call Business Layer service directly (NO HTTP calls)
                var results = await _searchService.QuickSearchAsync(q, ct);

                // Return JSON for AJAX consumption
                return Json(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing quick search for term: {SearchTerm}", q);
                return StatusCode(500, new { message = "Search failed. Please try again." });
            }
        }

        /// <summary>
        /// Optional: Paginated product search for dedicated search results page
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Products(string q, int page = 1, int pageSize = 20, CancellationToken ct = default)
        {
            try
            {
                var pagination = new PaginationDTO
                {
                    PageNumber = page,
                    PageSize = pageSize
                };

                var results = await _searchService.SearchProductsAsync(q ?? string.Empty, pagination, ct);
                return Json(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing paginated product search");
                return StatusCode(500, new { message = "Search failed. Please try again." });
            }
        }

        /// <summary>
        /// Optional: Full search results page view (if implementing dedicated page)
        /// </summary>
        public async Task<IActionResult> Results(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.SearchTerm = q;
            await Task.CompletedTask;
            return View();
        }
    }
}
