using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.User
{
    public class UserUpdateModel
    {
        [Required, MinLength(3), MaxLength(255)]
        public string Username { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? FirstName { get; set; }

        [MaxLength(255)]
        public string? LastName { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
