using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Manufacturer : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required, MinLength(2)]
        public string Country { get; set; } = string.Empty;

        [MaxLength(2048)]
        [Url]
        public string Website { get; set; } = string.Empty;

        public virtual IEnumerable<Product>? Products { get; set; }
    }
}
