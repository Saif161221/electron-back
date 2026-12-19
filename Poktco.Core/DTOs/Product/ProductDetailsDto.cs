using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Product
{
    // Appear for users
    public class ProductDetailsDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Slug { get; set; }
        public string? Description { get; set; }
       
        public decimal Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        
        //public DiscountType? DiscountType { get; set; }
        //public decimal? DiscountValue { get; set; }

        public ProductDiscountDto DiscountDto { get; set; } = new();
        public bool HasDiscount => DiscountDto != null && DiscountDto.IsActive && DiscountDto.StartDate <= DateTime.Now && DiscountDto.EndDate >= DateTime.Now;


        public int StockQuantity { get; set; }
        public string? SKU { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;

        public decimal MainRating { get; set; }
        public int ReviewCount { get; set; }

        //public int FakeSoldCount { get; set; } // For show 
        public int SoldCount { get; set; } // For show 
        //public int RSoldCount { get; set; } // For show 

        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }


        public List<ProductImageDto> Images { get; set; } = new();
        public List<ProductReviewDto> Reviews { get; set; } = new();
    }
}
