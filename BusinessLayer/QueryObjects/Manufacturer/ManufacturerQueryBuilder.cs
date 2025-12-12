using Microsoft.EntityFrameworkCore;
using ManufacturerEntity = DataAccessLayer.Models.Manufacturer;

namespace BusinessLayer.QueryObjects.Manufacturer
{
    public static class ManufacturerQueryBuilder
    {
        public static IQueryable<ManufacturerEntity> BuildQuery(
            IQueryable<ManufacturerEntity> query,
            ManufacturerFilterDTO filter)
        {
            if (filter == null)
            {
                return query;
            }

            query = query.AsNoTracking();

            if (filter.OnlyActive)
            {
                query = query.Where(m => m.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(m =>
                    m.Name.ToLower().Contains(term) ||
                    (m.Description != null && m.Description.ToLower().Contains(term)));
            }

            return query;
        }
    }
}
