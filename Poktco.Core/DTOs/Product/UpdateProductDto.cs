using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Product
{
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string SKU { get; set; } = null!;
        public bool IsActive { get; set; }

        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }

        public List<IFormFile>? NewImageFiles { get; set; }
        public List<string>? NewImageUrls { get; set; }

        //public int FakeSoldCount { get; set; }
        public int SoldCount { get; set; }

        public ProductDiscountDto? Discount { get; set; }

    }
}
