using AutoMapper;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Models.Entites;

namespace Poktco.Api.Helpers
{
    public class ChatbotMappingProfile : Profile
    {
        public ChatbotMappingProfile()
        {
            CreateMap<ChatConversation, ConversationDto>();
            CreateMap<ChatMessage, ChatMessageDto>();
        }
    }
}
