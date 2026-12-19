using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    //[Authorize(Roles = "Admin")]
    public class AdminSliderController : ApiBaseController
    {
        private readonly IAdminSliderService _adminSliderService;
        private readonly ILogger<AdminSliderController> _logger;

        public AdminSliderController(IAdminSliderService adminSliderService, ILogger<AdminSliderController> logger)
        {
            _adminSliderService = adminSliderService;
            _logger = logger;
        }

        [HttpPost("CreateSlider")]
        public async Task<IActionResult> CreateSlider([FromBody] CreateSliderDto dto)
        {
            var result = await _adminSliderService.CreateSliderAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateSlider")]
        public async Task<IActionResult> UpdateSlider([FromBody] UpdateSliderDto dto)
        {
            var result = await _adminSliderService.UpdateSliderAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("AddSliderImage")]
        public async Task<IActionResult> AddSliderImage([FromForm] CreateSliderImageDto dto)
        {
            var result = await _adminSliderService.AddSliderImagesAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateSliderImage")]
        public async Task<IActionResult> UpdateSliderImage([FromForm] UpdateSliderImageDto dto)
        {
            var result = await _adminSliderService.UpdateSliderImageAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteSliderImage")]
        public async Task<IActionResult> DeleteSliderImage([FromBody] DeleteSliderImageDto dto)
        {
            var result = await _adminSliderService.DeleteSliderImageAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteAllSliderImages/{sliderId}")]
        public async Task<IActionResult> DeleteAllSliderImages(int sliderId)
        {
            var result = await _adminSliderService.DeleteAllSliderImagesAsync(sliderId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteSlider/{sliderId}")]
        public async Task<IActionResult> DeleteSlider(int sliderId)
        {
            var result = await _adminSliderService.DeleteSliderAsync(sliderId);
            return StatusCode(result.StatusCode, result);
        }

    }
}
