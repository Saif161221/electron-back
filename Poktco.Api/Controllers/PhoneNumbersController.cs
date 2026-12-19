using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.PhoneNumber;
using Poktco.Core.Services.Programe;
using System.Security.Claims;

namespace Poktco.Api.Controllers
{
    [Authorize]
    public class PhoneNumbersController : ApiBaseController
    {
        private readonly IPhoneNumberService _phoneNumberService;
        private readonly ILogger<PhoneNumbersController> _logger;

        public PhoneNumbersController(IPhoneNumberService phoneNumberService, ILogger<PhoneNumbersController> logger)
        {
            _phoneNumberService = phoneNumberService;
            _logger = logger;
        }

        // Helper to extract userId from JWT
        private string? GetUserId()
        {
            //return User.FindFirstValue(ClaimTypes.NameIdentifier);
            return User.FindFirst("_id")?.Value;
        }

        /// Create a new phone number
        [HttpPost("AddPhoneNumber")]
        public async Task<ActionResult<ApiResponse<int>>> Create([FromBody] CreatePhoneNumberDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _phoneNumberService.AddPhoneNumberAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Update an existing phone number
        [HttpPut("UpdatePhoneNumber")]
        public async Task<ActionResult<ApiResponse<string>>> Update([FromBody] UpdatePhoneNumberDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _phoneNumberService.UpdatePhoneNumberAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Delete a phone number by ID
        [HttpDelete("DeletePhoneNumber/{id}")]
        public async Task<ActionResult<ApiResponse<string>>> Delete(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _phoneNumberService.DeletePhoneNumberAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Get a specific phone number by ID
        [HttpGet("GetPhoneNumberByid/{id}")]
        public async Task<ActionResult<ApiResponse<PhoneNumberDto>>> GetById(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _phoneNumberService.GetPhoneNumberByIdAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        /// Get all phone numbers for the current user
        [HttpGet("UserPhoneNumbers")]
        public async Task<ActionResult<ApiResponse<List<PhoneNumberDto>>>> GetUserPhoneNumbers()
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _phoneNumberService.GetAllPhoneNumbersForUserAsync(userId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
