using DataAccessLayer.Enums;

namespace BusinessLayer.DTOs.Order;

public class OrderDTO
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public int UserId { get; set; }
    public string? UserEmail { get; set; }
    public int? AddressId { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Updated { get; set; }
    public bool IsActive { get; set; }
}
