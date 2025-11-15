using BusinessLayer.DTOs.Address;
using BusinessLayer.DTOs.Product;
using DataAccessLayer.Models;

namespace BusinessLayer.DTOs.Order;

public class OrderDetailDTO
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public int? AddressId { get; set; }
    public AddressDTO? ShippingAddress { get; set; }
    public List<OrderItemDTO> OrderItems { get; set; } = new();
    public DateTime Created { get; set; }
    public DateTime? Updated { get; set; }
    public bool IsActive { get; set; }
}

public class OrderItemDTO
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal PriceAtPurchase { get; set; }
    public decimal Subtotal => Quantity * PriceAtPurchase;
}
