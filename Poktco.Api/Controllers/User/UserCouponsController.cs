using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.DTOs.Users;
using Poktco.Core.Services.Programe.user;
using System.Security.Claims;

namespace Poktco.Api.Controllers.User
{
    [Authorize]
    public class UserCouponsController : ApiBaseController
    {
        private readonly IUserCouponService _userCouponService;
        private readonly ILogger<UserCouponsController> _logger;

        public UserCouponsController(IUserCouponService userCouponService, ILogger<UserCouponsController> logger)
        {
            _userCouponService = userCouponService;
            _logger = logger;
        }

        // Helper method to get userId from token
        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

      
        [HttpGet("available")]
        public async Task<ActionResult<ApiResponse<List<CouponDto>>>> GetAvailableCoupons()
        {
            var result = await _userCouponService.GetAvailableCouponsAsync();
            return StatusCode(result.StatusCode, result);
        }

     
        [HttpPost("use/{couponId}")]
        public async Task<ActionResult<ApiResponse<bool>>> UseCoupon(int couponId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مسجل الدخول"));

            var result = await _userCouponService.UseCouponAsync(couponId, userId);
            return StatusCode(result.StatusCode, result);
        }

       
        [HttpGet("used")]
        public async Task<ActionResult<ApiResponse<UserWithCouponsDto>>> GetUserUsedCoupons()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مسجل الدخول"));

            var result = await _userCouponService.GetUserUsedCouponsAsync(userId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
