using BusinessLayer.DTOs.Category;
using BusinessLayer.Services.Category;
using DataAccessLayer.Data;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MusicoStore.Web.ViewComponents
{
    public class CategorySidebarViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly MusicoStoreDBContext _db;

        public CategorySidebarViewComponent(ICategoryService categoryService, MusicoStoreDBContext db)
        {
            _categoryService = categoryService;
            _db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Get all active categories from cached service (uses 10-minute cache)
            var allCategoriesDto = await _categoryService.GetAllActiveAsync(CancellationToken.None);
            
            // Get IDs of parent categories (those without parents would need to be in DTO)
            // Since CategoryDTO doesn't have ParentCategoryID, we need to get the full data once
            // but we minimize this by using the cached list to know which IDs to fetch
            var categoryIds = allCategoriesDto.Select(c => c.Id).ToList();
            
            // Fetch minimal data needed for sidebar display (only for categories we know are active)
            var parentCategories = await _db.Categories
                .AsNoTracking()
                .Where(c => c.IsActive && c.ParentCategoryID == null && categoryIds.Contains(c.Id))
                .Include(c => c.SubCategories)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(parentCategories);
        }
    }
}
