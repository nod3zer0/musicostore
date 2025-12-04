namespace MusicoStore.Models.AuditLog
{
    public class AuditLogOverviewModel
    {
        public int EntityId { get; set; }
        public string LastEditedBy { get; set; } = string.Empty;
        public string LastAction { get; set; } = string.Empty;
        public DateTime LastEditedAt { get; set; }
        public int EditCount { get; set; }
        public string? PrevEntityStateJson { get; set; }
    }
}
