using BusinessLayer.DTOs.AuditLog;
using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Mappers
{
    public static class AuditLogMapper
    {
        public static AuditLogDTO ToDto(AuditLog entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            return new AuditLogDTO
            {
                Id = entity.Id,
                EntityId = entity.EntityId,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt,
                EntityJson = entity.EntityJson,
                Action = entity.Action
            };
        }

        public static AuditLogOverviewDTO ToOverviewDto(
            int entityId,
            string lastEditedBy,
            DateTime lastEditedAt,
            int editCount,
            string lastSnapshotJson,
            string lastAction
            )
        {
            return new AuditLogOverviewDTO
            {
                EntityId = entityId,
                LastEditedBy = lastEditedBy,
                LastEditedAt = lastEditedAt,
                ChangeCount = editCount,
                LastEntityJson = lastSnapshotJson,
                LastAction = lastAction
            };
        }

        public static AuditLog FromCreateDto(AuditLogCreateDTO dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            return new AuditLog
            {
                EntityId = dto.EntityId,
                EditedBy = dto.EditedBy,
                EntityJson = dto.EntityJson,
                EditedAt = DateTime.UtcNow,
                Action = dto.Action
            };
        }
    }
}
