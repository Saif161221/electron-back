using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.user
{
    public interface IUserCouponService
    {
        Task<ApiResponse<List<CouponDto>>> GetAvailableCouponsAsync();
        Task<ApiResponse<bool>> UseCouponAsync(int couponId, string userId);
        Task<ApiResponse<UserWithCouponsDto>> GetUserUsedCouponsAsync(string userId);
    }
}
