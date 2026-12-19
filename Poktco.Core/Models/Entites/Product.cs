using static System.Net.Mime.MediaTypeNames;

namespace Poktco.Core.Models.Entites
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int RealSoldCount { get; set; } = 0;
        public int FakeSoldCount { get; set; } = 0;
        public string? SKU { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
       
        public int? BrandId { get; set; }      
        public Brand? Brand { get; set; }

        //public int? DiscountId { get; set; }
        public Discount? Discount { get; set; }

        public ICollection<Image>? Images { get; set; } = new List<Image>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();


        public decimal MainRating { get; set; } = 0;
        public int ReviewCount { get; set; } = 0;
    }
}