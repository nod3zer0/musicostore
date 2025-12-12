using BusinessLayer.DTOs.CouponCode;

namespace BusinessLayer.Services.CouponCode
{
    public interface ICouponCodeService
    {
        /// <summary>
        /// Validates a coupon code and returns validation result
        /// </summary>
        Task<CouponValidationResultDto> ValidateCouponCodeAsync(string code, CancellationToken ct = default);

        /// <summary>
        /// Marks a coupon code as used in a specific order
        /// </summary>
        Task<bool> MarkAsUsedAsync(int couponCodeId, int orderId, CancellationToken ct = default);

        /// <summary>
        /// Gets all coupon codes for a specific gift card
        /// </summary>
        Task<IReadOnlyList<CouponCodeDto>> GetByGiftCardIdAsync(int giftCardId, CancellationToken ct = default);

        /// <summary>
        /// Gets a specific coupon code by its string code
        /// </summary>
        Task<CouponCodeDto?> GetByCodeAsync(string code, CancellationToken ct = default);

        /// <summary>
        /// Deactivates a coupon code (prevents it from being used)
        /// </summary>
        Task<bool> DeactivateCouponCodeAsync(int couponCodeId, CancellationToken ct = default);

        /// <summary>
        /// Reactivates a previously deactivated coupon code
        /// </summary>
        Task<bool> ReactivateCouponCodeAsync(int couponCodeId, CancellationToken ct = default);

        /// <summary>
        /// Deactivates all unused coupon codes for a gift card
        /// </summary>
        Task<int> DeactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default);

        /// <summary>
        /// Reactivates all unused coupon codes for a gift card
        /// </summary>
        Task<int> ReactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default);
    }
}
