using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class Category : BaseEntity
    {
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Description { get; set; }

        public int? ParentCategoryID { get; set; }

        [ForeignKey(nameof(ParentCategoryID))]
        public virtual Category? ParentCategory { get; set; }

        public virtual ICollection<Category>? SubCategories { get; set; }

        public virtual ICollection<ProductCategory>? ProductCategories { get; set; }
    }
}