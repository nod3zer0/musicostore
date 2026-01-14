using MusicoStore.Models.User;

namespace MusicoStore.Models.AuditLog
{
    public class AuditLogOverviewModel
    {
        public int EntityId { get; set; }
        public UserModel? LastEditedBy { get; set; }
        public string LastAction { get; set; } = string.Empty;
        public DateTime LastEditedAt { get; set; }
        public int EditCount { get; set; }
        public string? PrevEntityStateJson { get; set; }
    }
}
