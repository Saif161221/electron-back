using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Cart;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    [Authorize]
    public class CartController : ApiBaseController
    {
        private readonly ICartService _cartService;
        private readonly ILogger<CartController> _logger;

        public CartController(ICartService cartService, ILogger<CartController> logger)
        {
            _cartService = cartService;
            _logger = logger;
        }

        private string? GetUserId()
        {
            return User.FindFirst("_id")?.Value;
        }


        [HttpGet("GetUserCart")]
        public async Task<ActionResult<ApiResponse<PaginatedResult<CartItemDto>>>> GetUserCart([FromQuery] QueryOptions options)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مصرح له"));

            var result = await _cartService.GetUserCartAsync(userId, options);
            return StatusCode(result.StatusCode, result);
        }


        [HttpPost("AddToCart")]
        public async Task<ActionResult<ApiResponse<int>>> AddToCart([FromBody] AddToCartDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مصرح له"));

            var result = await _cartService.AddToCartAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateCartItem")]
        public async Task<ActionResult<ApiResponse<bool>>> UpdateCartItem([FromBody] UpdateCartItemDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مصرح له"));

            var result = await _cartService.UpdateCartItemAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("RemoveCartItem/{cartItemId}")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoveCartItem(int cartItemId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مصرح له"));

            var result = await _cartService.RemoveCartItemAsync(cartItemId, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("ClearCart")]
        public async Task<ActionResult<ApiResponse<bool>>> ClearCart()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "المستخدم غير مصرح له"));

            var result = await _cartService.ClearCartAsync(userId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
