using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface ICouponService
    {
        Task<ApiResponse<CouponDto>> GetCouponByCodeAsync(string code);
        //Task<bool> IsCouponValidAsync(string code, string userId);
        Task<ApiResponse<bool>> IsCouponValidAsync(string code, string userId);

    }
}
