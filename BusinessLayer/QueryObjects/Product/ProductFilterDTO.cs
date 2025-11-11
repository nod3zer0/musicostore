using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.QueryObjects.Product
{
    public class ProductFilterDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? ManufacturerId { get; set; }
        public string? Manufacturer { get; set; }
        public ICollection<int>? CategoryIds { get; set; }
        public bool OnlyInStock { get; set; } = false;
        public bool OnlyActive { get; set; } = false;
    }
}
