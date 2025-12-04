using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.AuditLog
{
    public class AuditLogOverviewDTO
    {
        public int EntityId { get; set; }
        public string LastEditedBy { get; set; } = string.Empty;
        public string LastAction { get; set; } = string.Empty;
        public DateTime LastEditedAt { get; set; }
        public int ChangeCount { get; set; }
        public string LastEntityJson { get; set; } = string.Empty;
    }
}
