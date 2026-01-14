namespace BusinessLayer.DTOs.GiftCard
{
    public class GiftCardListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public int TotalCouponCodes { get; set; }
        public int UsedCouponCodes { get; set; }
        public bool IsCurrentlyValid => DateTime.Now >= ValidFrom && DateTime.Now <= ValidTo;
    }
}
