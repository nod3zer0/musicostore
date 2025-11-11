using Microsoft.EntityFrameworkCore;
using ProductQ = DataAccessLayer.Models.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.QueryObjects.Product
{
    public static class ProductQueryBuilder
    {
        public static IQueryable<ProductQ> BuildQuery(
            IQueryable<ProductQ> query,
            ProductFilterDTO filter)
        {
            if (filter == null)
            {
                return query;
            }

            query = query.AsNoTracking();

            if (filter.OnlyActive)
            {
                query = query.Where(p => p.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var n = filter.Name.Trim();
                query = query.Where(p => p.Name.Contains(n));
            }

            if (!string.IsNullOrWhiteSpace(filter.Description))
            {
                var d = filter.Description.Trim();
                query = query.Where(p => p.Description != null && p.Description.Contains(d));
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= filter.MinPrice.Value);
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);
            }

            if (filter.ManufacturerId.HasValue)
            {
                query = query.Where(p => p.ManufacturerId == filter.ManufacturerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Manufacturer))
            {
                var m = filter.Manufacturer.Trim();
                query = query.Where(p => p.Manufacturer != null && p.Manufacturer.Name.Contains(m));
            }

            if (filter.CategoryIds != null && filter.CategoryIds.Count > 0)
            {
                query = query.Where(p => p.ProductCategories != null &&
                    p.ProductCategories.Any(pc => filter.CategoryIds.Contains(pc.CategoryID)));
            }

            if (filter.OnlyInStock)
            {
                query = query.Where(p => p.Stock > 0);
            }

            return query;
        }
    }
}
