using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.QueryObjects.AuditLog
{
    public class AuditLogFilterDTO
    {
        public int? EntityId { get; set; }
        public string? EditedBy { get; set; }
        public DateTime? EditedFrom { get; set; }
        public DateTime? EditedTo { get; set; }
    }
}
