using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.Mappers;
using BusinessLayer.QueryObjects.AuditLog;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services.AuditLog
{
    public class AuditLogService : IAuditLogService
    {
        private readonly MusicoStoreDBContext _db;
        private readonly ILogger<AuditLogService> _logger;

        public AuditLogService(
            MusicoStoreDBContext db,
            ILogger<AuditLogService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task LogAsync(AuditLogCreateDTO dto, CancellationToken ct)
        {
            try
            {
                var entity = AuditLogMapper.FromCreateDto(dto);

                _db.AuditLogs.Add(entity);
                await _db.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create AuditLog for entityId={EntityId}", dto.EntityId);
                throw;
            }
        }

        public async Task<IReadOnlyList<AuditLogDTO>> GetFilteredAsync(
            AuditLogFilterDTO filter,
            CancellationToken ct)
        {
            var query = AuditLogQueryBuilder.BuildQuery(_db.AuditLogs, filter);

            var logs = await query
                .OrderByDescending(x => x.EditedAt)
                .Select(x => AuditLogMapper.ToDto(x))
                .ToListAsync(ct);

            return logs;
        }

        public async Task<AuditLogOverviewDTO?> GetOverviewAsync(int entityId, CancellationToken ct)
        {
            var entries = await _db.AuditLogs
                .Where(x => x.EntityId == entityId)
                .OrderByDescending(x => x.EditedAt)
                .ToListAsync(ct);

            if (entries.Count == 0)
            {
                return null;
            }

            var latest = entries.First();

            return AuditLogMapper.ToOverviewDto(
                entityId: entityId,
                lastEditedBy: latest.EditedBy,
                lastEditedAt: latest.EditedAt,
                editCount: entries.Count,
                lastSnapshotJson: latest.EntityJson,
                lastAction: latest.Action
            );
        }
    }
}
