using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.Order;

public class OrderCreateModel
{
    [Required]
    public int UserId { get; set; }

    public int? AddressId { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "Order must have at least one item")]
    public List<OrderItemCreateModel> Items { get; set; } = new();
}

public class OrderItemCreateModel
{
    [Required]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; }
}
