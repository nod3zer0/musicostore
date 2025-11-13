using BusinessLayer.Services.AuditLog;
using Microsoft.AspNetCore.Mvc;
using MusicoStore.Mappers;
using MusicoStore.Models.AuditLog;

namespace MusicoStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : Controller
    {
        private readonly IAuditLogService _auditService;

        public AuditLogController(IAuditLogService auditService)
        {
            _auditService = auditService;
        }

        [HttpGet("overview/{entityId:int}")]
        public async Task<IActionResult> GetOverview(int entityId, CancellationToken ct = default)
        {
            var dto = await _auditService.GetOverviewAsync(entityId, ct);

            if (dto == null)
            {
                return NotFound();
            }

            var model = AuditLogApiMapper.ToModel(dto);
            return Ok(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetAuditLogs(
            [FromQuery] AuditLogFilterModel filterModel,
            CancellationToken ct = default)
        {
            var filterDto = AuditLogApiMapper.ToDto(filterModel);

            var dtos = await _auditService.GetFilteredAsync(filterDto, ct);

            var models = dtos
                .Select(AuditLogApiMapper.ToModel)
                .ToList();

            return Ok(models);
        }
    }
}
