using Poktco.Core.Models.Identity;

namespace Poktco.Core.Models.Entites
{
    public class ChatConversation
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public AppUser? User { get; set; }
        public string? SessionId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsHandoverToAdmin { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastMessageAt { get; set; }
        public int MessageCount { get; set; } = 0;

        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }
}
