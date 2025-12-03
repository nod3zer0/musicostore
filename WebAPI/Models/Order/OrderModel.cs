using DataAccessLayer.Enums;

namespace MusicoStore.Models.Order;

public class OrderModel
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public DateTime Created { get; set; }
}
