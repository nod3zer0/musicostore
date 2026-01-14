using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    /// <summary>
    /// Represents a gift card with multiple coupon codes for price reduction
    /// </summary>
    public class GiftCard : BaseEntity
    {
        /// <summary>
        /// Name or description of the gift card
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Price reduction amount in CZK
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Start date of gift card validity
        /// </summary>
        [Required]
        public DateTime ValidFrom { get; set; }

        /// <summary>
        /// End date of gift card validity
        /// </summary>
        [Required]
        public DateTime ValidTo { get; set; }

        /// <summary>
        /// Navigation property for associated coupon codes
        /// </summary>
        public virtual ICollection<CouponCode> CouponCodes { get; set; } = new List<CouponCode>();

        /// <summary>
        /// Checks if the gift card is currently valid based on dates
        /// </summary>
        public bool IsValid(DateTime checkDate)
        {
            return checkDate >= ValidFrom && checkDate <= ValidTo;
        }
    }
}
