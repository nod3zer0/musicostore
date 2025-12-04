using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.DTOs.AuditLog
{
    public class AuditLogDTO
    {
        public int Id { get; set; }
        public int EntityId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EditedBy { get; set; } = string.Empty;
        public DateTime EditedAt { get; set; }
        public string EntityJson { get; set; } = string.Empty;
    }
}
