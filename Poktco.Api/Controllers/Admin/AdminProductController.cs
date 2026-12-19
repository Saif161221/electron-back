using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Product;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    //[Authorize(Roles = "Admin")]
    public class AdminProductController : ApiBaseController
    {
        private readonly IAdminProductService _adminProductService;
        private readonly ILogger<AdminProductController> _logger;

        public AdminProductController(IAdminProductService adminProductService, ILogger<AdminProductController> logger)
        {
            _adminProductService = adminProductService;
            _logger = logger;
        }

        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct([FromForm] CreateProductDto dto)
        {
            var result = await _adminProductService.CreateProductAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromForm] UpdateProductDto dto)
        {
            var result = await _adminProductService.UpdateProductAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _adminProductService.DeleteProductAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetProductDetailsForAdmin/{id}")]
        public async Task<IActionResult> GetProductDetailsForAdmin(int id)
        {
            var result = await _adminProductService.GetProductDetailsForAdminAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetAllProductDetailsForAdmin")]
        public async Task<IActionResult> GetAllProductDetailsForAdmin([FromQuery] QueryOptions options)
        {
            var result = await _adminProductService.GetAllProductDetailsForAdminAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("AddOrUpdateDiscount/{productId}")]
        public async Task<IActionResult> AddOrUpdateDiscount(int productId, [FromBody] ProductDiscountDto dto)
        {
            var result = await _adminProductService.AddOrUpdateDiscountAsync(productId, dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("RemoveDiscount/{productId}")]
        public async Task<IActionResult> RemoveDiscount(int productId)
        {
            var result = await _adminProductService.RemoveDiscountAsync(productId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("ExportProductsToExcel")]
        public async Task<IActionResult> ExportProductsToExcel()
        {
            var result = await _adminProductService.ExportProductsToExcelAsync();

            if (result.StatusCode != 200 || result.Data == null)
                return StatusCode(result.StatusCode, result);

            return File(result.Data,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Products_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }

        [HttpPost("import")]
        public async Task<ActionResult<ApiResponse<int>>> ImportProductsFromExcel(IFormFile file)
        {
            var result = await _adminProductService.ImportProductsFromExcelAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteMultipleProducts")]
        public async Task<IActionResult> DeleteMultipleProducts([FromBody] List<int> ids)
        {
            var result = await _adminProductService.DeleteMultipleProductsAsync(ids);
            return StatusCode(result.StatusCode, result);
        }
    }
}
