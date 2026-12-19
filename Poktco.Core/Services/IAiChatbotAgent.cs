using Poktco.Core.DTOs.Chatbot;

namespace Poktco.Core.Services
{
    public interface IAiChatbotAgent
    {
        Task<ChatbotResponseDto?> ReplyAsync(
            string message,
            string language,
            string? userId = null,
            CancellationToken cancellationToken = default);
    }
}
