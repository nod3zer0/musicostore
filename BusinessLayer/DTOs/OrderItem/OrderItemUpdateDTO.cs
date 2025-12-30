namespace BusinessLayer.DTOs.OrderItem;

public class OrderItemUpdateDTO
{
    public int Quantity { get; set; }

    public decimal PriceAtPurchase { get; set; }

    public int ProductId { get; set; }

    public int OrderId { get; set; }
}
