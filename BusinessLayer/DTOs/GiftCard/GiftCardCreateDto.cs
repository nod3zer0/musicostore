namespace BusinessLayer.DTOs.GiftCard
{
    public class GiftCardCreateDto
    {
        public string Name { get; set; } = string.Empty;

        public decimal DiscountAmount { get; set; }

        public DateTime ValidFrom { get; set; } = DateTime.Now;

        public DateTime ValidTo { get; set; } = DateTime.Now.AddMonths(3);

        public int NumberOfCoupons { get; set; } = 1;

        public string? CouponPrefix { get; set; }
    }
}
