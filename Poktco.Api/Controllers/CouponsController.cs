using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.Services.Programe;
using System.Security.Claims;

namespace Poktco.Api.Controllers
{
    [Authorize]
    public class CouponsController : ApiBaseController
    {
        private readonly ICouponService _couponService;
        private readonly ILogger<CouponsController> _logger;

        public CouponsController(ICouponService couponService, ILogger<CouponsController> logger)
        {
            _couponService = couponService;
            _logger = logger;
        }

        private string? GetUserId()
        {
            return User.FindFirst("_id")?.Value;
            //return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

    
        [HttpGet("GetByCode/{code}")]
        public async Task<ActionResult<ApiResponse<CouponDto>>> GetCouponByCode(string code)
        {
            var result = await _couponService.GetCouponByCodeAsync(code);
            return StatusCode(result.StatusCode, result);
        }

        
        [HttpGet("IsValid/{code}")]
        public async Task<ActionResult<bool>> IsCouponValid(string code)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مصرح له."));

            var isValid = await _couponService.IsCouponValidAsync(code, userId);
            return Ok(isValid);
        }
    }
}
