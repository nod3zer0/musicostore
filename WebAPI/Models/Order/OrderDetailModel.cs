using DataAccessLayer.Enums;
using MusicoStore.Models.Address;

namespace MusicoStore.Models.Order;

public class OrderDetailModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public int? AddressId { get; set; }
    public AddressModel? ShippingAddress { get; set; }
    public List<OrderItemModel> OrderItems { get; set; } = new();
    public DateTime Created { get; set; }
    public DateTime? Updated { get; set; }
}
