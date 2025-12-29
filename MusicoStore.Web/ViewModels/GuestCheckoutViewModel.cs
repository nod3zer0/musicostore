using System.ComponentModel.DataAnnotations;
using BusinessLayer.DTOs.Address;

namespace MusicoStore.Web.ViewModels;

public class GuestCheckoutViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Street address is required")]
    [StringLength(200)]
    [Display(Name = "Street")]
    public string Street { get; set; } = string.Empty;

    [Required(ErrorMessage = "House number is required")]
    [StringLength(20)]
    [Display(Name = "House Number")]
    public string HouseNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required")]
    [StringLength(100)]
    [Display(Name = "City")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Postal code is required")]
    [Display(Name = "Postal Code")]
    public int PostCode { get; set; }

    [Required(ErrorMessage = "State is required")]
    [StringLength(100)]
    [Display(Name = "State/Region")]
    public string State { get; set; } = string.Empty;
}
