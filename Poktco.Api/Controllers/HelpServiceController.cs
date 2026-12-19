using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.DTOs.HelpService;
using Poktco.Core.Interfaces;
using System.ComponentModel.Design;

namespace Poktco.Api.Controllers
{

    public class HelpServiceController : ApiBaseController
    {
        private readonly IHelpServiceRepository _helpServiceRepository;
        private readonly ILogger<HelpServiceController> _logger;

        public HelpServiceController(
            IHelpServiceRepository helpServiceRepository,
            ILogger<HelpServiceController> logger)
        {
            _helpServiceRepository = helpServiceRepository;
            _logger = logger;
        }

        [HttpGet("GetAll")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _helpServiceRepository.GetAllAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetById/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _helpServiceRepository.GetByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("Create")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] CreateHelpServiceDto dto)
        {
            var result = await _helpServiceRepository.CreateAsync(dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateHelpServiceDto dto)
        {
            var result = await _helpServiceRepository.UpdateAsync(id, dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _helpServiceRepository.DeleteAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
