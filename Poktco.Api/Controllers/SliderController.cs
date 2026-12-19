using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    //[Authorize]
    public class SliderController : ApiBaseController
    {
        private readonly ISliderService _sliderService;
        private readonly ILogger<SliderController> _logger;

        public SliderController(ISliderService sliderService, ILogger<SliderController> logger)
        {
            _sliderService = sliderService;
            _logger = logger;
        }

        [HttpGet("GetAllSliderImages")]
        public async Task<IActionResult> GetAllSliderImages()
        {
            var result = await _sliderService.GetAllSliderImagesAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetSliderImageById/{imageId}")]
        public async Task<IActionResult> GetSliderImageById(int imageId)
        {
            var result = await _sliderService.GetSliderImageByIdAsync(imageId);
            return StatusCode(result.StatusCode, result);
        }


        [HttpGet("GetAllSliders")]
        public async Task<IActionResult> GetAllSliders()
        {
            var result = await _sliderService.GetAllSlidersAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetSliderById/{id}")]
        public async Task<IActionResult> GetSliderById(int id)
        {
            var result = await _sliderService.GetSliderByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }


    }
}
