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
        public Boolean Active { get; set; }

        [MinLength(1)] [MaxLength(255)] public required string State { get; set; }

        public int PostCode { get; set; }

        [MinLength(1)] [MaxLength(255)] public required string City { get; set; }


        [MinLength(1)] [MaxLength(255)] public required string Street { get; set; }

        [MinLength(1)] [MaxLength(255)] public required string HouseNumber { get; set; }
        // TODO: uncoment when User exists
        // public int UserId { get; set; }
        //
        // [ForeignKey(nameof(UserId))] public virtual User? User { get; set; }
        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))] public virtual Order? Order { get; set; }

    }
}
