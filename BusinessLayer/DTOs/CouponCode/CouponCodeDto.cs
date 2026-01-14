namespace BusinessLayer.DTOs.CouponCode
{
    public class CouponCodeDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public int GiftCardId { get; set; }
        public bool IsUsed { get; set; }
        public bool IsActive { get; set; }
        public int? UsedInOrderId { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}
