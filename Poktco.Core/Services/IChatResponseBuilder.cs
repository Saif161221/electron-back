using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Enums;

namespace Poktco.Core.Services
{
    public interface IChatResponseBuilder
    {
        Task<ApiResponse<ChatbotResponseDto>> BuildResponseAsync(
            ChatIntentType intent,
            Dictionary<string, string> entities,
            string language,
            int? conversationId = null,
            string? userId = null);

        List<ChatbotQuickReplyDto> GetQuickReplies(string language, ChatIntentType? currentIntent = null);
    }
}
