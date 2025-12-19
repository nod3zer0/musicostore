using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuditLogQ = DataAccessLayer.Models.AuditLog;

namespace BusinessLayer.QueryObjects.AuditLog
{
    public static class AuditLogQueryBuilder
    {
        public static IQueryable<AuditLogQ> BuildQuery(
            IQueryable<AuditLogQ> query,
            AuditLogFilterDTO filter)
        {
            if (filter == null)
            {
                return query;
            }

            query = query.AsNoTracking();

            if (filter.EntityId.HasValue)
            {
                query = query.Where(x => x.EntityId == filter.EntityId.Value);
            }

            if (filter.EditedBy.HasValue)
            {
                query = query.Where(x => x.EditedBy == filter.EditedBy.Value);
            }

            if (filter.EditedFrom.HasValue)
            {
                query = query.Where(x => x.EditedAt >= filter.EditedFrom.Value);
            }

            if (filter.EditedTo.HasValue)
            {
                query = query.Where(x => x.EditedAt <= filter.EditedTo.Value);
            }

            return query;
        }
    }
}
