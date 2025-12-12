using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    /// <summary>
    /// Represents a single-use coupon code associated with a gift card
    /// </summary>
    public class CouponCode : BaseEntity
    {
        /// <summary>
        /// Unique coupon code string (e.g., "SUMMER2025")
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Foreign key to the gift card
        /// </summary>
        [Required]
        public int GiftCardId { get; set; }

        /// <summary>
        /// Navigation property to the gift card
        /// </summary>
        [ForeignKey(nameof(GiftCardId))]
        public virtual GiftCard? GiftCard { get; set; }

        /// <summary>
        /// Indicates if the coupon code has been used
        /// </summary>
        public bool IsUsed { get; set; } = false;

        /// <summary>
        /// Foreign key to the order where this coupon was used (nullable)
        /// </summary>
        public int? UsedInOrderId { get; set; }

        /// <summary>
        /// Navigation property to the order where this coupon was used
        /// </summary>
        public virtual Order? UsedInOrder { get; set; }

        /// <summary>
        /// Date and time when the coupon was used
        /// </summary>
        public DateTime? UsedAt { get; set; }
    }
}
