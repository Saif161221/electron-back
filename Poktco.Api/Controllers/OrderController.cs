using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    [Authorize]
    public class OrderController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private string? GetUserId()
        {
            return User.FindFirst("_id")?.Value;
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _orderService.CreateOrderAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMyOrders")]
        public async Task<IActionResult> GetUserOrders([FromQuery] OrderQueryOptions options)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _orderService.GetUserOrdersAsync(userId, options);
            return StatusCode(result.StatusCode, result);
        }


        [HttpGet("GetOrderDetails/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _orderService.GetOrderDetailsAsync(orderId, userId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
