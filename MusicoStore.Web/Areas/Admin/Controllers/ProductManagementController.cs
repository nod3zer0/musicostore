using System.Security.Claims;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.Category;
using BusinessLayer.Services.Manufacturer;
using BusinessLayer.Services.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductManagementController : Controller
    {
        private const int DefaultPageSize = 20;

        private readonly IProductService _productService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<ProductManagementController> _logger;

        public ProductManagementController(
            IProductService productService,
            IManufacturerService manufacturerService,
            ICategoryService categoryService,
            ILogger<ProductManagementController> logger)
        {
            _productService = productService;
            _manufacturerService = manufacturerService;
            _categoryService = categoryService;
            _logger = logger;
        }

        // GET: Admin/ProductManagement
        public async Task<IActionResult> Index(
            [FromQuery] ProductFilterDTO filter,
            int page = 1,
            int? pageSize = null,
            CancellationToken ct = default)
        {
            filter ??= new ProductFilterDTO();

            if (!Request.Query.ContainsKey(nameof(ProductFilterDTO.OnlyActive)))
            {
                filter.OnlyActive = false;
            }

            if (page < 1) page = 1;

            var effectivePageSize = pageSize ?? DefaultPageSize;
            if (effectivePageSize < 1) effectivePageSize = DefaultPageSize;

            try
            {
                var result = await _productService.GetAllAsyncPaginated(filter, ct, page, effectivePageSize);

                await FillFilterDropdownsAsync(filter, ct);

                ViewBag.Filter = filter;
                ViewBag.Page = result.Page;
                ViewBag.PageSize = result.PageSize;

                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products");
                TempData["ErrorMessage"] = "Failed to load products.";

                await FillFilterDropdownsAsync(filter, ct);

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

        // GET: Admin/ProductManagement/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var product = await _productService.GetDetailAsync(id, ct);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product details {ProductId}", id);
                TempData["ErrorMessage"] = "Failed to load product details.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/ProductManagement/Create
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await FillCreateEditDropdownsAsync(
                selectedManufacturerId: null,
                selectedPrimaryCategoryId: null,
                selectedCategoryIds: null,
                ct);

            return View(new ProductCreateDTO());
        }

        // POST: Admin/ProductManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateDTO dto, CancellationToken ct = default)
        {
            NormalizeCategories(dto);

            if (!ModelState.IsValid)
            {
                await FillCreateEditDropdownsAsync(dto.ManufacturerId, dto.PrimaryCategoryId, dto.CategoryIds, ct);
                return View(dto);
            }

            try
            {
                var userId = GetCurrentUserId();

                _logger.LogInformation(
                    "Admin creating product. UserId={UserId}, PrimaryCategoryId={Primary}, CategoryIds=[{Ids}]",
                    userId,
                    dto.PrimaryCategoryId,
                    string.Join(",", dto.CategoryIds ?? new List<int>()));

                var id = await _productService.CreateAsync(dto, ct, UserId: userId);

                _logger.LogInformation("Admin created product {ProductId}", id);
                TempData["SuccessMessage"] = "Product created successfully.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating product");
                ModelState.AddModelError("", ex.Message);

                await FillCreateEditDropdownsAsync(dto.ManufacturerId, dto.PrimaryCategoryId, dto.CategoryIds, ct);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                TempData["ErrorMessage"] = "Failed to create product.";

                await FillCreateEditDropdownsAsync(dto.ManufacturerId, dto.PrimaryCategoryId, dto.CategoryIds, ct);
                return View(dto);
            }
        }

        // GET: Admin/ProductManagement/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _productService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                var manufacturerId = detail.Manufacturer?.Id ?? detail.ManufacturerIdFallback();
                var primaryCategoryId = detail.PrimaryCategory?.Id ?? 0;

                var categoryIds = detail.Categories?.Select(c => c.Id).Distinct().ToList() ?? new List<int>();
                if (primaryCategoryId > 0 && !categoryIds.Contains(primaryCategoryId))
                    categoryIds.Add(primaryCategoryId);

                var dto = new ProductUpdateDTO
                {
                    Name = detail.Name,
                    Description = detail.Description,
                    Price = detail.Price,
                    Stock = detail.Stock,
                    ManufacturerId = manufacturerId,
                    PrimaryCategoryId = primaryCategoryId,
                    CategoryIds = categoryIds,
                    IsActive = detail.IsActive,
                    Updated = detail.Updated
                };

                NormalizeCategories(dto);

                await FillCreateEditDropdownsAsync(dto.ManufacturerId, dto.PrimaryCategoryId, dto.CategoryIds, ct);

                ViewBag.ProductId = id;
                ViewBag.ImageUrl = detail.ImageUrl;

                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product for edit {ProductId}", id);
                TempData["ErrorMessage"] = "Failed to load product.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/ProductManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ProductUpdateDTO dto,
            bool allowInactive = true,
            CancellationToken ct = default)
        {
            NormalizeCategories(dto);

            if (!ModelState.IsValid)
            {
                await FillCreateEditDropdownsAsync(dto.ManufacturerId, dto.PrimaryCategoryId, dto.CategoryIds, ct);
                ViewBag.ProductId = id;
                return View(dto);
            }

            try
            {
                var userId = GetCurrentUserId();

                _logger.LogInformation(
                    "Admin updating product {ProductId}. UserId={UserId}, PrimaryCategoryId={Primary}, CategoryIds=[{Ids}]",
                    id,
                    userId,
                    dto.PrimaryCategoryId,
                    string.Join(",", dto.CategoryIds ?? new List<int>()));

                var ok = await _productService.UpdateAsync(id, dto, allowInactive, ct, UserId: userId);
                if (!ok)
                {
                    TempData["ErrorMessage"] = "Product not found or update failed.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation("Admin updated product {ProductId}", id);
                TempData["SuccessMessage"] = "Product updated successfully.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating product {ProductId}", id);
                ModelState.AddModelError("", ex.Message);

                await FillCreateEditDropdownsAsync(dto.ManufacturerId, dto.PrimaryCategoryId, dto.CategoryIds, ct);
                ViewBag.ProductId = id;

                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                TempData["ErrorMessage"] = "Failed to update product.";
                return RedirectToAction(nameof(Edit), new { id });
            }
        }

        // GET: Admin/ProductManagement/Delete/5
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _productService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product for delete {ProductId}", id);
                TempData["ErrorMessage"] = "Failed to load product.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/ProductManagement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            try
            {
                var userId = GetCurrentUserId();

                var ok = await _productService.SoftDeleteAsync(id, ct, UserId: userId);
                if (ok)
                {
                    _logger.LogInformation("Admin deleted product {ProductId}. UserId={UserId}", id, userId);
                    TempData["SuccessMessage"] = "Product deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Product not found or already deleted.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error deleting product {ProductId}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Delete), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                TempData["ErrorMessage"] = "Failed to delete product.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        private async Task FillFilterDropdownsAsync(ProductFilterDTO filter, CancellationToken ct)
        {
            var manufacturers = await _manufacturerService.GetAllAsync(ct);
            ViewBag.Manufacturers = manufacturers
                .Select(m => new SelectListItem(
                    text: m.Name + (m.IsActive ? "" : " (inactive)"),
                    value: m.Id.ToString(),
                    selected: filter.ManufacturerId == m.Id))
                .ToList();

            var categories = await _categoryService.GetAllAsync(ct);
            var selected = filter.CategoryIds?.ToHashSet() ?? new HashSet<int>();

            ViewBag.Categories = categories
                .Select(c => new SelectListItem(
                    text: c.Name + (c.IsActive ? "" : " (inactive)"),
                    value: c.Id.ToString(),
                    selected: selected.Contains(c.Id)))
                .ToList();
        }

        private async Task FillCreateEditDropdownsAsync(
            int? selectedManufacturerId,
            int? selectedPrimaryCategoryId,
            List<int>? selectedCategoryIds,
            CancellationToken ct)
        {
            var manufacturers = await _manufacturerService.GetAllAsync(ct);
            ViewBag.Manufacturers = manufacturers
                .Select(m => new SelectListItem(
                    text: m.Name + (m.IsActive ? "" : " (inactive)"),
                    value: m.Id.ToString(),
                    selected: selectedManufacturerId == m.Id))
                .ToList();

            var categories = await _categoryService.GetAllAsync(ct);

            ViewBag.PrimaryCategories = categories
                .Select(c => new SelectListItem(
                    text: c.Name + (c.IsActive ? "" : " (inactive)"),
                    value: c.Id.ToString(),
                    selected: selectedPrimaryCategoryId == c.Id))
                .ToList();

            var selected = (selectedCategoryIds ?? new List<int>()).ToHashSet();
            ViewBag.Categories = categories
                .Select(c => new SelectListItem(
                    text: c.Name + (c.IsActive ? "" : " (inactive)"),
                    value: c.Id.ToString(),
                    selected: selected.Contains(c.Id)))
                .ToList();
        }

        private static void NormalizeCategories(ProductCreateDTO dto)
        {
            dto.CategoryIds ??= new List<int>();
            if (dto.PrimaryCategoryId > 0 && !dto.CategoryIds.Contains(dto.PrimaryCategoryId))
                dto.CategoryIds.Add(dto.PrimaryCategoryId);
        }

        private static void NormalizeCategories(ProductUpdateDTO dto)
        {
            dto.CategoryIds ??= new List<int>();
            if (dto.PrimaryCategoryId > 0 && !dto.CategoryIds.Contains(dto.PrimaryCategoryId))
                dto.CategoryIds.Add(dto.PrimaryCategoryId);
        }

        private int? GetCurrentUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out var id) ? id : null;
        }
    }

    internal static class ProductDetailDtoExtensions
    {
        public static int ManufacturerIdFallback(this ProductDetailDTO detail)
        {
            return 0;
        }
    }
}
