using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    //[Authorize(Roles = "Admin")]
    public class AdminCouponsController : ApiBaseController
    {
        private readonly IAdminCouponService _adminCouponService;
        private readonly ILogger<AdminCouponsController> _logger;

        public AdminCouponsController(IAdminCouponService adminCouponService, ILogger<AdminCouponsController> logger)
        {
            _adminCouponService = adminCouponService;
            _logger = logger;
        }


        [HttpPost("Create")]
        public async Task<ActionResult<ApiResponse<int>>> CreateCoupon([FromBody] CreateCouponDto dto)
        {
            var result = await _adminCouponService.CreateCouponAsync(dto);
            return StatusCode(result.StatusCode, result);
        }


        [HttpPut("Update")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateCoupon([FromBody] UpdateCouponDto dto)
        {
            var result = await _adminCouponService.UpdateCouponAsync(dto);
            return StatusCode(result.StatusCode, result);
        }


        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteCoupon(int id)
        {
            var result = await _adminCouponService.DeleteCouponAsync(id);
            return StatusCode(result.StatusCode, result);
        }


        [HttpGet("All")]
        public async Task<ActionResult<ApiResponse<List<CouponDto>>>> GetAllCoupons()
        {
            var result = await _adminCouponService.GetAllCouponsAsync();
            return StatusCode(result.StatusCode, result);
        }


        [HttpGet("Details/{id}")]
        public async Task<ActionResult<ApiResponse<CouponDetailsDto>>> GetCouponDetails(int id)
        {
            var result = await _adminCouponService.GetCouponDetailsAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
