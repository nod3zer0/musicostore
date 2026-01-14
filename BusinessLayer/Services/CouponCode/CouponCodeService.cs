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

        public CouponCodeService(MusicoStoreDBContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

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

        public async Task<IReadOnlyList<CouponCodeDto>> GetByGiftCardIdAsync(int giftCardId, CancellationToken ct = default)
        {
            var couponCodes = await _db.CouponCodes
                .Where(cc => cc.GiftCardId == giftCardId)
                .OrderBy(cc => cc.Code)
                .ToListAsync(ct);

            return couponCodes.Select(CouponCodeMapper.ToDto).ToList();
        }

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

        public async Task<int> DeactivateAllByGiftCardIdAsync(int giftCardId, CancellationToken ct = default)
        {
            var couponsToDeactivate = await GetUnusedActiveCouponsAsync(giftCardId, ct);

            DeactivateCoupons(couponsToDeactivate);
            await _db.SaveChangesAsync(ct);

            return couponsToDeactivate.Count;
        }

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
