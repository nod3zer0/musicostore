namespace BusinessLayer.DTOs.OrderItem;

public class OrderItemOrderInfo
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
