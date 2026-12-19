using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;

namespace Poktco.Core.Services
{
    public interface IChatbotHistoryService
    {
        Task<ApiResponse<ConversationDto>> CreateConversationAsync(string? userId, string? sessionId, string? userName = null, string? userEmail = null);
        Task<ApiResponse<ConversationDto>> GetConversationAsync(int conversationId);
        Task<ApiResponse<List<ConversationDto>>> GetUserConversationsAsync(string userId, int page = 1, int pageSize = 10);
        Task<ApiResponse<List<ConversationDto>>> GetActiveConversationsAsync(int page = 1, int pageSize = 20);
        Task<ApiResponse<ChatMessageDto>> SaveMessageAsync(int conversationId, string content, string sender, string language, string? intentType = null);
        Task<ApiResponse<List<ChatMessageDto>>> GetConversationMessagesAsync(int conversationId, int page = 1, int pageSize = 50);
        Task<ApiResponse<bool>> MarkConversationReadAsync(int conversationId);
        Task<ApiResponse<bool>> CloseConversationAsync(int conversationId);
        Task<ApiResponse<bool>> HandoverToAdminAsync(int conversationId);
        Task<ApiResponse<int>> GetUnreadCountAsync();
    }
}
