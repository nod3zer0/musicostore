using DataAccessLayer.Enums;

namespace BusinessLayer.DTOs.Order;

public class OrderUpdateDTO
{
    public OrderStatus Status { get; set; }
}
