using BusinessLayer.DTOs.Order;

namespace BusinessLayer.QueryObjects.Order;

public static class OrderQueryBuilder
{
    public static IQueryable<DataAccessLayer.Models.Order> BuildQuery(
        IQueryable<DataAccessLayer.Models.Order> query,
        OrderFilterDTO filter)
    {
        if (filter.UserId.HasValue)
        {
            query = query.Where(o => o.UserId == filter.UserId.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(o => o.Status == filter.Status.Value);
        }

        if (filter.FromDate.HasValue)
        {
            query = query.Where(o => o.OrderDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(o => o.OrderDate <= filter.ToDate.Value);
        }

        if (filter.MinAmount.HasValue)
        {
            query = query.Where(o => o.TotalAmount >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            query = query.Where(o => o.TotalAmount <= filter.MaxAmount.Value);
        }

        if (!filter.IncludeInactive)
        {
            query = query.Where(o => o.IsActive);
        }

        return query;
    }
}
