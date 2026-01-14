namespace MusicoStore.Web.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int MaxStock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public decimal Subtotal => Price * Quantity;
    }
}
