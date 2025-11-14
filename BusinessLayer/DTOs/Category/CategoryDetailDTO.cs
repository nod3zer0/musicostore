using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.Category
{
    public class CategoryDetailDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public CategoryBasicDTO? ParentCategory { get; set; }

        // Hierarchy
        public int SubCategoryCount { get; set; }
        public List<CategoryBasicDTO>? SubCategories { get; set; }

        // Products
        public int ProductCount { get; set; }

        // Status
        public bool IsActive { get; set; }
        public bool IsRootCategory { get; set; }

        // Audit trail
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }
    }
}
