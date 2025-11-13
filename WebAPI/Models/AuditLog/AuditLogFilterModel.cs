namespace MusicoStore.Models.AuditLog
{
    public class AuditLogFilterModel
    {
        public int? EntityId { get; set; }
        public string? EditedBy { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
