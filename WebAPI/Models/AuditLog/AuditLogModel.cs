using MusicoStore.Models.User;

namespace MusicoStore.Models.AuditLog
{
    public class AuditLogModel
    {
        public int Id { get; set; }
        public int EntityId { get; set; }
        public string Action { get; set; } = string.Empty;
        public UserModel? EditedBy { get; set; }
        public DateTime EditedAt { get; set; }
        public string PrevEntityStateJson { get; set; } = string.Empty;
    }
}
