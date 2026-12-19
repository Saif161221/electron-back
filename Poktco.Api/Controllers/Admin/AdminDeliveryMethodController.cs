using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.DTOs.DeliveryMethod;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    //[Authorize(Roles = "Admin")]
    public class AdminDeliveryMethodController : ApiBaseController
    {
        private readonly IAdminDeliveryMethodService _adminDeliveryMethodService;
        private readonly ILogger<AdminDeliveryMethodController> _logger;

        public AdminDeliveryMethodController(IAdminDeliveryMethodService adminDeliveryMethodService, ILogger<AdminDeliveryMethodController> logger)
        {
            _adminDeliveryMethodService = adminDeliveryMethodService;
            _logger = logger;
        }

        [HttpPost("CreateDeliveryMethod")]
        public async Task<IActionResult> CreateDeliveryMethod([FromBody] CreateDeliveryMethodDto dto)
        {
            var result = await _adminDeliveryMethodService.CreateAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateDeliveryMethod")]
        public async Task<IActionResult> UpdateDeliveryMethod([FromBody] UpdateDeliveryMethodDto dto)
        {
            var result = await _adminDeliveryMethodService.UpdateAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteDeliveryMethod/{id}")]
        public async Task<IActionResult> DeleteDeliveryMethod(int id)
        {
            var result = await _adminDeliveryMethodService.DeleteAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
