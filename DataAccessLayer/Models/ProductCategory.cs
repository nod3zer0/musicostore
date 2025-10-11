using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class ProductCategory : BaseEntity
    {
        public int CategoryID { get; set; }

        [ForeignKey(nameof(CategoryID))]
        public virtual Category? Category { get; set; }

        public int ProductID { get; set; }

        [ForeignKey(nameof(ProductID))]
        public virtual Product? Product { get; set; }
    }
}