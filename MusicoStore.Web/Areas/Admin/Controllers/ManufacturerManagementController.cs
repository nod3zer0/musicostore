using System.Security.Claims;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Manufacturer;
using BusinessLayer.Services.Manufacturer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ManufacturerManagementController : Controller
    {
        private const int DefaultPageSize = 20;

        private readonly IManufacturerService _manufacturerService;
        private readonly ILogger<ManufacturerManagementController> _logger;

        public ManufacturerManagementController(
            IManufacturerService manufacturerService,
            ILogger<ManufacturerManagementController> logger)
        {
            _manufacturerService = manufacturerService;
            _logger = logger;
        }

        // GET: Admin/ManufacturerManagement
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
                    ? await _manufacturerService.GetAllActiveAsync(ct)
                    : await _manufacturerService.GetAllAsync(ct);

                var totalCount = items.Count;
                var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)effectivePageSize);

                if (totalPages > 0 && page > totalPages) page = totalPages;

                var pageItems = items
                    .Skip((page - 1) * effectivePageSize)
                    .Take(effectivePageSize)
                    .ToList();

                ViewBag.OnlyActive = onlyActive;

                return View(new PaginatedResultDTO<ManufacturerDTO>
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
                _logger.LogError(ex, "Error loading manufacturers");
                TempData["ErrorMessage"] = "Failed to load manufacturers.";

                ViewBag.OnlyActive = onlyActive;

                return View(new PaginatedResultDTO<ManufacturerDTO>
                {
                    Items = Array.Empty<ManufacturerDTO>(),
                    Page = page,
                    PageSize = effectivePageSize,
                    TotalPages = 0,
                    TotalCount = 0
                });
            }
        }

        // GET: Admin/ManufacturerManagement/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _manufacturerService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Manufacturer not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading manufacturer details {ManufacturerId}", id);
                TempData["ErrorMessage"] = "Failed to load manufacturer details.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/ManufacturerManagement/Create
        public IActionResult Create()
        {
            return View(new ManufacturerCreateDTO());
        }

        // POST: Admin/ManufacturerManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ManufacturerCreateDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                var id = await _manufacturerService.CreateAsync(dto, ct);

                TempData["SuccessMessage"] = "Manufacturer created successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating manufacturer");
                TempData["ErrorMessage"] = "Failed to create manufacturer.";
                return View(dto);
            }
        }

        // GET: Admin/ManufacturerManagement/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _manufacturerService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Manufacturer not found.";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new ManufacturerUpdateDTO
                {
                    Name = detail.Name,
                    Description = detail.Description,
                    Country = detail.Country,
                    Website = detail.Website,
                    IsActive = detail.IsActive,
                    Updated = detail.Updated
                };

                ViewBag.ManufacturerId = id;
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading manufacturer for edit {ManufacturerId}", id);
                TempData["ErrorMessage"] = "Failed to load manufacturer.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/ManufacturerManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ManufacturerUpdateDTO dto,
            bool allowInactive = true,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ManufacturerId = id;
                return View(dto);
            }

            try
            {
                var ok = await _manufacturerService.UpdateAsync(id, dto, allowInactive, ct);
                if (!ok)
                {
                    TempData["ErrorMessage"] = "Manufacturer not found or update failed.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Manufacturer updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating manufacturer {ManufacturerId}", id);
                TempData["ErrorMessage"] = "Failed to update manufacturer.";
                return RedirectToAction(nameof(Edit), new { id });
            }
        }

        // GET: Admin/ManufacturerManagement/Delete/5
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _manufacturerService.GetDetailAsync(id, ct);
                if (detail == null)
                {
                    TempData["ErrorMessage"] = "Manufacturer not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading manufacturer for delete {ManufacturerId}", id);
                TempData["ErrorMessage"] = "Failed to load manufacturer.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/ManufacturerManagement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            try
            {
                var ok = await _manufacturerService.SoftDeleteAsync(id, ct);
                if (ok)
                {
                    TempData["SuccessMessage"] = "Manufacturer deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Manufacturer not found or already deleted.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting manufacturer {ManufacturerId}", id);
                TempData["ErrorMessage"] = "Failed to delete manufacturer.";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }
    }
}
