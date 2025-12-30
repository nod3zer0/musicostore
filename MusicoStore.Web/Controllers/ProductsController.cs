using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.Category;
using BusinessLayer.Services.Manufacturer;
using BusinessLayer.Services.Products;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicoStore.Web.Constants;
using MusicoStore.Web.Helpers;

namespace MusicoStore.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IProductService productService,
            ICategoryService categoryService,
            IManufacturerService manufacturerService,
            ILogger<ProductsController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _manufacturerService = manufacturerService;
            _logger = logger;
        }

        // GET: /Products
        public async Task<IActionResult> Index(
            [FromQuery] ProductFilterDTO filter,
            int? categoryId,
            int page = 1,
            int? pageSize = null,
            CancellationToken ct = default)
        {
            filter ??= new ProductFilterDTO();

            filter.OnlyActive = true;
            filter.OnlyInStock = true;

            // If a category is selected, include it and all its subcategories
            if (categoryId.HasValue)
            {
                var categoryIds = await _categoryService.GetAllDescendantCategoryIdsAsync(categoryId.Value, ct);
                filter.CategoryIds = new List<int>(categoryIds);
            }


            if (page < 1)
            {
                page = 1;
            }

            var effectivePageSize = pageSize ?? PaginationDefaults.PublicPageSize;
            if (effectivePageSize < 1) effectivePageSize = PaginationDefaults.PublicPageSize;

            try
            {
                var result = await _productService.GetAllAsyncPaginated(filter, ct, page, effectivePageSize);

                await FilterDropdownHelper.FillProductFilterDropdownsAsync(_manufacturerService, _categoryService, filter, ViewBag, ct);

                ViewBag.Filter = filter;
                ViewBag.Page = result.Page;
                ViewBag.PageSize = result.PageSize;

                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products (public)");
                TempData[TempDataKeys.ErrorMessage] = "Failed to load products.";

                await FilterDropdownHelper.FillProductFilterDropdownsAsync(_manufacturerService, _categoryService, filter, ViewBag, ct);

                ViewBag.Filter = filter;
                ViewBag.Page = page;
                ViewBag.PageSize = effectivePageSize;

                return View(new PaginatedResultDTO<ProductDTO>
                {
                    Items = Array.Empty<ProductDTO>(),
                    Page = page,
                    PageSize = effectivePageSize,
                    TotalPages = 0,
                    TotalCount = 0
                });
            }
        }

        // GET: /Products/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _productService.GetDetailAsync(id, ct);

                if (detail == null || !detail.IsActive)
                {
                    TempData[TempDataKeys.ErrorMessage] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product details (public) {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to load product details.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
