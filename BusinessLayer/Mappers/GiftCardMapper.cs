using BusinessLayer.DTOs.GiftCard;
using DataAccessLayer.Models;

namespace BusinessLayer.Mappers
{
    public static class GiftCardMapper
    {
        public static GiftCardListDto ToListDto(GiftCard giftCard)
        {
            return new GiftCardListDto
            {
                Id = giftCard.Id,
                Name = giftCard.Name,
                DiscountAmount = giftCard.DiscountAmount,
                ValidFrom = giftCard.ValidFrom,
                ValidTo = giftCard.ValidTo,
                TotalCouponCodes = giftCard.CouponCodes.Count,
                UsedCouponCodes = giftCard.CouponCodes.Count(c => c.IsUsed)
            };
        }

        public static GiftCardDetailDto ToDetailDto(GiftCard giftCard)
        {
            return new GiftCardDetailDto
            {
                Id = giftCard.Id,
                Name = giftCard.Name,
                DiscountAmount = giftCard.DiscountAmount,
                ValidFrom = giftCard.ValidFrom,
                ValidTo = giftCard.ValidTo,
                CouponCodes = giftCard.CouponCodes.Select(CouponCodeMapper.ToDto).ToList()
            };
        }

        public static GiftCard ToEntity(GiftCardCreateDto dto)
        {
            return new GiftCard
            {
                Name = dto.Name,
                DiscountAmount = dto.DiscountAmount,
                ValidFrom = dto.ValidFrom,
                ValidTo = dto.ValidTo
            };
        }

        public static void UpdateEntity(GiftCard entity, GiftCardUpdateDto dto)
        {
            entity.Name = dto.Name;
            entity.DiscountAmount = dto.DiscountAmount;
            entity.ValidFrom = dto.ValidFrom;
            entity.ValidTo = dto.ValidTo;
        }
    }
}
