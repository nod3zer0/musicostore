namespace BusinessLayer.DTOs.GiftCard
{
    public class GiftCardUpdateDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal DiscountAmount { get; set; }

        public DateTime ValidFrom { get; set; }

        public DateTime ValidTo { get; set; }
    }
}
