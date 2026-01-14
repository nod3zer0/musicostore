using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Services.Address;
using BusinessLayer.DTOs.Address;
using DataAccessLayer.Models;

namespace MusicoStore.Web.Controllers
{
    [Authorize]
    public class AddressController : Controller
    {
        private readonly IAddressService _addressService;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<AddressController> _logger;

        public AddressController(
            IAddressService addressService,
            UserManager<User> userManager,
            ILogger<AddressController> logger)
        {
            _addressService = addressService;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /Address
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var addresses = await _addressService.GetUserAddressesAsync(user.Id, ct);
                return View(addresses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user addresses");
                TempData["ErrorMessage"] = "Failed to load your addresses";
                return View(new List<AddressDTO>());
            }
        }

        // GET: /Address/Create
        public IActionResult Create(string? returnUrl = null)
        {
            SetReturnUrl(returnUrl);
            return View(new AddressCreateDTO());
        }

        // POST: /Address/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddressCreateDTO dto, string? returnUrl = null, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                SetReturnUrl(returnUrl);
                return View(dto);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Set the user ID
                dto.UserId = user.Id;

                var id = await _addressService.CreateAsync(dto, ct);
                _logger.LogInformation("User {UserId} created address {AddressId}", user.Id, id);
                TempData["SuccessMessage"] = "Address created successfully";

                return RedirectToReturnUrlOrDefault(returnUrl, nameof(Index));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error creating address");
                ModelState.AddModelError("", ex.Message);
                SetReturnUrl(returnUrl);
                return View(dto);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error creating address");
                ModelState.AddModelError("", ex.Message);
                SetReturnUrl(returnUrl);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating address");
                TempData["ErrorMessage"] = "Failed to create address";
                SetReturnUrl(returnUrl);
                return View(dto);
            }
        }

        // GET: /Address/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var address = await _addressService.GetAsync(id, ct);
                if (address == null)
                {
                    TempData["ErrorMessage"] = "Address not found";
                    return RedirectToAction(nameof(Index));
                }

                // Ensure user can only edit their own addresses
                if (address.UserId != user.Id)
                {
                    _logger.LogWarning("User {UserId} attempted to edit address {AddressId} belonging to user {AddressUserId}",
                        user.Id, id, address.UserId);
                    TempData["ErrorMessage"] = "You do not have permission to edit this address";
                    return RedirectToAction(nameof(Index));
                }

                // Convert to UpdateDTO
                var updateDto = new AddressUpdateDTO
                {
                    Street = address.Street,
                    HouseNumber = address.HouseNumber,
                    City = address.City,
                    PostCode = address.PostCode,
                    State = address.State
                };

                ViewBag.AddressId = id;
                return View(updateDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading address for edit {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to load address";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Address/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AddressUpdateDTO dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AddressId = id;
                return View(dto);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Verify ownership
                var address = await _addressService.GetAsync(id, ct);
                if (address == null || address.UserId != user.Id)
                {
                    TempData["ErrorMessage"] = "You do not have permission to edit this address";
                    return RedirectToAction(nameof(Index));
                }

                await _addressService.UpdateAsync(id, dto, ct);
                _logger.LogInformation("User {UserId} updated address {AddressId}", user.Id, id);
                TempData["SuccessMessage"] = "Address updated successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error updating address {AddressId}", id);
                ModelState.AddModelError("", ex.Message);
                ViewBag.AddressId = id;
                return View(dto);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Validation error updating address {AddressId}", id);
                ModelState.AddModelError("", ex.Message);
                ViewBag.AddressId = id;
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating address {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to update address";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Address/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Verify ownership
                var address = await _addressService.GetAsync(id, ct);
                if (address == null || address.UserId != user.Id)
                {
                    TempData["ErrorMessage"] = "You do not have permission to delete this address";
                    return RedirectToAction(nameof(Index));
                }

                var success = await _addressService.SoftDeleteAsync(id, ct);

                if (success)
                {
                    _logger.LogInformation("User {UserId} deleted address {AddressId}", user.Id, id);
                    TempData["SuccessMessage"] = "Address deleted successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete address";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error deleting address {AddressId}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Error deleting address {AddressId}", id);
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting address {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to delete address";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Address/SetDefault/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefault(int id, CancellationToken ct = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Verify ownership
                var address = await _addressService.GetAsync(id, ct);
                if (address == null || address.UserId != user.Id)
                {
                    TempData["ErrorMessage"] = "You do not have permission to modify this address";
                    return RedirectToAction(nameof(Index));
                }

                var success = await _addressService.SetDefaultAddressAsync(user.Id, id, ct);

                if (success)
                {
                    _logger.LogInformation("User {UserId} set address {AddressId} as default", user.Id, id);
                    TempData["SuccessMessage"] = "Default address updated successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to set default address";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting default address {AddressId}", id);
                TempData["ErrorMessage"] = "Failed to set default address";
                return RedirectToAction(nameof(Index));
            }
        }

        #region Helper Methods

        /// <summary>
        /// Sets the return URL in ViewBag for use in the view
        /// </summary>
        private void SetReturnUrl(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
        }

        /// <summary>
        /// Redirects to the return URL if valid, otherwise to the default action
        /// </summary>
        private IActionResult RedirectToReturnUrlOrDefault(string? returnUrl, string defaultAction)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(defaultAction);
        }

        #endregion
    }
}
