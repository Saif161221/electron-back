using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    //[Authorize]
    public class ProductController : ApiBaseController
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts([FromQuery] ProductQueryOptions options)
        {
            var result = await _productService.GetAllProductsAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetDiscountedProducts")]
        public async Task<IActionResult> GetDiscountedProducts([FromQuery] ProductQueryOptions options)
        {
            var result = await _productService.GetDiscountedProductsAsync(options);
            return StatusCode(result.StatusCode, result);
        }
    }
}
