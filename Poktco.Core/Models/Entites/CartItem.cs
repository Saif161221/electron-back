namespace Poktco.Core.Models.Entites
{
    public class CartItem
    {
        public int Id { get; set; }
       
        public int? CartId { get; set; }
        public Cart? Cart { get; set; } = null!;

        public int? ProductId { get; set; }
        public Product? Product { get; set; } = null!;

        public int Quantity { get; set; }


        public string ProductNameSnapshot { get; set; } = string.Empty;
        public string? ProductImageSnapshot { get; set; }
        public decimal OriginalPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}