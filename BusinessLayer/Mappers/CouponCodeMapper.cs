using BusinessLayer.DTOs.CouponCode;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers
{
    public static class CouponCodeMapper
    {
        public static CouponCodeDto ToDto(CouponCode couponCode)
        {
            return new CouponCodeDto
            {
                Id = couponCode.Id,
                Code = couponCode.Code,
                GiftCardId = couponCode.GiftCardId,
                IsUsed = couponCode.IsUsed,
                IsActive = couponCode.IsActive,
                UsedInOrderId = couponCode.UsedInOrderId,
                UsedAt = couponCode.UsedAt
            };
        }

        public static CouponCode ToEntity(string code, int giftCardId)
        {
            return new CouponCode
            {
                Code = code,
                GiftCardId = giftCardId,
                IsUsed = false
            };
        }
    }
}
