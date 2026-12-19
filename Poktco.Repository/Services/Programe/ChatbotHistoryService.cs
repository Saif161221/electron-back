using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;

namespace Poktco.Repository.Services.Programe
{
    public class ChatbotHistoryService : IChatbotHistoryService
    {
        private readonly StoreContext _context;
        private readonly ILogger<ChatbotHistoryService> _logger;

        public ChatbotHistoryService(StoreContext context, ILogger<ChatbotHistoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<ConversationDto>> CreateConversationAsync(
            string? userId, string? sessionId, string? userName = null, string? userEmail = null)
        {
            try
            {
                var conversation = new ChatConversation
                {
                    UserId = userId,
                    SessionId = sessionId ?? Guid.NewGuid().ToString("N"),
                    UserName = userName,
                    UserEmail = userEmail,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Add(conversation);
                await _context.SaveChangesAsync();

                var dto = MapToDto(conversation);
                return new ApiResponse<ConversationDto>(200, "تم إنشاء المحادثة", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating conversation");
                return new ApiResponse<ConversationDto>(500, "حدث خطأ أثناء إنشاء المحادثة");
            }
        }

        public async Task<ApiResponse<ConversationDto>> GetConversationAsync(int conversationId)
        {
            try
            {
                var conversation = await _context.ChatConversations
                    .Include(c => c.Messages.OrderBy(m => m.CreatedAt))
                    .FirstOrDefaultAsync(c => c.Id == conversationId);

                if (conversation == null)
                    return new ApiResponse<ConversationDto>(404, "المحادثة غير موجودة");

                var dto = MapToDto(conversation);
                dto.Messages = conversation.Messages.Select(MapToMessageDto).ToList();

                return new ApiResponse<ConversationDto>(200, "تم جلب المحادثة", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conversation {Id}", conversationId);
                return new ApiResponse<ConversationDto>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<List<ConversationDto>>> GetUserConversationsAsync(
            string userId, int page = 1, int pageSize = 10)
        {
            try
            {
                var query = _context.ChatConversations
                    .Where(c => c.UserId == userId)
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt);

                var total = await query.CountAsync();
                var conversations = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var dtos = conversations.Select(MapToDto).ToList();
                return new ApiResponse<List<ConversationDto>>(200, "تم جلب المحادثات", dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user conversations");
                return new ApiResponse<List<ConversationDto>>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<List<ConversationDto>>> GetActiveConversationsAsync(
            int page = 1, int pageSize = 20)
        {
            try
            {
                var query = _context.ChatConversations
                    .Where(c => c.IsActive)
                    .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt);

                var conversations = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var dtos = conversations.Select(MapToDto).ToList();
                return new ApiResponse<List<ConversationDto>>(200, "تم جلب المحادثات النشطة", dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active conversations");
                return new ApiResponse<List<ConversationDto>>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<ChatMessageDto>> SaveMessageAsync(
            int conversationId, string content, string sender, string language, string? intentType = null)
        {
            try
            {
                var conversation = await _context.ChatConversations.FindAsync(conversationId);
                if (conversation == null)
                    return new ApiResponse<ChatMessageDto>(404, "المحادثة غير موجودة");

                var message = new ChatMessage
                {
                    ConversationId = conversationId,
                    Content = content,
                    Sender = sender,
                    Language = language,
                    IntentType = intentType,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Add(message);

                conversation.LastMessageAt = DateTime.UtcNow;
                conversation.MessageCount++;

                await _context.SaveChangesAsync();

                var dto = MapToMessageDto(message);
                return new ApiResponse<ChatMessageDto>(200, "تم حفظ الرسالة", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving message");
                return new ApiResponse<ChatMessageDto>(500, "حدث خطأ أثناء حفظ الرسالة");
            }
        }

        public async Task<ApiResponse<List<ChatMessageDto>>> GetConversationMessagesAsync(
            int conversationId, int page = 1, int pageSize = 50)
        {
            try
            {
                var messages = await _context.ChatMessages
                    .Where(m => m.ConversationId == conversationId)
                    .OrderByDescending(m => m.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .OrderBy(m => m.CreatedAt)
                    .ToListAsync();

                var dtos = messages.Select(MapToMessageDto).ToList();
                return new ApiResponse<List<ChatMessageDto>>(200, "تم جلب الرسائل", dtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting messages");
                return new ApiResponse<List<ChatMessageDto>>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<bool>> MarkConversationReadAsync(int conversationId)
        {
            try
            {
                var messages = await _context.ChatMessages
                    .Where(m => m.ConversationId == conversationId && !m.IsRead && m.Sender != "system")
                    .ToListAsync();

                foreach (var msg in messages)
                    msg.IsRead = true;

                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(200, "تم تحديث الحالة", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking conversation read");
                return new ApiResponse<bool>(500, "حدث خطأ", false);
            }
        }

        public async Task<ApiResponse<bool>> CloseConversationAsync(int conversationId)
        {
            try
            {
                var conversation = await _context.ChatConversations.FindAsync(conversationId);
                if (conversation == null)
                    return new ApiResponse<bool>(404, "المحادثة غير موجودة");

                conversation.IsActive = false;
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم إغلاق المحادثة", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error closing conversation");
                return new ApiResponse<bool>(500, "حدث خطأ", false);
            }
        }

        public async Task<ApiResponse<bool>> HandoverToAdminAsync(int conversationId)
        {
            try
            {
                var conversation = await _context.ChatConversations.FindAsync(conversationId);
                if (conversation == null)
                    return new ApiResponse<bool>(404, "المحادثة غير موجودة");

                conversation.IsHandoverToAdmin = true;
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم تحويل المحادثة للمسؤول", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handing over conversation");
                return new ApiResponse<bool>(500, "حدث خطأ", false);
            }
        }

        public async Task<ApiResponse<int>> GetUnreadCountAsync()
        {
            try
            {
                var count = await _context.ChatMessages
                    .CountAsync(m => !m.IsRead && m.Sender == "user");
                return new ApiResponse<int>(200, "تم جلب عدد الرسائل غير المقروءة", count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unread count");
                return new ApiResponse<int>(500, "حدث خطأ", 0);
            }
        }

        private static ConversationDto MapToDto(ChatConversation c) => new()
        {
            Id = c.Id,
            UserId = c.UserId,
            UserName = c.UserName,
            SessionId = c.SessionId,
            IsActive = c.IsActive,
            IsHandoverToAdmin = c.IsHandoverToAdmin,
            MessageCount = c.MessageCount,
            CreatedAt = c.CreatedAt,
            LastMessageAt = c.LastMessageAt
        };

        private static ChatMessageDto MapToMessageDto(ChatMessage m) => new()
        {
            Id = m.Id,
            ConversationId = m.ConversationId,
            Content = m.Content,
            Sender = m.Sender,
            Language = m.Language,
            IntentType = m.IntentType,
            IsRead = m.IsRead,
            CreatedAt = m.CreatedAt
        };
    }
}
