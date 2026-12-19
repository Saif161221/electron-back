using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminAccountController : ApiBaseController
    {
        private readonly IAdminAccountService _adminAccountService;

        public AdminAccountController(IAdminAccountService adminAccountService)
        {
            _adminAccountService = adminAccountService;
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers([FromQuery] QueryOptions options)
        {
            var result = await _adminAccountService.GetAllUsersAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var result = await _adminAccountService.GetUserByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _adminAccountService.DeleteUserAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("ChangeUserRole")]
        public async Task<IActionResult> ChangeUserRole([FromQuery] string userId, [FromQuery] string newRole)
        {
            var result = await _adminAccountService.ChangeUserRoleAsync(userId, newRole);
            return StatusCode(result.StatusCode, result);
        }
    }
}