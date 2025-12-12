using Microsoft.EntityFrameworkCore;
using CategoryEntity = DataAccessLayer.Models.Category;

namespace BusinessLayer.QueryObjects.Category
{
    public static class CategoryQueryBuilder
    {
        public static IQueryable<CategoryEntity> BuildQuery(
            IQueryable<CategoryEntity> query,
            CategoryFilterDTO filter)
        {
            if (filter == null)
            {
                return query;
            }

            query = query.AsNoTracking();

            if (filter.OnlyActive)
            {
                query = query.Where(c => c.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    (c.Description != null && c.Description.ToLower().Contains(term)));
            }

            return query;
        }
    }
}
