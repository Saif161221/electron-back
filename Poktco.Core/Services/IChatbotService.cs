using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;

namespace Poktco.Core.Services
{
    public interface IChatbotService
    {
        Task<ApiResponse<ChatbotResponseDto>> ProcessMessageAsync(ChatbotRequestDto request, string? userId = null);
        Task<ApiResponse<List<ChatbotProductDto>>> SearchProductsAsync(string query, decimal? maxPrice = null, decimal? minPrice = null);
        Task<ApiResponse<List<ChatbotCategoryDto>>> GetCategoriesAsync();
        Task<ApiResponse<List<ChatbotBrandDto>>> GetBrandsAsync();
        Task<ApiResponse<ChatbotStoreInfoDto>> GetStoreInfoAsync();
        Task<ApiResponse<ChatbotOrderDto>> GetOrderStatusAsync(int orderId, string userId);
        Task<ApiResponse<ChatbotResponseDto>> GetRecommendationsAsync(string? userId = null);
    }
}
