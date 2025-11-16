using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.Order;

public class OrderAddressUpdateModel
{
    [Required]
    public int AddressId { get; set; }
}