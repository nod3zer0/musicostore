using DataAccessLayer.Enums;

namespace MusicoStore.Models.Order;

public class OrderFilterModel
{
    public int? UserId { get; set; }
    public OrderStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public bool IncludeInactive { get; set; } = false;
}
