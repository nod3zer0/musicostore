using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer.Enums;

namespace DataAccessLayer.Models
{
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))] public virtual User? User { get; set; }
     public int? AddressId { get; set; }

        [ForeignKey(nameof(AddressId))] public virtual Address? Address { get; set; }

        /// <summary>
        /// Foreign key to the applied coupon code (nullable)
        /// </summary>
        public int? AppliedCouponCodeId { get; set; }

        /// <summary>
        /// Navigation property to the applied coupon code
        /// </summary>
        public virtual CouponCode? AppliedCouponCode { get; set; }

        /// <summary>
        /// Discount amount applied from gift card
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        // Navigation property for OrderItems
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
