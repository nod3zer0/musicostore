using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.QueryObjects.AuditLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services.AuditLog
{
    public interface IAuditLogService
    {
        Task LogAsync(AuditLogCreateDTO dto, CancellationToken ct);
        Task<IReadOnlyList<AuditLogDTO>> GetFilteredAsync(AuditLogFilterDTO filter, CancellationToken ct);
        Task<AuditLogOverviewDTO?> GetOverviewAsync(int entityId, CancellationToken ct);
    }
}
