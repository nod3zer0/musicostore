using BusinessLayer.DTOs.Product;

namespace BusinessLayer.DTOs.OrderItem;

public class OrderItemDetailDTO
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public decimal PriceAtPurchase { get; set; }
    public int ProductId { get; set; }
    public ProductDTO? Product { get; set; }
    public int OrderId { get; set; }
    public OrderItemOrderInfo? Order { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Updated { get; set; }
    public bool IsActive { get; set; }
}
