using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.GiftCard
{
    public class GiftCardCreateDto
    {
        [Required(ErrorMessage = "Gift card name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Discount amount is required")]
        [Range(1, 100000, ErrorMessage = "Discount amount must be between 1 and 100,000 CZK")]
        public decimal DiscountAmount { get; set; }

        [Required(ErrorMessage = "Valid from date is required")]
        [DataType(DataType.Date)]
        public DateTime ValidFrom { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Valid to date is required")]
        [DataType(DataType.Date)]
        public DateTime ValidTo { get; set; } = DateTime.Now.AddMonths(3);

        [Required(ErrorMessage = "Number of coupon codes is required")]
        [Range(1, 1000, ErrorMessage = "Must create between 1 and 1000 coupon codes")]
        public int NumberOfCoupons { get; set; } = 1;

        [StringLength(20, ErrorMessage = "Prefix cannot exceed 20 characters")]
        public string? CouponPrefix { get; set; }
    }
}
