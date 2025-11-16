using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.Address;

public class AddressCreateModel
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

    public int? UserId { get; set; }

    public bool IsDefault { get; set; } = false;
}
