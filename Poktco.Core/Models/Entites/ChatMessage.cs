using Poktco.Core.Models.Identity;

namespace Poktco.Core.Models.Entites
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public ChatConversation Conversation { get; set; } = null!;
        public string Content { get; set; } = string.Empty;
        public string Sender { get; set; } = "user";
        public string Language { get; set; } = "ar";
        public string? IntentType { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
