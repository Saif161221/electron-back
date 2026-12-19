using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Cart
{
    public class CartItemDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public int Quantity { get; set; }

        public decimal OriginalPrice { get; set; }
        public decimal? DiscountValue { get; set; }
        public DiscountType? DiscountType { get; set; }

        public bool HasDiscount => DiscountType != null && DiscountValue.HasValue && DiscountValue.Value > 0;

        public decimal DiscountedPrice
        {
            get
            {
                if (!HasDiscount)
                    return OriginalPrice;

                return DiscountType == Enums.DiscountType.Percentage
                    ? OriginalPrice - (OriginalPrice * DiscountValue.Value / 100)
                    : OriginalPrice - DiscountValue.Value;
            }
        }

        public decimal TotalPrice => DiscountedPrice * Quantity;
    }



}
