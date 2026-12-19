using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Cart
{
    public class CartDto
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public List<CartItemDto> Items { get; set; } = new();

        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);

        public DateTime CreatedAt { get; set; }
    }
}
