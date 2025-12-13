using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Web.ViewComponents
{
    public class CategoryBreadcrumbViewComponent : ViewComponent
    {
        private readonly MusicoStoreDBContext _db;

        public CategoryBreadcrumbViewComponent(MusicoStoreDBContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? categoryId)
        {
            var breadcrumbs = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { Name = "Home", Url = "/", IsActive = false }
            };

            if (categoryId.HasValue)
            {
                // Fetch the selected category with its parent
                var category = await _db.Categories
                    .Include(c => c.ParentCategory)
                    .FirstOrDefaultAsync(c => c.Id == categoryId.Value && c.IsActive);

                if (category != null)
                {
                    // Build the path from root to current category
                    var path = new List<Category>();
                    var current = category;

                    while (current != null)
                    {
                        path.Insert(0, current);
                        current = current.ParentCategory;
                    }

                    // Add each category in the path to breadcrumbs
                    for (int i = 0; i < path.Count; i++)
                    {
                        var cat = path[i];
                        var isLast = i == path.Count - 1;

                        breadcrumbs.Add(new BreadcrumbItem
                        {
                            Name = cat.Name,
                            Url = $"/TestOrder/Index?categoryId={cat.Id}",
                            IsActive = isLast
                        });
                    }
                }
                else
                {
                    // Category not found, just show "All Products"
                    breadcrumbs.Add(new BreadcrumbItem { Name = "All Products", Url = "/TestOrder/Index", IsActive = true });
                }
            }
            else
            {
                // No category selected, show "All Products"
                breadcrumbs.Add(new BreadcrumbItem { Name = "All Products", Url = "/TestOrder/Index", IsActive = true });
            }

            return View(breadcrumbs);
        }
    }

    public class BreadcrumbItem
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
