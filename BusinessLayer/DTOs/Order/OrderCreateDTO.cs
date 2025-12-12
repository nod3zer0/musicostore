using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Order;

public class OrderCreateDTO
{
    [Required]
    public int UserId { get; set; }

    public int? AddressId { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Order must contain at least one item")]
    public List<OrderItemCreateDTO> Items { get; set; } = new();

    public int? AppliedCouponCodeId { get; set; }

    public decimal DiscountAmount { get; set; }
}
