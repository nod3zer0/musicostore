using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.QueryObjects.AuditLog;
using MusicoStore.Models.AuditLog;

namespace MusicoStore.Mappers
{
    public static class AuditLogApiMapper
    {
        public static AuditLogModel ToModel(AuditLogDTO dto)
        {
            if (dto == null)
                return new AuditLogModel();

            return new AuditLogModel
            {
                Id = dto.Id,
                EntityId = dto.EntityId,
                EditedBy = dto.EditedBy == null ? null : UserApiMapper.ToModel(dto.EditedBy),
                EditedAt = dto.EditedAt,
                PrevEntityStateJson = dto.EntityJson,
                Action = dto.Action
            };
        }

        public static AuditLogOverviewModel ToModel(AuditLogOverviewDTO dto)
        {
            if (dto == null)
                return new AuditLogOverviewModel();

            return new AuditLogOverviewModel
            {
                EntityId = dto.EntityId,
                LastEditedBy = dto.LastEditedBy == null ? null : UserApiMapper.ToModel(dto.LastEditedBy),
                LastEditedAt = dto.LastEditedAt,
                EditCount = dto.ChangeCount,
                PrevEntityStateJson = dto.LastEntityJson,
                LastAction = dto.LastAction
            };
        }

        public static AuditLogFilterDTO ToDto(AuditLogFilterModel model)
        {
            if (model == null)
                return new AuditLogFilterDTO();

            return new AuditLogFilterDTO
            {
                EntityId = model.EntityId,
                EditedBy = model.EditedBy,
                EditedFrom = model.From,
                EditedTo = model.To
            };
        }
    }
}
