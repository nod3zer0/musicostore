using BusinessLayer.Services.CouponCode;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponCodeController : ControllerBase
    {
        private readonly ICouponCodeService _couponCodeService;
        private readonly ILogger<CouponCodeController> _logger;

        public CouponCodeController(ICouponCodeService couponCodeService, ILogger<CouponCodeController> logger)
        {
            _couponCodeService = couponCodeService;
            _logger = logger;
        }

        /// <summary>
        /// Validate a coupon code
        /// </summary>
        [HttpGet("validate/{code}")]
        public async Task<IActionResult> Validate(string code, CancellationToken ct = default)
        {
            try
            {
                var result = await _couponCodeService.ValidateCouponCodeAsync(code, ct);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating coupon code {Code}", code);
                return StatusCode(500, new { message = "Failed to validate coupon code" });
            }
        }

        /// <summary>
        /// Get coupon code by code string
        /// </summary>
        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetByCode(string code, CancellationToken ct = default)
        {
            try
            {
                var coupon = await _couponCodeService.GetByCodeAsync(code, ct);
                if (coupon == null)
                {
                    return NotFound(new { message = "Coupon code not found" });
                }
                return Ok(coupon);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting coupon code {Code}", code);
                return StatusCode(500, new { message = "Failed to get coupon code" });
            }
        }

        /// <summary>
        /// Get all coupon codes for a gift card
        /// </summary>
        [HttpGet("giftcard/{giftCardId:int}")]
        public async Task<IActionResult> GetByGiftCardId(int giftCardId, CancellationToken ct = default)
        {
            try
            {
                var coupons = await _couponCodeService.GetByGiftCardIdAsync(giftCardId, ct);
                return Ok(coupons);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting coupon codes for gift card {GiftCardId}", giftCardId);
                return StatusCode(500, new { message = "Failed to get coupon codes" });
            }
        }

        /// <summary>
        /// Mark a coupon code as used
        /// </summary>
        [HttpPost("{couponCodeId:int}/mark-used")]
        public async Task<IActionResult> MarkAsUsed(int couponCodeId, [FromBody] int orderId, CancellationToken ct = default)
        {
            try
            {
                var success = await _couponCodeService.MarkAsUsedAsync(couponCodeId, orderId, ct);
                if (!success)
                {
                    return NotFound(new { message = "Coupon code not found or already used" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking coupon code {CouponCodeId} as used", couponCodeId);
                return StatusCode(500, new { message = "Failed to mark coupon code as used" });
            }
        }

        /// <summary>
        /// Deactivate a coupon code
        /// </summary>
        [HttpPost("{couponCodeId:int}/deactivate")]
        public async Task<IActionResult> Deactivate(int couponCodeId, CancellationToken ct = default)
        {
            try
            {
                var success = await _couponCodeService.DeactivateCouponCodeAsync(couponCodeId, ct);
                if (!success)
                {
                    return NotFound(new { message = "Coupon code not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deactivating coupon code {CouponCodeId}", couponCodeId);
                return StatusCode(500, new { message = "Failed to deactivate coupon code" });
            }
        }
    }
}
