using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Helpers
{
    public static class DiscountExtensions
    {
        public static decimal GetLiveDiscountedPrice(this Product product)
        {
            return product.HasActiveDiscount()
                ? (product.Discount!.DiscountType == DiscountType.Percentage
                    ? product.Price - (product.Price * product.Discount.Value / 100)
                    : product.Price - product.Discount.Value)
                : product.Price;
        }

        public static bool HasActiveDiscount(this Product product)
        {
            var discount = product.Discount;
            return discount != null && discount.IsActive &&
                   discount.StartDate <= DateTime.UtcNow &&
                   discount.EndDate >= DateTime.UtcNow;
        }

        public static decimal? GetDiscountValue(this Product product)
        {
            return product.HasActiveDiscount() ? product.Discount!.Value : null;
        }

        public static DiscountType? GetDiscountType(this Product product)
        {
            return product.HasActiveDiscount() ? product.Discount!.DiscountType : null;
        }
    }


}
