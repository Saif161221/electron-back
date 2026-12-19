using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Favorite;
using Poktco.Core.Services.Programe;
using System.Security.Claims;

namespace Poktco.Api.Controllers
{

    [Authorize]
    public class FavoriteController : ApiBaseController
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        private string? GetUserId()
        {
            return User.FindFirst("_id")?.Value;
            //return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
        [HttpPost("AddFavorite")]
        public async Task<IActionResult> AddFavorite([FromBody] CreateFavoriteDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _favoriteService.AddFavoriteAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("RemoveFavorite/{id}")]
        public async Task<IActionResult> RemoveFavorite(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _favoriteService.RemoveFavoriteAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetMyFavorites")]
        public async Task<IActionResult> GetUserFavorites([FromQuery] QueryOptions options)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _favoriteService.GetUserFavoritesAsync(userId, options);
            return StatusCode(result.StatusCode, result);
        }
    }
}
