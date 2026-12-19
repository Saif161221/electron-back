using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Dashboard
{
    public class CouponUsageDto
    {
        public int CouponId { get; set; }
        public int UsageCount { get; set; }
        public string? CouponCode { get; set; }
    }

}
