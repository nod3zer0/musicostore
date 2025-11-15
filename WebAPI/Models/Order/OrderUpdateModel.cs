using System.ComponentModel.DataAnnotations;
using DataAccessLayer.Enums;

namespace MusicoStore.Models.Order;

public class OrderUpdateModel
{
    [Required]
    public OrderStatus Status { get; set; }
}
