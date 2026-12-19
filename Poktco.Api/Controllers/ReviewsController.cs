using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Review;
using Poktco.Core.Services;
using System.Security.Claims;

namespace Poktco.Api.Controllers
{
    [Authorize]
    public class ReviewsController : ApiBaseController
    {
        private readonly IReviewService _reviewService;
        private readonly ILogger<ReviewsController> _logger;

        public ReviewsController(IReviewService reviewService, ILogger<ReviewsController> logger)
        {
            _reviewService = reviewService;
            _logger = logger;
        }

        // Helper: Get current user id from JWT
        private string? GetUserId()
        {
            //return User.FindFirstValue(ClaimTypes.NameIdentifier);
            return User.FindFirst("_id")?.Value;
        }

        // Create a new review
        [HttpPost("CreateReview")]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _reviewService.CreateReviewAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        // Update a review
        [HttpPut("UpdateReview")]
        public async Task<IActionResult> UpdateReview([FromBody] UpdateReviewDto dto)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _reviewService.UpdateReviewAsync(dto, userId);
            return StatusCode(result.StatusCode, result);
        }

        // Delete a review
        [HttpDelete("DeleteReview/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _reviewService.DeleteReviewAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        // Get all reviews for a specific product
        [HttpGet("GetAllProductReviews/{productId}")]
        public async Task<IActionResult> GetAllProductReviews([FromRoute] int productId, [FromQuery] QueryOptions options)
        {
            var result = await _reviewService.GetAllProductReviewsAsync(options, productId);
            return StatusCode(result.StatusCode, result);
        }

        // Get one review by ID
        [HttpGet("GetReviewById/{id}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _reviewService.GetReviewByIdAsync(id, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetUserReviews")]
        public async Task<IActionResult> GetUserReviews([FromQuery] QueryOptions options)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated."));

            var result = await _reviewService.GetUserReviewsAsync(userId, options);
            return StatusCode(result.StatusCode, result);
        }
    }
}
