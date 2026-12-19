using Poktco.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Coupons
{
    public class CouponWithUsersDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public List<UserCouponDto> Users { get; set; } = new();
    }
}
