using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Coupons
{
    public class CouponDetailsDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public DiscountType DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public int? MaxUsage { get; set; }
        public int UsageCount { get; set; }
        public bool IsActive { get; set; }

        public List<UserCouponDto> UsedByUsers { get; set; } = new();
    }
}
