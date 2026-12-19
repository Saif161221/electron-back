using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Address;
using Poktco.Core.Services.Programe;
using System.Security.Claims;

namespace Poktco.Api.Controllers
{
    [Authorize]
    public class AddressController : ApiBaseController
    {
        private readonly IAddressService _addressService;
        private readonly ILogger<AddressController> _logger;

        public AddressController(IAddressService addressService, ILogger<AddressController> logger)
        {
            _addressService = addressService;
            _logger = logger;
        }

        // ✅ Helper to get current userId from JWT token
        private string? GetUserId()
        {
            return User.FindFirst("_id")?.Value;
            //return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        /// Create new address for current user
        [HttpPost]
        public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] CreateAddressDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _addressService.CreateAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Update an address for current user
        [HttpPut]
        public async Task<ActionResult<ApiResponse<bool>>> Update([FromBody] UpdateAddressDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _addressService.UpdateAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Delete an address by id (user-owned)
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _addressService.DeleteAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Get one address by id
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<AddressDto>>> GetById(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _addressService.GetByIdAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Get all addresses for current user
        [HttpGet("my-addresses")]
        public async Task<ActionResult<ApiResponse<List<AddressDto>>>> GetUserAddresses()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _addressService.GetUserAddressesAsync(userId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
