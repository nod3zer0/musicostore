using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Category
{
    public class CategoryUpdateDTO
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? ParentCategoryID { get; set; }

        public bool IsActive { get; set; }

        public DateTime? Updated { get; set; }
    }
}
