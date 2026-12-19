using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    //[Authorize]
    public class BrandController : ApiBaseController
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet("GetBrandById/{id}")]
        public async Task<IActionResult> GetBrandById(int id)
        {
            var result = await _brandService.GetBrandByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetAllBrands")]
        public async Task<IActionResult> GetAllBrands([FromQuery] QueryOptions options)
        {
            var result = await _brandService.GetAllBrandsAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetBrandWithProducts/{id}")]
        public async Task<IActionResult> GetBrandWithProducts(int id)
        {
            var result = await _brandService.GetBrandWithProductsAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
