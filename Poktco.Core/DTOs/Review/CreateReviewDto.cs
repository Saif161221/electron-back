using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Review
{
    public class CreateReviewDto
    {
        public int ProductId { get; set; }
        public ProductRating Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
