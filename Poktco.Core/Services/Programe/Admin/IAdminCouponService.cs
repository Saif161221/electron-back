using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminCouponService
    {
        Task<ApiResponse<int>> CreateCouponAsync(CreateCouponDto dto);
        Task<ApiResponse<bool>> UpdateCouponAsync(UpdateCouponDto dto);
        Task<ApiResponse<bool>> DeleteCouponAsync(int id);
        Task<ApiResponse<List<CouponDto>>> GetAllCouponsAsync();
        Task<ApiResponse<CouponDetailsDto>> GetCouponDetailsAsync(int id);
    }
}
