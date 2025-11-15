using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Models;

namespace BusinessLayer.DTOs.Order;

public class OrderUpdateDTO
{
    [Required]
    public OrderStatus Status { get; set; }
}
