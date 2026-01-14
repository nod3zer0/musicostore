using BusinessLayer.DTOs.Product;
using BusinessLayer.QueryObjects.Product;
using BusinessLayer.Services.Category;
using BusinessLayer.Services.Manufacturer;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MusicoStore.Web.Helpers
{
    /// <summary>
    /// Helper class for populating filter dropdowns to avoid code duplication
    /// </summary>
    public static class FilterDropdownHelper
    {
        /// <summary>
        /// Fills ViewBag with manufacturer and category dropdown data for product filtering
        /// </summary>
        /// <param name="manufacturerService">Service for fetching manufacturers</param>
        /// <param name="categoryService">Service for fetching categories</param>
        /// <param name="filter">Current filter state</param>
        /// <param name="viewBag">ViewBag to populate</param>
        /// <param name="ct">Cancellation token</param>
        public static async Task FillProductFilterDropdownsAsync(
            IManufacturerService manufacturerService,
            ICategoryService categoryService,
            ProductFilterDTO filter,
            dynamic viewBag,
            CancellationToken ct)
        {
            // Get manufacturers
            var manufacturers = await manufacturerService.GetAllActiveAsync(ct);
            viewBag.Manufacturers = manufacturers
                .Select(m => new SelectListItem(
                    text: m.Name,
                    value: m.Id.ToString(),
                    selected: filter.ManufacturerId == m.Id))
                .ToList();

            // Get categories
            var categories = await categoryService.GetAllAsync(ct);
            var activeCategories = categories.Where(c => c.IsActive).ToList();

            var selected = filter.CategoryIds?.ToHashSet() ?? new HashSet<int>();
            viewBag.Categories = activeCategories
                .Select(c => new SelectListItem(
                    text: c.Name,
                    value: c.Id.ToString(),
                    selected: selected.Contains(c.Id)))
                .ToList();
        }
    }
}
