using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Address;

public class AddressUpdateDTO
{
    [MinLength(1)]
    [MaxLength(255)]
    public string? Street { get; set; }

    [MinLength(1)]
    [MaxLength(50)]
    public string? HouseNumber { get; set; }

    [MinLength(1)]
    [MaxLength(255)]
    public string? City { get; set; }

    public int? PostCode { get; set; }

    [MinLength(1)]
    [MaxLength(255)]
    public string? State { get; set; }

    // Optional link to user
    public int? UserId { get; set; }
}
