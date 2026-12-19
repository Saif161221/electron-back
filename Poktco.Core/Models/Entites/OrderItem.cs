namespace Poktco.Core.Models.Entites
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int Quantity { get; set; }
      
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public decimal TotalPrice => DiscountedPrice * Quantity;

        // Snapshot
        public string ProductNameSnapshot { get; set; } = string.Empty;
        public string? ProductImageSnapshot { get; set; }
    }
}