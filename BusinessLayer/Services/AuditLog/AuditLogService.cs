using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.Mappers;
using BusinessLayer.QueryObjects.AuditLog;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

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
                .GroupJoin(
                    _db.Users,
                    a => a.EditedBy,
                    u => u.Id,
                    (a, users) => new { Audit = a, Users = users }
                )
                .SelectMany(
                    x => x.Users.DefaultIfEmpty(),
                    (x, user) => new { x.Audit, User = user }
                )
                .OrderByDescending(x => x.Audit.EditedAt)
                .Select(x => AuditLogMapper.ToDto(x.Audit, x.User))
                .ToListAsync(ct);

            return logs;
        }

        public async Task<AuditLogOverviewDTO?> GetOverviewAsync(int entityId, CancellationToken ct)
        {
            var latest = await _db.AuditLogs
                .Where(x => x.EntityId == entityId)
                .OrderByDescending(x => x.EditedAt)
                .Select(x => new { x.EntityId, x.EditedAt, x.EditedBy, x.EntityJson, x.Action })
                .FirstOrDefaultAsync(ct);

            if (latest == null)
            {
                return null;
            }

            var editCount = await _db.AuditLogs.CountAsync(x => x.EntityId == entityId, ct);

            DataAccessLayer.Models.User? user = null;
            if (latest.EditedBy.HasValue)
            {
                user = await _db.Users.FirstOrDefaultAsync(u => u.Id == latest.EditedBy.Value, ct);
            }

            return AuditLogMapper.ToOverviewDto(
                entityId: entityId,
                lastEditedAt: latest.EditedAt,
                editCount: editCount,
                lastSnapshotJson: latest.EntityJson,
                lastAction: latest.Action,
                lastEditor: user
            );
        }
    }
}
