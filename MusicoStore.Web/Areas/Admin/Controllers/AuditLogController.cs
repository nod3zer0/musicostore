using BusinessLayer.DTOs.AuditLog;
using BusinessLayer.QueryObjects.AuditLog;
using BusinessLayer.Services.AuditLog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MusicoStore.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AuditLogController : Controller
    {
        private static readonly TimeSpan DefaultLookback = TimeSpan.FromDays(7);

        private readonly IAuditLogService _auditLogService;
        private readonly ILogger<AuditLogController> _logger;

        public AuditLogController(IAuditLogService auditLogService, ILogger<AuditLogController> logger)
        {
            _auditLogService = auditLogService;
            _logger = logger;
        }

        public async Task<IActionResult> Index([FromQuery] AuditLogFilterDTO filter, CancellationToken ct = default)
        {
            filter ??= new AuditLogFilterDTO();

            try
            {
                ApplyDefaults(filter);
                NormalizeRange(filter);

                var logs = await _auditLogService.GetFilteredAsync(filter, ct);

                ViewBag.Filter = filter;

                return View(logs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading audit logs");
                TempData["ErrorMessage"] = "Failed to load audit logs.";
                ViewBag.Filter = filter;
                return View(Array.Empty<AuditLogDTO>());
            }
        }

        public async Task<IActionResult> Overview(int entityId, CancellationToken ct = default)
        {
            try
            {
                var overview = await _auditLogService.GetOverviewAsync(entityId, ct);
                if (overview == null)
                {
                    TempData["ErrorMessage"] = "Audit overview not found.";
                    return RedirectToAction(nameof(Index), new { EntityId = entityId });
                }

                return View(overview);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading audit overview for entity {EntityId}", entityId);
                TempData["ErrorMessage"] = "Failed to load audit overview.";
                return RedirectToAction(nameof(Index), new { EntityId = entityId });
            }
        }

        private void ApplyDefaults(AuditLogFilterDTO filter)
        {
            if (filter.EditedFrom == null && filter.EditedTo == null)
            {
                var now = DateTime.UtcNow;
                filter.EditedTo = now;
                filter.EditedFrom = now.Subtract(DefaultLookback);
            }
        }

        private void NormalizeRange(AuditLogFilterDTO filter)
        {
            if (filter.EditedFrom != null && filter.EditedTo != null && filter.EditedFrom > filter.EditedTo)
            {
                (filter.EditedFrom, filter.EditedTo) = (filter.EditedTo, filter.EditedFrom);
                TempData["ErrorMessage"] = "Date From was greater than To. The range was automatically corrected.";
            }
        }
    }
}
