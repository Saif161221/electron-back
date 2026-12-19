using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.Services.Programe;
using Poktco.Core.Services.Programe.Admin;

namespace Poktco.Api.Controllers.Admin
{
    //[Authorize(Roles = "Admin")]
    public class AdminCategoryController : ApiBaseController
    {
        private readonly IAdminCategoryService  _adminCategoryService;
        private readonly ILogger<CategoryController> _logger;

        public AdminCategoryController(IAdminCategoryService  adminCategoryService, ILogger<CategoryController> logger)
        {
            _adminCategoryService = adminCategoryService ;
            _logger = logger;
        }

        [HttpPost("CreateCategory")]
        public async Task<IActionResult> CreateCategory([FromForm] CreateCategoryDto dto)
        {
            var result = await _adminCategoryService.CreateCategoryAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory([FromForm] UpdateCategoryDto dto)
        {
            var result = await _adminCategoryService.UpdateCategoryAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _adminCategoryService.DeleteCategoryAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
