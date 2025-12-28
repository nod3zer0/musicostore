using System.Security.Claims;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Category;
using BusinessLayer.Services.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryManagementController : Controller
    {
        private const int DefaultPageSize = 20;

        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryManagementController> _logger;

        public CategoryManagementController(
            ICategoryService categoryService,
            ILogger<CategoryManagementController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        // GET: Admin/CategoryManagement
        public async Task<IActionResult> Index(
            bool onlyActive = false,
            int page = 1,
            int? pageSize = null,
            CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            var effectivePageSize = pageSize ?? DefaultPageSize;
            if (effectivePageSize < 1) effectivePageSize = DefaultPageSize;

            try
            {
                var items = onlyActive
                    ? await _categoryService.GetAllActiveAsync(ct)
                    : await _categoryService.GetAllAsync(ct);

                var totalCount = items.Count;
                var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)effectivePageSize);

                if (totalPages > 0 && page > totalPages) page = totalPages;

                var pageItems = items
                    .Skip((page - 1) * effectivePageSize)
                    .Take(effectivePageSize)
                    .ToList();

                ViewBag.OnlyActive = onlyActive;

                return View(new PaginatedResultDTO<CategoryDTO>
                {
                    Items = pageItems,
                    Page = page,
                    PageSize = effectivePageSize,
                    TotalPages = totalPages,
                    TotalCount = totalCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading categories");
                TempData["ErrorMessage"] = "Failed to load categories.";

                ViewBag.OnlyActive = onlyActive;

                return View(new PaginatedResultDTO<CategoryDTO>
                {
                    Items = Array.Empty<CategoryDTO>(),
                    Page = page,
                    PageSize = effectivePageSize,
                    TotalPages = 0,
                    TotalCount = 0
                });
            }
        }

        // GET: Admin/CategoryManagement/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _categoryService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Category not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category details {CategoryId}", id);
                TempData["ErrorMessage"] = "Failed to load category details.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/CategoryManagement/Create
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            try
            {
                ViewBag.AvailableParentCategories = await GetAvailableParentCategories(null, ct);
                return View(new CategoryCreateDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create category form");
                TempData["ErrorMessage"] = "Failed to load create form.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/CategoryManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryCreateDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AvailableParentCategories = await GetAvailableParentCategories(null, ct);
                return View(dto);
            }

            try
            {
                var id = await _categoryService.CreateAsync(dto, ct);

                TempData["SuccessMessage"] = "Category created successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                TempData["ErrorMessage"] = "Failed to create category.";
                ViewBag.AvailableParentCategories = await GetAvailableParentCategories(null, ct);
                return View(dto);
            }
        }

        // GET: Admin/CategoryManagement/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _categoryService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Category not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new CategoryUpdateDTO
                {
                    Name = detail.Name,
                    Description = detail.Description,
                    ParentCategoryID = detail.ParentCategory?.Id,
                    IsActive = detail.IsActive,
                    Updated = detail.Updated
                };

                ViewBag.CategoryId = id;
                ViewBag.AvailableParentCategories = await GetAvailableParentCategories(id, ct);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category for edit {CategoryId}", id);
                TempData["ErrorMessage"] = "Failed to load category.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/CategoryManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CategoryUpdateDTO dto,
            bool allowInactive = true,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = id;
                ViewBag.AvailableParentCategories = await GetAvailableParentCategories(id, ct);
                return View(dto);
            }

            try
            {
                var ok = await _categoryService.UpdateAsync(id, dto, allowInactive, ct);
                if (!ok)
                {
                    TempData["ErrorMessage"] = "Category not found or update failed.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Category updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                TempData["ErrorMessage"] = "Failed to update category.";
                return RedirectToAction(nameof(Edit), new { id });
            }
        }

        // GET: Admin/CategoryManagement/Delete/5
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _categoryService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Category not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category for delete {CategoryId}", id);
                TempData["ErrorMessage"] = "Failed to load category.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/CategoryManagement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            try
            {
                var ok = await _categoryService.SoftDeleteAsync(id, ct);
                if (ok)
                {
                    TempData["SuccessMessage"] = "Category deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Category not found or already deleted.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                TempData["ErrorMessage"] = "Failed to delete category.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }

        /// <summary>
        /// Gets available parent categories for the dropdown, excluding the specified category
        /// </summary>
        private async Task<List<CategoryDTO>> GetAvailableParentCategories(
            int? excludeId = null,
            CancellationToken ct = default)
        {
            var allCategories = await _categoryService.GetAllActiveAsync(ct);

            if (excludeId.HasValue)
            {
                // Exclude the category itself to prevent self-parenting
                return allCategories.Where(c => c.Id != excludeId.Value).ToList();
            }

            return allCategories.ToList();
        }
    }
}
