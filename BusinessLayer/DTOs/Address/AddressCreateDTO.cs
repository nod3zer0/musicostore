using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Address;

public class AddressCreateDTO
{
    [Required]
    [MinLength(1)]
    [MaxLength(255)]
    public string Street { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public string HouseNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(255)]
    public string City { get; set; } = string.Empty;

    [Required]
    [Range(1, 999999, ErrorMessage = "PostCode must be a positive value")]
    public int PostCode { get; set; }

    [Required]
    [MinLength(1)]
    [MaxLength(255)]
    public string State { get; set; } = string.Empty;

    // Optional link to user
    public int? UserId { get; set; }
    public bool IsDefault { get; set; } = false;
}
