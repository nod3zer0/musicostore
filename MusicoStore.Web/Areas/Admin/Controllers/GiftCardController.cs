using BusinessLayer.DTOs.GiftCard;
using BusinessLayer.Services.CouponCode;
using BusinessLayer.Services.GiftCard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Controller for administrative management of gift cards and their associated coupon codes.
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class GiftCardController : Controller
    {
        private readonly IGiftCardService _giftCardService;
        private readonly ICouponCodeService _couponCodeService;
        private readonly ILogger<GiftCardController> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GiftCardController"/> class.
        /// </summary>
        /// <param name="giftCardService">The gift card service.</param>
        /// <param name="couponCodeService">The coupon code service.</param>
        /// <param name="logger">The logger.</param>
        /// <exception cref="ArgumentNullException">Thrown when any parameter is null.</exception>
        public GiftCardController(
            IGiftCardService giftCardService,
            ICouponCodeService couponCodeService,
            ILogger<GiftCardController> logger)
        {
            _giftCardService = giftCardService ?? throw new ArgumentNullException(nameof(giftCardService));
            _couponCodeService = couponCodeService ?? throw new ArgumentNullException(nameof(couponCodeService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // GET: Admin/GiftCard
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            try
            {
                var giftCards = await _giftCardService.GetAllAsync(ct);
                return View(giftCards);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading gift cards");
                TempData["Error"] = "Failed to load gift cards";
                return View(new List<GiftCardListDto>());
            }
        }

        // GET: Admin/GiftCard/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            try
            {
                var giftCard = await _giftCardService.GetDetailAsync(id, ct);
                if (giftCard == null)
                {
                    TempData["Error"] = "Gift card not found";
                    return RedirectToAction(nameof(Index));
                }
                return View(giftCard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading gift card details for ID {Id}", id);
                TempData["Error"] = "Failed to load gift card details";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/GiftCard/Create
        public IActionResult Create()
        {
            var model = new GiftCardCreateDto
            {
                ValidFrom = DateTime.Now,
                ValidTo = DateTime.Now.AddMonths(3),
                NumberOfCoupons = 10,
                DiscountAmount = 200
            };
            return View(model);
        }

        // POST: Admin/GiftCard/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GiftCardCreateDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var id = await _giftCardService.CreateAsync(dto, ct);
                TempData["Success"] = $"Gift card '{dto.Name}' created successfully with {dto.NumberOfCoupons} coupon codes";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating gift card");
                ModelState.AddModelError("", "Failed to create gift card. Please try again.");
                return View(dto);
            }
        }

        // GET: Admin/GiftCard/Edit/5
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            try
            {
                var giftCard = await _giftCardService.GetDetailAsync(id, ct);
                if (giftCard == null)
                {
                    TempData["Error"] = "Gift card not found";
                    return RedirectToAction(nameof(Index));
                }

                var dto = new GiftCardUpdateDto
                {
                    Id = giftCard.Id,
                    Name = giftCard.Name,
                    DiscountAmount = giftCard.DiscountAmount,
                    ValidFrom = giftCard.ValidFrom,
                    ValidTo = giftCard.ValidTo
                };

                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading gift card for editing ID {Id}", id);
                TempData["Error"] = "Failed to load gift card";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/GiftCard/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GiftCardUpdateDto dto, CancellationToken ct)
        {
            if (id != dto.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var result = await _giftCardService.UpdateAsync(id, dto, ct);
                if (!result)
                {
                    TempData["Error"] = "Gift card not found or already deleted";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "Gift card updated successfully";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating gift card ID {Id}", id);
                ModelState.AddModelError("", "Failed to update gift card. Please try again.");
                return View(dto);
            }
        }

        // GET: Admin/GiftCard/Delete/5
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            try
            {
                var giftCard = await _giftCardService.GetDetailAsync(id, ct);
                if (giftCard == null)
                {
                    TempData["Error"] = "Gift card not found";
                    return RedirectToAction(nameof(Index));
                }
                return View(giftCard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading gift card for deletion ID {Id}", id);
                TempData["Error"] = "Failed to load gift card";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/GiftCard/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            try
            {
                var result = await _giftCardService.DeleteAsync(id, ct);
                if (!result)
                {
                    TempData["Error"] = "Gift card not found";
                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] = "Gift card deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting gift card ID {Id}", id);
                TempData["Error"] = "Failed to delete gift card. Please try again.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // POST: Admin/GiftCard/DeactivateCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateCoupon(int couponCodeId, int giftCardId, CancellationToken ct)
        {
            try
            {
                var result = await _couponCodeService.DeactivateCouponCodeAsync(couponCodeId, ct);
                if (!result)
                {
                    TempData["Error"] = "Coupon code not found";
                }
                else
                {
                    TempData["Success"] = "Coupon code deactivated successfully";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating coupon code ID {CouponCodeId}", couponCodeId);
                TempData["Error"] = "Failed to deactivate coupon code";
            }

            return RedirectToAction(nameof(Details), new { id = giftCardId });
        }

        // POST: Admin/GiftCard/ReactivateCoupon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReactivateCoupon(int couponCodeId, int giftCardId, CancellationToken ct)
        {
            try
            {
                var result = await _couponCodeService.ReactivateCouponCodeAsync(couponCodeId, ct);
                if (!result)
                {
                    TempData["Error"] = "Coupon code not found";
                }
                else
                {
                    TempData["Success"] = "Coupon code reactivated successfully";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating coupon code ID {CouponCodeId}", couponCodeId);
                TempData["Error"] = "Failed to reactivate coupon code";
            }

            return RedirectToAction(nameof(Details), new { id = giftCardId });
        }

        // POST: Admin/GiftCard/DeactivateAll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateAll(int id, CancellationToken ct)
        {
            try
            {
                var count = await _couponCodeService.DeactivateAllByGiftCardIdAsync(id, ct);
                TempData["Success"] = $"Successfully deactivated {count} unused coupon code(s)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating all coupons for gift card ID {GiftCardId}", id);
                TempData["Error"] = "Failed to deactivate coupon codes";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Admin/GiftCard/ReactivateAll
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReactivateAll(int id, CancellationToken ct)
        {
            try
            {
                var count = await _couponCodeService.ReactivateAllByGiftCardIdAsync(id, ct);
                TempData["Success"] = $"Successfully reactivated {count} unused coupon code(s)";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reactivating all coupons for gift card ID {GiftCardId}", id);
                TempData["Error"] = "Failed to reactivate coupon codes";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
