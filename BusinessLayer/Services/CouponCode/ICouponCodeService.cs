using BusinessLayer.DTOs.CouponCode;

namespace BusinessLayer.Services.CouponCode
{
    public interface ICouponCodeService
    {
        /// <summary>
        /// Validates a coupon code and returns validation results.
        /// </summary>
        /// <param name="code">The coupon code to validate.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A validation result containing validity status and error messages if invalid.</returns>
        /// <exception cref="ArgumentNullException">Thrown when code is null or whitespace.</exception>
        Task<CouponValidationResultDto> ValidateCouponCodeAsync(string code, CancellationToken ct = default);

        /// <summary>
        /// Marks a coupon code as used for a specific order.
        /// </summary>
        /// <param name="couponCodeId">The ID of the coupon code to mark as used.</param>
        /// <param name="orderId">The ID of the order where the coupon was used.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation was successful, false if the coupon code was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the coupon code has already been used.</exception>
        Task<bool> MarkAsUsedAsync(int couponCodeId, int orderId, CancellationToken ct = default);

        /// <summary>
        /// Retrieves all coupon codes associated with a specific gift card.
        /// </summary>
        /// <param name="giftCardId">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A read-only list of coupon code DTOs.</returns>
        Task<IReadOnlyList<CouponCodeDto>> GetByGiftCardIdAsync(int giftCardId, CancellationToken ct = default);

        /// <summary>
        /// Retrieves a coupon code by its code string.
        /// </summary>
        /// <param name="code">The coupon code string.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The coupon code DTO, or null if not found.</returns>
        Task<CouponCodeDto?> GetByCodeAsync(string code, CancellationToken ct = default);

        /// <summary>
        /// Deactivates a specific coupon code.
        /// </summary>
        /// <param name="couponCodeId">The ID of the coupon code to deactivate.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation was successful, false if the coupon code was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when attempting to deactivate a used coupon code.</exception>
        Task<bool> DeactivateCouponCodeAsync(int couponCodeId, CancellationToken ct = default);

        /// <summary>
        /// Reactivates a previously deactivated coupon code.
        /// </summary>
        /// <param name="couponCodeId">The ID of the coupon code to reactivate.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation was successful, false if the coupon code was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when attempting to reactivate a used coupon code.</exception>
        Task<bool> ReactivateCouponCodeAsync(int couponCodeId, CancellationToken ct = default);

        /// <summary>
        /// Deactivates all unused, active coupon codes for a specific gift card.
        /// </summary>
        /// <param name="giftCardId">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The number of coupon codes that were deactivated.</returns>
        Task<int> DeactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default);

        /// <summary>
        /// Reactivates all unused, inactive coupon codes for a specific gift card.
        /// </summary>
        /// <param name="giftCardId">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The number of coupon codes that were reactivated.</returns>
        Task<int> ReactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default);
    }
}
