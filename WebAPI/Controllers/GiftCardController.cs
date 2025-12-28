using BusinessLayer.DTOs.GiftCard;
using BusinessLayer.Services.GiftCard;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GiftCardController : ControllerBase
    {
        private readonly IGiftCardService _giftCardService;
        private readonly ILogger<GiftCardController> _logger;

        public GiftCardController(IGiftCardService giftCardService, ILogger<GiftCardController> logger)
        {
            _giftCardService = giftCardService;
            _logger = logger;
        }

        /// <summary>
        /// Get all gift cards
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct = default)
        {
            try
            {
                var giftCards = await _giftCardService.GetAllAsync(ct);
                return Ok(giftCards);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading gift cards");
                return StatusCode(500, new { message = "Failed to load gift cards" });
            }
        }

        /// <summary>
        /// Get gift card by ID
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id, CancellationToken ct = default)
        {
            try
            {
                var giftCard = await _giftCardService.GetDetailAsync(id, ct);
                if (giftCard == null)
                {
                    return NotFound(new { message = "Gift card not found" });
                }
                return Ok(giftCard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading gift card details for ID {Id}", id);
                return StatusCode(500, new { message = "Failed to load gift card details" });
            }
        }

        /// <summary>
        /// Create a new gift card with coupon codes
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GiftCardCreateDto dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var id = await _giftCardService.CreateAsync(dto, ct);
                return CreatedAtAction(nameof(GetDetail), new { id }, new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating gift card");
                return StatusCode(500, new { message = "Failed to create gift card" });
            }
        }

        /// <summary>
        /// Update an existing gift card
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] GiftCardUpdateDto dto, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var success = await _giftCardService.UpdateAsync(id, dto, ct);
                if (!success)
                {
                    return NotFound(new { message = "Gift card not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating gift card {Id}", id);
                return StatusCode(500, new { message = "Failed to update gift card" });
            }
        }

        /// <summary>
        /// Delete a gift card (soft delete)
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            try
            {
                var success = await _giftCardService.DeleteAsync(id, ct);
                if (!success)
                {
                    return NotFound(new { message = "Gift card not found" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting gift card {Id}", id);
                return StatusCode(500, new { message = "Failed to delete gift card" });
            }
        }
    }
}
