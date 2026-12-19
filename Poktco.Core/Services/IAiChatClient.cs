using Poktco.Core.DTOs.Chatbot;

namespace Poktco.Core.Services
{
    public interface IAiChatClient
    {
        Task<string?> GenerateAsync(
            string systemPrompt,
            string userPrompt,
            AiSettings settings,
            CancellationToken cancellationToken = default);
    }
}
