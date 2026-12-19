using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
  
    //[Authorize]
    public class CategoryController : ApiBaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }   

        [HttpGet("GetCategoryById/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAllCategories([FromQuery] QueryOptions options)
        {
            var result = await _categoryService.GetAllCategoriesAsync(options);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCategoryProducts/{id}")]
        public async Task<IActionResult> GetCategoryProducts(int id)
        {
            var result = await _categoryService.GetCategoryWithProductsAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
