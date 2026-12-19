using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ApiBaseController
    {
        private readonly IAdminDashboardService _dashboardService;

        public AdminDashboardController(IAdminDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("GetCounts")]
        public async Task<IActionResult> GetCounts()
        {
            var result = await _dashboardService.GetCountsAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("TopSellingProducts")]
        public async Task<IActionResult> GetTopSellingProducts([FromQuery] int top = 10)
        {
            var result = await _dashboardService.GetTopSellingProductsAsync(top);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("CouponUsageStats")]
        public async Task<IActionResult> GetCouponUsageStats()
        {
            var result = await _dashboardService.GetCouponUsageStatsAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("SalesPerDay")]
        public async Task<IActionResult> GetSalesPerDay([FromQuery] QueryOptions options)
        {
            var result = await _dashboardService.GetSalesPerDayAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("LowStockProducts")]
        public async Task<IActionResult> GetLowStockProducts([FromQuery] int LowStock = 20)
        {
            var result = await _dashboardService.GetLowStockProductsAsync(LowStock);
            return StatusCode(result.StatusCode, result);
        }


    }
}
