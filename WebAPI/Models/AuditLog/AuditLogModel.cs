namespace MusicoStore.Models.AuditLog
{
    public class AuditLogModel
    {
        public int Id { get; set; }
        public int EntityId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EditedBy { get; set; } = string.Empty;
        public DateTime EditedAt { get; set; }
        public string PrevEntityStateJson { get; set; } = string.Empty;
    }
}
