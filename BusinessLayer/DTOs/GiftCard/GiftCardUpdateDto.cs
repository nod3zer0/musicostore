using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.GiftCard
{
    public class GiftCardUpdateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Gift card name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Discount amount is required")]
        [Range(1, 100000, ErrorMessage = "Discount amount must be between 1 and 100,000 CZK")]
        public decimal DiscountAmount { get; set; }

        [Required(ErrorMessage = "Valid from date is required")]
        [DataType(DataType.Date)]
        public DateTime ValidFrom { get; set; }

        [Required(ErrorMessage = "Valid to date is required")]
        [DataType(DataType.Date)]
        public DateTime ValidTo { get; set; }
    }
}
