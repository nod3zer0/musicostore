using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Enums;

namespace BusinessLayer.DTOs.Order;

public class OrderUpdateDTO
{
    [Required]
    public OrderStatus Status { get; set; }
}
