using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; }

        [MinLength(1)] [MaxLength(50)] public required string State { get; set; }

        public int TotalAmount { get; set; }

        [MinLength(1)] [MaxLength(255)] public required string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))] public virtual User? User { get; set; }
        public int AddressId { get; set; }

        [ForeignKey(nameof(AddressId))] public virtual Address? Address { get; set; }

        // Navigation property for OrderItems
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }
}
