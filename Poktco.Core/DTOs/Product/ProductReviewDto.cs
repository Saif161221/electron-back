using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Product
{
    public class ProductReviewDto
    {
        public int Id { get; set; }
        public string? ReviewerName { get; set; }
        public string? Comment { get; set; }
        public ProductRating Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UserId { get; set; } = string.Empty;
    }
}
