using BusinessLayer.DTOs.CouponCode;

namespace BusinessLayer.DTOs.GiftCard
{
    public class GiftCardDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public List<CouponCodeDto> CouponCodes { get; set; } = new();
        public bool IsCurrentlyValid => DateTime.Now >= ValidFrom && DateTime.Now <= ValidTo;
    }
}
