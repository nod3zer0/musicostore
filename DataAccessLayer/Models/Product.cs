using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Product : BaseEntity
    {
        [MinLength(1)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(500)]
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int ManufacturerId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(ManufacturerId))]
        public virtual Manufacturer? Manufacturer { get; set; }

        public int PrimaryCategoryId { get; set; }

        [JsonIgnore]
        [ForeignKey(nameof(PrimaryCategoryId))]
        public virtual Category? PrimaryCategory { get; set; }

        public virtual ICollection<ProductCategory>? ProductCategories { get; set; }
    }
}
