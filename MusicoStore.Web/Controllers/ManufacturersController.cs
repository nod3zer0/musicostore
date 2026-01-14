using BusinessLayer.Services.Manufacturer;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.Controllers
{
    public class ManufacturersController : Controller
    {
        private readonly IManufacturerService _manufacturerService;
        private readonly ILogger<ManufacturersController> _logger;

        public ManufacturersController(
            IManufacturerService manufacturerService,
            ILogger<ManufacturersController> logger)
        {
            _manufacturerService = manufacturerService;
            _logger = logger;
        }

        // GET: /Manufacturers/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var detail = await _manufacturerService.GetDetailAsync(id, ct);

                if (detail == null || !detail.IsActive)
                {
                    TempData["ErrorMessage"] = "Manufacturer not found.";
                    return RedirectToAction("Index", "Products");
                }

                detail.Products = detail.Products
                    .Where(p => p.IsActive)
                    .ToList();

                return View(detail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading manufacturer details {ManufacturerId}", id);
                TempData["ErrorMessage"] = "Failed to load manufacturer details.";
                return RedirectToAction("Index", "Products");
            }
        }
    }
}
