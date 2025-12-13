using BusinessLayer.DTOs.CouponCode;
using BusinessLayer.Mappers;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services.CouponCode
{
    /// <summary>
    /// Service for managing and validating coupon codes associated with gift cards.
    /// </summary>
    public class CouponCodeService : ICouponCodeService
    {
        private readonly MusicoStoreDBContext _db;

        /// <summary>
        /// Initializes a new instance of the <see cref="CouponCodeService"/> class.
        /// </summary>
        /// <param name="db">The database context.</param>
        /// <exception cref="ArgumentNullException">Thrown when db is null.</exception>
        public CouponCodeService(MusicoStoreDBContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>
        /// Validates a coupon code and returns validation results.
        /// </summary>
        /// <param name="code">The coupon code to validate.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A validation result containing validity status and error messages if invalid.</returns>
        /// <exception cref="ArgumentNullException">Thrown when code is null or whitespace.</exception>
        public async Task<CouponValidationResultDto> ValidateCouponCodeAsync(string code, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentNullException(nameof(code));
            }

            var couponCode = await GetCouponCodeWithGiftCardAsync(code, ct);

            if (couponCode == null)
            {
                return CreateInvalidResult("Coupon code not found");
            }

            if (!couponCode.IsActive)
            {
                return CreateInvalidResult("This coupon code has been deactivated");
            }

            if (couponCode.IsUsed)
            {
                return CreateInvalidResult("This coupon code has already been used");
            }

            var giftCardValidation = ValidateGiftCard(couponCode.GiftCard);
            if (!giftCardValidation.IsValid)
            {
                return giftCardValidation;
            }

            return CreateValidResult(couponCode);
        }

        /// <summary>
        /// Marks a coupon code as used for a specific order.
        /// </summary>
        /// <param name="couponCodeId">The ID of the coupon code to mark as used.</param>
        /// <param name="orderId">The ID of the order where the coupon was used.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation was successful, false if the coupon code was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the coupon code has already been used.</exception>
        public async Task<bool> MarkAsUsedAsync(int couponCodeId, int orderId, CancellationToken ct = default)
        {
            var couponCode = await _db.CouponCodes.FindAsync(new object[] { couponCodeId }, ct);
            if (couponCode == null)
            {
                return false;
            }

            if (couponCode.IsUsed)
            {
                throw new InvalidOperationException("Coupon code has already been used");
            }

            MarkCouponAsUsed(couponCode, orderId);
            await _db.SaveChangesAsync(ct);

            return true;
        }

        /// <summary>
        /// Retrieves all coupon codes associated with a specific gift card.
        /// </summary>
        /// <param name="giftCardId">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A read-only list of coupon code DTOs.</returns>
        public async Task<IReadOnlyList<CouponCodeDto>> GetByGiftCardIdAsync(int giftCardId, CancellationToken ct = default)
        {
            var couponCodes = await _db.CouponCodes
                .Where(cc => cc.GiftCardId == giftCardId)
                .OrderBy(cc => cc.Code)
                .ToListAsync(ct);

            return couponCodes.Select(CouponCodeMapper.ToDto).ToList();
        }

        /// <summary>
        /// Retrieves a coupon code by its code string.
        /// </summary>
        /// <param name="code">The coupon code string.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The coupon code DTO, or null if not found.</returns>
        public async Task<CouponCodeDto?> GetByCodeAsync(string code, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            var couponCode = await _db.CouponCodes
                .FirstOrDefaultAsync(cc => cc.Code == code, ct);

            return couponCode == null ? null : CouponCodeMapper.ToDto(couponCode);
        }

        /// <summary>
        /// Deactivates a specific coupon code.
        /// </summary>
        /// <param name="couponCodeId">The ID of the coupon code to deactivate.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation was successful, false if the coupon code was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when attempting to deactivate a used coupon code.</exception>
        public async Task<bool> DeactivateCouponCodeAsync(int couponCodeId, CancellationToken ct = default)
        {
            var couponCode = await _db.CouponCodes.FindAsync(new object[] { couponCodeId }, ct);
            if (couponCode == null)
            {
                return false;
            }

            if (couponCode.IsUsed)
            {
                throw new InvalidOperationException("Cannot deactivate a coupon code that has already been used");
            }

            couponCode.IsActive = false;
            await _db.SaveChangesAsync(ct);

            return true;
        }

        /// <summary>
        /// Reactivates a specific coupon code.
        /// </summary>
        /// <param name="couponCodeId">The ID of the coupon code to reactivate.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if the operation was successful, false if the coupon code was not found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when attempting to reactivate a used coupon code.</exception>
        public async Task<bool> ReactivateCouponCodeAsync(int couponCodeId, CancellationToken ct = default)
        {
            var couponCode = await _db.CouponCodes.FindAsync(new object[] { couponCodeId }, ct);
            if (couponCode == null)
            {
                return false;
            }

            if (couponCode.IsUsed)
            {
                throw new InvalidOperationException("Cannot reactivate a coupon code that has been used");
            }

            couponCode.IsActive = true;
            await _db.SaveChangesAsync(ct);

            return true;
        }

        /// <summary>
        /// Deactivates all unused, active coupon codes for a specific gift card.
        /// </summary>
        /// <param name="giftCardId">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The number of coupon codes that were deactivated.</returns>
        public async Task<int> DeactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default)
        {
            var couponsToDeactivate = await GetUnusedActiveCouponsAsync(giftCardId, ct);

            DeactivateCoupons(couponsToDeactivate);
            await _db.SaveChangesAsync(ct);

            return couponsToDeactivate.Count;
        }

        /// <summary>
        /// Reactivates all unused, inactive coupon codes for a specific gift card.
        /// </summary>
        /// <param name="giftCardId">The gift card ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The number of coupon codes that were reactivated.</returns>
        public async Task<int> ReactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default)
        {
            var couponsToReactivate = await GetUnusedInactiveCouponsAsync(giftCardId, ct);

            ReactivateCoupons(couponsToReactivate);
            await _db.SaveChangesAsync(ct);

            return couponsToReactivate.Count;
        }

        /// <summary>
        /// Retrieves a coupon code with its associated gift card.
        /// </summary>
        private async Task<DataAccessLayer.Models.CouponCode?> GetCouponCodeWithGiftCardAsync(
            string code,
            CancellationToken ct)
        {
            return await _db.CouponCodes
                .Include(cc => cc.GiftCard)
                .FirstOrDefaultAsync(cc => cc.Code == code, ct);
        }

        /// <summary>
        /// Retrieves all unused and active coupon codes for a gift card.
        /// </summary>
        private async Task<List<DataAccessLayer.Models.CouponCode>> GetUnusedActiveCouponsAsync(
            int giftCardId,
            CancellationToken ct)
        {
            return await _db.CouponCodes
                .Where(c => c.GiftCardId == giftCardId && !c.IsUsed && c.IsActive)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Retrieves all unused and inactive coupon codes for a gift card.
        /// </summary>
        private async Task<List<DataAccessLayer.Models.CouponCode>> GetUnusedInactiveCouponsAsync(
            int giftCardId,
            CancellationToken ct)
        {
            return await _db.CouponCodes
                .Where(c => c.GiftCardId == giftCardId && !c.IsUsed && !c.IsActive)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Creates an invalid validation result with an error message.
        /// </summary>
        private static CouponValidationResultDto CreateInvalidResult(string errorMessage)
        {
            return new CouponValidationResultDto
            {
                IsValid = false,
                ErrorMessage = errorMessage
            };
        }

        /// <summary>
        /// Creates a valid validation result from a coupon code.
        /// </summary>
        private static CouponValidationResultDto CreateValidResult(DataAccessLayer.Models.CouponCode couponCode)
        {
            return new CouponValidationResultDto
            {
                IsValid = true,
                CouponCodeId = couponCode.Id,
                CouponCode = couponCode.Code,
                DiscountAmount = couponCode.GiftCard!.DiscountAmount,
                GiftCardName = couponCode.GiftCard.Name
            };
        }

        /// <summary>
        /// Validates that a gift card is active and within its validity period.
        /// </summary>
        private static CouponValidationResultDto ValidateGiftCard(DataAccessLayer.Models.GiftCard? giftCard)
        {
            if (giftCard == null || !giftCard.IsActive)
            {
                return CreateInvalidResult("Gift card is no longer active");
            }

            var now = DateTime.Now;
            if (!giftCard.IsValid(now))
            {
                return CreateInvalidResult(
                    $"Gift card is not valid. Valid from {giftCard.ValidFrom:d} to {giftCard.ValidTo:d}");
            }

            return new CouponValidationResultDto { IsValid = true };
        }

        /// <summary>
        /// Marks a coupon code as used for a specific order.
        /// </summary>
        private static void MarkCouponAsUsed(DataAccessLayer.Models.CouponCode couponCode, int orderId)
        {
            couponCode.IsUsed = true;
            couponCode.UsedInOrderId = orderId;
            couponCode.UsedAt = DateTime.Now;
        }

        /// <summary>
        /// Deactivates a collection of coupon codes.
        /// </summary>
        private static void DeactivateCoupons(IEnumerable<DataAccessLayer.Models.CouponCode> coupons)
        {
            foreach (var coupon in coupons)
            {
                coupon.IsActive = false;
            }
        }

        /// <summary>
        /// Reactivates a collection of coupon codes.
        /// </summary>
        private static void ReactivateCoupons(IEnumerable<DataAccessLayer.Models.CouponCode> coupons)
        {
            foreach (var coupon in coupons)
            {
                coupon.IsActive = true;
            }
        }
    }
}
