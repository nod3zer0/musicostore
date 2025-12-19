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
        public static AuditLogDTO ToDto(AuditLog entity, User? user)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            return new AuditLogDTO
            {
                Id = entity.Id,
                EntityId = entity.EntityId,
                EditedBy = user == null ? null : UserMapper.ToDto(user),
                EditedAt = entity.EditedAt,
                EntityJson = entity.EntityJson,
                Action = entity.Action
            };
        }

        public static AuditLogOverviewDTO ToOverviewDto(
            int entityId,
            DateTime lastEditedAt,
            int editCount,
            string lastSnapshotJson,
            string lastAction,
            User? lastEditor
            )
        {
            return new AuditLogOverviewDTO
            {
                EntityId = entityId,
                LastEditedAt = lastEditedAt,
                ChangeCount = editCount,
                LastEntityJson = lastSnapshotJson,
                LastAction = lastAction,
                LastEditedBy = lastEditor == null ? null : UserMapper.ToDto(lastEditor),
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
