using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }
        public required int EntityId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EditedBy { get; set; } = string.Empty;
        public DateTime EditedAt { get; set; }  
        public string EntityJson { get; set; } = string.Empty;
    }
}
