namespace BusinessLayer.DTOs.CouponCode
{
    public class CouponValidationResultDto
    {
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }
        public int? CouponCodeId { get; set; }
        public string? CouponCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? GiftCardName { get; set; }
    }
}
