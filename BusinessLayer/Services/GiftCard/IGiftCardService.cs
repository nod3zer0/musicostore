using BusinessLayer.DTOs.GiftCard;

namespace BusinessLayer.Services.GiftCard
{
    public interface IGiftCardService
    {
        /// <summary>
        /// Gets all gift cards
        /// </summary>
        Task<IReadOnlyList<GiftCardListDto>> GetAllAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets detailed information about a specific gift card including coupon codes
        /// </summary>
        Task<GiftCardDetailDto?> GetDetailAsync(int id, CancellationToken ct = default);

        /// <summary>
        /// Creates a new gift card with the specified number of coupon codes
        /// </summary>
        Task<int> CreateAsync(GiftCardCreateDto dto, CancellationToken ct = default);

        /// <summary>
        /// Updates an existing gift card (cannot change coupon codes)
        /// </summary>
        Task<bool> UpdateAsync(int id, GiftCardUpdateDto dto, CancellationToken ct = default);

        /// <summary>
        /// Soft deletes a gift card (only if no coupons have been used)
        /// </summary>
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);

        /// <summary>
        /// Gets all currently valid gift cards
        /// </summary>
        Task<IReadOnlyList<GiftCardListDto>> GetCurrentlyValidAsync(CancellationToken ct = default);
    }
}
