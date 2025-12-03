using System.ComponentModel.DataAnnotations;

namespace MusicoStore.Models.Manufacturer
{
    public class ManufacturerUpdateModel
    {
        [Required, MinLength(2), MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required, MinLength(2)]
        public string Country { get; set; } = string.Empty;

        [Url, MaxLength(2048)]
        public string Website { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
