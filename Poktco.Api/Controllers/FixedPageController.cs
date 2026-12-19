using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.FixedPage;
using Poktco.Core.Services.Programe;

namespace Poktco.Api.Controllers
{
    //[Authorize]
    public class FixedPageController : ApiBaseController
    {
        private readonly IFixedPageService _fixedPageService;

        public FixedPageController(IFixedPageService fixedPageService)
        {
            _fixedPageService = fixedPageService;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<ApiResponse<List<FixedPageDto>>>> GetAllFixedPages()
        {
            var result = await _fixedPageService.GetAllFixedPagesAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<FixedPageDto>>> GetFixedPageById(int id)
        {
            var result = await _fixedPageService.GetFixedPageByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
