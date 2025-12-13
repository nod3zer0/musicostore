using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Web.Models.Profile
{
    public class ProfileViewModel
    {
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "First Name")]
        [StringLength(255, ErrorMessage = "First name cannot exceed 255 characters")]
        public string? FirstName { get; set; }

        [Display(Name = "Last Name")]
        [StringLength(255, ErrorMessage = "Last name cannot exceed 255 characters")]
        public string? LastName { get; set; }
    }
}
