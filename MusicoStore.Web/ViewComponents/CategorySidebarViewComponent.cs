using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Web.ViewComponents
{
    public class CategorySidebarViewComponent : ViewComponent
    {
        private readonly MusicoStoreDBContext _db;

        public CategorySidebarViewComponent(MusicoStoreDBContext db)
        {
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Get all active categories with their subcategories
            var allCategories = await _db.Categories
                .Where(c => c.IsActive)
                .Include(c => c.SubCategories)
                .OrderBy(c => c.Name)
                .ToListAsync();

            // Get only parent categories (those without a parent)
            var parentCategories = allCategories
                .Where(c => c.ParentCategoryID == null)
                .OrderBy(c => c.Name)
                .ToList();

            return View(parentCategories);
        }
    }
}
