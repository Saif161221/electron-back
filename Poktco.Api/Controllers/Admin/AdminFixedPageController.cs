using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.DTOs.FixedPage;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
  
    //[Authorize(Roles = "Admin")]
    public class AdminFixedPageController : ApiBaseController
    {
        private readonly IAdminFixedPageService _adminFixedPageService;

        public AdminFixedPageController(IAdminFixedPageService adminFixedPageService)
        {
            _adminFixedPageService = adminFixedPageService;
        }

        [HttpPost("CreateFixedPage")]
        public async Task<IActionResult> CreateFixedPage([FromBody] CreateFixedPageDto dto)
        {
            var result = await _adminFixedPageService.CreateFixedPageAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateFixedPage")]
        public async Task<IActionResult> UpdateFixedPage([FromBody] UpdateFixedPageDto dto)
        {
            var result = await _adminFixedPageService.UpdateFixedPageAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteFixedPage/{id}")]
        public async Task<IActionResult> DeleteFixedPage(int id)
        {
            var result = await _adminFixedPageService.DeleteFixedPageAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
