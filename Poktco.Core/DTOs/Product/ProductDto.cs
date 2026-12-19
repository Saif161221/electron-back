using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public decimal Price { get; set; }
     
        public decimal? DiscountedPrice { get; set; }
        public DiscountType? DiscountType { get; set; }
        public decimal? DiscountValue { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public decimal MainRating { get; set; }
        public bool IsActive { get; set; }
        public int StockQuantity { get; set; }

        public int SoldCount { get; set; }
        public bool HasDiscount => DiscountedPrice.HasValue && DiscountedPrice.Value < Price;
        public int ReviewCount { get; set; }

        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }
    }
}
