using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Footer;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    //[Authorize]
    public class FooterController : ApiBaseController
    {
        private readonly IFooterService _footerService;
        private readonly ILogger<FooterController> _logger;

        public FooterController(IFooterService footerService, ILogger<FooterController> logger)
        {
            _footerService = footerService;
            _logger = logger;
        }

        [HttpGet("GetFooter")]
        public async Task<IActionResult> GetFooter()
        {
            var result = await _footerService.GetFooterAsync();
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("CreateFooter")]
        public async Task<IActionResult> CreateFooter([FromBody] CreateFooterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string>(400, "البيانات غير صالحة"));

            var result = await _footerService.CreateFooterAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateFooter/{id}")]
        public async Task<IActionResult> UpdateFooter(int id, [FromBody] UpdateFooterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string>(400, "البيانات غير صالحة"));

            var result = await _footerService.UpdateFooterAsync(id, dto);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteFooter")]
        public async Task<IActionResult> DeleteFooter()
        {
            var result = await _footerService.DeleteFooterAsync();
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("UpdateFooterToggles/{id}")]
        public async Task<IActionResult> UpdateFooterToggles(int id, [FromBody] FooterToggleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<string>(400, "البيانات غير صالحة"));

            var result = await _footerService.UpdateFooterTogglesAsync(id, dto);
            return StatusCode(result.StatusCode, result);
        }


    }
}
