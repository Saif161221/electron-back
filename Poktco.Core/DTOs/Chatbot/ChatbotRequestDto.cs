namespace Poktco.Core.DTOs.Chatbot
{
    public class ChatbotRequestDto
    {
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
        public string? ConversationId { get; set; }
    }
}
