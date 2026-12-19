using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    // [Authorize(Roles = "Admin")]
    public class AdminFavoriteController : ApiBaseController
    {
        private readonly IAdminFavoriteService _adminFavoriteService;

        public AdminFavoriteController(IAdminFavoriteService adminFavoriteService)
        {
            _adminFavoriteService = adminFavoriteService;
        }

        [HttpGet("GetAllFavorites")]
        public async Task<IActionResult> GetAllFavorites([FromQuery] QueryOptions options)
        {
            var result = await _adminFavoriteService.GetAllFavoritesForAdminAsync(options);
            return StatusCode(result.StatusCode, result);
        }
    }
}
