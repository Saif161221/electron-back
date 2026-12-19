using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Product
{
    public class CreateProductDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string SKU { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }

        public List<IFormFile>? ImageFiles { get; set; }
        public List<string>? ImageUrls { get; set; }

        //public int FakeSoldCount { get; set; } = 0;
        public int SoldCount { get; set; } = 0;
        public ProductDiscountDto? Discount { get; set; }

    }
}
