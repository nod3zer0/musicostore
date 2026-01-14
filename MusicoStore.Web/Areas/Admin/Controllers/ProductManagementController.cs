using Bogus.DataSets;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.Category;
using BusinessLayer.Services.Manufacturer;
using BusinessLayer.Services.Products;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicoStore.Web.Areas.Admin.ViewModels.ProductManagement;
using MusicoStore.Web.Constants;
using MusicoStore.Web.Helpers;
using System.Security.Claims;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductManagementController : Controller
    {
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

            var effectivePageSize = pageSize ?? PaginationDefaults.AdminPageSize;
            if (effectivePageSize < 1) effectivePageSize = PaginationDefaults.AdminPageSize;

            try
            {
                var result = await _productService.GetAllPaginatedAsync(filter, ct, page, effectivePageSize);

                await FilterDropdownHelper.FillProductFilterDropdownsAsync(_manufacturerService, _categoryService, filter, ViewBag, ct);

                ViewBag.Filter = filter;
                ViewBag.Page = result.Page;
                ViewBag.PageSize = result.PageSize;

                return View(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products");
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

        // GET: Admin/ProductManagement/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var product = await _productService.GetDetailAsync(id, ct);
                if (product == null)
                {
                    TempData[TempDataKeys.ErrorMessage] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product details {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to load product details.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/ProductManagement/Create
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            var vm = new ProductCreateViewModel();
            await FillCreateEditDropdownsAsync(vm, ct);
            return View(vm);
        }

        // POST: Admin/ProductManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel vm, CancellationToken ct = default)
        {
            vm.CategoryIds = NormalizeCategories(vm.CategoryIds, vm.PrimaryCategoryId);
            if (!ModelState.IsValid)
            {
                await FillCreateEditDropdownsAsync(vm, ct);
                return View(vm);
            }


            try
            {
                var userId = GetCurrentUserId();

                _logger.LogInformation(
                    "Admin creating product. UserId={UserId}, PrimaryCategoryId={Primary}, CategoryIds=[{Ids}]",
                    userId,
                    vm.PrimaryCategoryId,
                    string.Join(",", vm.CategoryIds ?? new List<int>()));

                var dto = new ProductCreateDTO
                {
                    Name = vm.Name,
                    Description = vm.Description,
                    Price = vm.Price,
                    Stock = vm.Stock,
                    Image = vm.Image,
                    ManufacturerId = vm.ManufacturerId,
                    PrimaryCategoryId = vm.PrimaryCategoryId,
                    CategoryIds = vm.CategoryIds!
                };

                var id = await _productService.CreateAsync(dto, ct, UserId: userId);

                _logger.LogInformation("Admin created product {ProductId}", id);
                TempData[TempDataKeys.SuccessMessage] = "Product created successfully.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating product");
                ModelState.AddModelError("", ex.Message);

                await FillCreateEditDropdownsAsync(vm, ct);
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                TempData[TempDataKeys.ErrorMessage] = "Failed to create product.";

                await FillCreateEditDropdownsAsync(vm, ct);
                return View(vm);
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
                    TempData[TempDataKeys.ErrorMessage] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                if (detail.Manufacturer == null)
                {
                    TempData[TempDataKeys.ErrorMessage] = "Product Manufacturer has to be specified.";
                    return RedirectToAction(nameof(Index));
                }

                var manufacturerId = detail.Manufacturer!.Id;
                var primaryCategoryId = detail.PrimaryCategory?.Id ?? 0;

                var categoryIds = detail.Categories?.Select(c => c.Id).Distinct().ToList() ?? new List<int>();
                if (primaryCategoryId > 0 && !categoryIds.Contains(primaryCategoryId))
                    categoryIds.Add(primaryCategoryId);

                var vm = new ProductEditViewModel
                {
                    Id = id,
                    Name = detail.Name,
                    Description = detail.Description,
                    Price = detail.Price,
                    Stock = detail.Stock,
                    ManufacturerId = manufacturerId,
                    PrimaryCategoryId = primaryCategoryId,
                    CategoryIds = categoryIds,
                    IsActive = detail.IsActive,
                    CurrentImageUrl = detail.ImageUrl
                };

                vm.CategoryIds = NormalizeCategories(vm.CategoryIds, vm.PrimaryCategoryId);
                await FillCreateEditDropdownsAsync(vm, ct);
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product for edit {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to load product.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/ProductManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ProductEditViewModel vm,
            bool allowInactive = true,
            CancellationToken ct = default)
        {
            vm.Id = id;
            vm.CategoryIds = NormalizeCategories(vm.CategoryIds, vm.PrimaryCategoryId);
            if (!ModelState.IsValid)
            {
                await FillCreateEditDropdownsAsync(vm, ct);
                return View(vm);
            }

            try
            {
                var userId = GetCurrentUserId();

                _logger.LogInformation(
                    "Admin updating product {ProductId}. UserId={UserId}, PrimaryCategoryId={Primary}, CategoryIds=[{Ids}]",
                    id,
                    userId,
                    vm.PrimaryCategoryId,
                    string.Join(",", vm.CategoryIds ?? new List<int>()));

                var dto = new ProductUpdateDTO
                {
                    Name = vm.Name,
                    Description = vm.Description,
                    Price = vm.Price,
                    Stock = vm.Stock,
                    Image = vm.Image,
                    ManufacturerId = vm.ManufacturerId,
                    PrimaryCategoryId = vm.PrimaryCategoryId,
                    CategoryIds = vm.CategoryIds!,
                    IsActive = vm.IsActive
                };

                var ok = await _productService.UpdateAsync(id, dto, allowInactive, ct, UserId: userId);
                if (!ok)
                {
                    TempData[TempDataKeys.ErrorMessage] = "Product not found or update failed.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogInformation("Admin updated product {ProductId}", id);
                TempData[TempDataKeys.SuccessMessage] = "Product updated successfully.";

                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating product {ProductId}", id);
                ModelState.AddModelError("", ex.Message);

                await FillCreateEditDropdownsAsync(vm, ct);

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to update product.";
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
                    TempData[TempDataKeys.ErrorMessage] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                var vm = new ProductDeleteViewModel
                {
                    Id = detail.Id,
                    Name = detail.Name,
                    Price = detail.Price,
                    Stock = detail.Stock,
                    ManufacturerName = detail.Manufacturer?.Name,
                    IsActive = detail.IsActive
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product for delete {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to load product.";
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
                    TempData[TempDataKeys.SuccessMessage] = "Product deleted successfully.";
                }
                else
                {
                    TempData[TempDataKeys.ErrorMessage] = "Product not found or already deleted.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error deleting product {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = ex.Message;
                return RedirectToAction(nameof(Delete), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product {ProductId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to delete product.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        private async Task FillCreateEditDropdownsAsync(ProductFormViewModel vm, CancellationToken ct)
        {
            var manufacturers = await _manufacturerService.GetAllAsync(ct);
            vm.Manufacturers = manufacturers
                .Select(m => new SelectListItem(
                    text: m.Name + (m.IsActive ? "" : " (inactive)"),
                    value: m.Id.ToString(),
                    selected: vm.ManufacturerId == m.Id))
                .ToList();

            var categories = await _categoryService.GetAllAsync(ct);

            vm.PrimaryCategories = categories
                .Select(c => new SelectListItem(
                    text: c.Name + (c.IsActive ? "" : " (inactive)"),
                    value: c.Id.ToString(),
                    selected: vm.PrimaryCategoryId == c.Id))
                .ToList();

            var selected = (vm.CategoryIds ?? new List<int>()).ToHashSet();
            vm.Categories = categories
                .Select(c => new SelectListItem(
                    text: c.Name + (c.IsActive ? "" : " (inactive)"),
                    value: c.Id.ToString(),
                    selected: selected.Contains(c.Id)))
                .ToList();
        }

        private static List<int> NormalizeCategories(List<int>? categoryIds, int primaryCategoryId)
        {
            var list = categoryIds ?? new List<int>();
            if (primaryCategoryId > 0 && !list.Contains(primaryCategoryId))
            {
                list.Add(primaryCategoryId);
            }
            return list;
        }

        private int? GetCurrentUserId()
        {
            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idStr, out var id) ? id : null;
        }
    }
}
