using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Services;

namespace Poktco.Api.Controllers
{
    [AllowAnonymous]
    public class ChatbotController : ApiBaseController
    {
        private readonly IChatbotService _chatbotService;
        private readonly IChatbotHistoryService _historyService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(
            IChatbotService chatbotService,
            IChatbotHistoryService historyService,
            ILogger<ChatbotController> logger)
        {
            _chatbotService = chatbotService;
            _historyService = historyService;
            _logger = logger;
        }

        private string? GetUserId()
        {
            return User.FindFirst("_id")?.Value;
        }

        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] ChatbotRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
                return BadRequest(new ApiResponse<string>(400, "الرسالة مطلوبة"));

            var userId = GetUserId();
            var result = await _chatbotService.ProcessMessageAsync(request, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("SearchProducts")]
        public async Task<IActionResult> SearchProducts(
            [FromQuery] string query,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice)
        {
            var result = await _chatbotService.SearchProductsAsync(query, maxPrice, minPrice);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetCategories")]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _chatbotService.GetCategoriesAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetBrands")]
        public async Task<IActionResult> GetBrands()
        {
            var result = await _chatbotService.GetBrandsAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetStoreInfo")]
        public async Task<IActionResult> GetStoreInfo()
        {
            var result = await _chatbotService.GetStoreInfoAsync();
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpGet("GetOrderStatus/{orderId}")]
        public async Task<IActionResult> GetOrderStatus(int orderId)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _chatbotService.GetOrderStatusAsync(orderId, userId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("GetRecommendations")]
        public async Task<IActionResult> GetRecommendations()
        {
            var userId = GetUserId();
            var result = await _chatbotService.GetRecommendationsAsync(userId);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpGet("GetConversations")]
        public async Task<IActionResult> GetConversations([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var userId = GetUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new ApiResponse<string>(401, "User not authenticated"));

            var result = await _historyService.GetUserConversationsAsync(userId, page, pageSize);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize]
        [HttpGet("GetConversationMessages/{conversationId}")]
        public async Task<IActionResult> GetConversationMessages(int conversationId)
        {
            var result = await _historyService.GetConversationMessagesAsync(conversationId);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Admin/GetActiveConversations")]
        public async Task<IActionResult> GetActiveConversations([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _historyService.GetActiveConversationsAsync(page, pageSize);
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Admin/GetUnreadCount")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var result = await _historyService.GetUnreadCountAsync();
            return StatusCode(result.StatusCode, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("Admin/CloseConversation/{conversationId}")]
        public async Task<IActionResult> CloseConversation(int conversationId)
        {
            var result = await _historyService.CloseConversationAsync(conversationId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
