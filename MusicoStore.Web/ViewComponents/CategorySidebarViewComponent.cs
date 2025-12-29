using BusinessLayer.DTOs.Category;
using BusinessLayer.Services.Category;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.ViewComponents
{
    public class CategorySidebarViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public CategorySidebarViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Get active parent categories with subcategories from service
            var parentCategories = await _categoryService.GetActiveParentCategoriesAsync(CancellationToken.None);
            return View(parentCategories);
        }
    }
}
