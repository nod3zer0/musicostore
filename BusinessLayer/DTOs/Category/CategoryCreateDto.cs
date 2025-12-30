using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Category
{
    public class CategoryCreateDTO
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? ParentCategoryID { get; set; }
    }
}
