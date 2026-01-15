using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Services.Address;
using MusicoStore.Web.ViewModels;
using MusicoStore.Web.Mappers;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AddressManagementController : Controller
    {
        private readonly IAddressService _addressService;
        private readonly ILogger<AddressManagementController> _logger;

        public AddressManagementController(
            IAddressService addressService,
            ILogger<AddressManagementController> logger)
        {
            _addressService = addressService;
            _logger = logger;
        }

        // GET: Admin/AddressManagement
        public async Task<IActionResult> Index(bool includeInactive = false, CancellationToken ct = default)
        {
            try
            {
                var addresses = await _addressService.GetAllAsync(includeInactive, ct);
                var viewModels = addresses.Select(AddressViewModelMapper.ToViewModel).ToList();
                ViewBag.IncludeInactive = includeInactive;
                return View(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading addresses");
                TempData["ErrorMessage"] = "Failed to load addresses";
                return View(new List<AddressViewModel>());
            }
        }

        // GET: Admin/AddressManagement/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            try
            {
                var address = await _addressService.GetAsync(id, ct);
                if (address == null)
                {
                    TempData["ErrorMessage"] = "Address not found";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = AddressViewModelMapper.ToViewModel(address);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading address details for address {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to load address details";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/AddressManagement/Create
        public IActionResult Create()
        {
            return View(new AddressCreateViewModel());
        }

        // POST: Admin/AddressManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddressCreateViewModel viewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            try
            {
                var dto = AddressViewModelMapper.ToCreateDTO(viewModel);
                var id = await _addressService.CreateAsync(dto, ct);
                _logger.LogInformation("Admin created address {AddressId}", id);
                TempData["SuccessMessage"] = "Address created successfully";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating address");
                ModelState.AddModelError("", ex.Message);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating address");
                TempData["ErrorMessage"] = "Failed to create address";
                return View(viewModel);
            }
        }

        // GET: Admin/AddressManagement/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            try
            {
                var address = await _addressService.GetAsync(id, ct);
                if (address == null)
                {
                    TempData["ErrorMessage"] = "Address not found";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = AddressViewModelMapper.ToUpdateViewModel(address);
                ViewBag.AddressId = id;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading address for edit {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to load address";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/AddressManagement/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AddressUpdateViewModel viewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AddressId = id;
                return View(viewModel);
            }

            try
            {
                var dto = AddressViewModelMapper.ToUpdateDTO(viewModel);
                await _addressService.UpdateAsync(id, dto, ct);
                _logger.LogInformation("Admin updated address {AddressId}", id);
                TempData["SuccessMessage"] = "Address updated successfully";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating address {AddressId}", id);
                ModelState.AddModelError("", ex.Message);
                ViewBag.AddressId = id;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating address {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to update address";
                return RedirectToAction(nameof(Edit), new { id });
            }
        }

        // GET: Admin/AddressManagement/Delete/5
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var address = await _addressService.GetAsync(id, ct);
                if (address == null)
                {
                    TempData["ErrorMessage"] = "Address not found";
                    return RedirectToAction(nameof(Index));
                }

                var viewModel = AddressViewModelMapper.ToViewModel(address);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading address for delete {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to load address";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/AddressManagement/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            try
            {
                var success = await _addressService.SoftDeleteAsync(id, ct);

                if (success)
                {
                    _logger.LogInformation("Admin deleted address {AddressId}", id);
                    TempData["SuccessMessage"] = "Address deleted successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Address not found or already deleted";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error deleting address {AddressId}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Delete), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting address {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to delete address";
                return RedirectToAction(nameof(Delete), new { id });
            }
        }
    }
}
