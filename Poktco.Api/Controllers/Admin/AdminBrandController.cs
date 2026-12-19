using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.DTOs.Brands;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
  
    //[Authorize(Roles = "Admin")]
    public class AdminBrandController : ApiBaseController
    {
        private readonly IAdminBrandService _adminBrandService;
        private readonly ILogger<AdminBrandController> _logger;

        public AdminBrandController(IAdminBrandService adminBrandService, ILogger<AdminBrandController> logger)
        {
            _adminBrandService = adminBrandService;
            _logger = logger;
        }

        [HttpPost("CreateBrand")]
        public async Task<IActionResult> CreateBrand([FromForm] CreateBrandDto dto)
        {
            var result = await _adminBrandService.CreateBrandAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateBrand/{id}")]
        public async Task<IActionResult> UpdateBrand(int id, [FromForm] UpdateBrandDto dto)
        {
            var result = await _adminBrandService.UpdateBrandAsync(id, dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteBrand/{id}")]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var result = await _adminBrandService.DeleteBrandAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
