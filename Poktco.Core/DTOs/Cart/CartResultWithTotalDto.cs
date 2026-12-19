using Poktco.Core.Common.Poktco.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Cart
{
    public class CartResultWithTotalDto
    {
        public PaginatedResult<CartItemDto> PaginatedItems { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
