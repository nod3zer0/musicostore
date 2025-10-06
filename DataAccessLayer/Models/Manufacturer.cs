using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Manufacturer : BaseEntity
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public string Country { get; set; }
        public DateTime? Established { get; set; }
        public virtual IEnumerable<Product>? Products { get; set; }
    }
}
