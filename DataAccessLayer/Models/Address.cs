using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Address : BaseEntity
    {
        [Required]
        [MinLength(1)]
        [MaxLength(255)]
        public required string State { get; set; }

        public int PostCode { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(255)]
        public required string City { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(255)]
        public required string Street { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(255)]
        public required string HouseNumber { get; set; }

        public int? UserId { get; set; }

        [ForeignKey(nameof(UserId))] public virtual User? User { get; set; }
        public bool IsDefault { get; set; } = false;

        // Navigation property for Orders that use this address
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
