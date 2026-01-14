using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Order;

public class OrderCreateDTO
{
    [Required(ErrorMessage = "User ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid user ID")]
    public int UserId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Invalid address ID")]
    public int? AddressId { get; set; }

    [Required(ErrorMessage = "Order must contain at least one item")]
    [MinLength(1, ErrorMessage = "Order must contain at least one item")]
    public List<OrderItemCreateDTO> Items { get; set; } = new();

    [Range(1, int.MaxValue, ErrorMessage = "Invalid coupon code ID")]
    public int? AppliedCouponCodeId { get; set; }

    [Range(0, 1000000, ErrorMessage = "Discount amount must be between 0 and 1,000,000")]
    public decimal DiscountAmount { get; set; }
}
