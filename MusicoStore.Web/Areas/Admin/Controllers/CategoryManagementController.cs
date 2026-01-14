using System.Security.Claims;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Category;
using BusinessLayer.Services.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Web.Constants;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryManagementController : Controller
    {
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
            var effectivePageSize = pageSize ?? PaginationDefaults.AdminPageSize;
            if (effectivePageSize < 1) effectivePageSize = PaginationDefaults.AdminPageSize;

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
                TempData[TempDataKeys.ErrorMessage] = "Failed to load categories.";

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
                var category = await _categoryService.GetDetailAsync(id, ct);
                if (category == null)
                {
                    TempData[TempDataKeys.ErrorMessage] = "Category not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category details {CategoryId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to load category details.";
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
                TempData[TempDataKeys.ErrorMessage] = "Failed to load create form.";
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

                TempData[TempDataKeys.SuccessMessage] = "Category created successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                TempData[TempDataKeys.ErrorMessage] = "Failed to create category.";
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
                    TempData[TempDataKeys.ErrorMessage] = "Category not found.";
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
                TempData[TempDataKeys.ErrorMessage] = "Failed to load category.";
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
                    TempData[TempDataKeys.ErrorMessage] = "Category not found or update failed.";
                    return RedirectToAction(nameof(Index));
                }

                TempData[TempDataKeys.SuccessMessage] = "Category updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category {CategoryId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to update category.";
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
                    TempData[TempDataKeys.ErrorMessage] = "Category not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading category for delete {CategoryId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to load category.";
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
                    TempData[TempDataKeys.SuccessMessage] = "Category deleted successfully.";
                }
                else
                {
                    TempData[TempDataKeys.ErrorMessage] = "Category not found or already deleted.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category {CategoryId}", id);
                TempData[TempDataKeys.ErrorMessage] = "Failed to delete category.";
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
