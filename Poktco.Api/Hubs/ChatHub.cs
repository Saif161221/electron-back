using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Services;

namespace Poktco.Api.Hubs
{
    [AllowAnonymous]
    public class ChatHub : Hub
    {
        private readonly IChatbotService _chatbotService;
        private readonly IChatbotHistoryService _historyService;
        private readonly ILogger<ChatHub> _logger;

        private static readonly Dictionary<string, string> _connections = new();
        private static readonly Dictionary<string, bool> _typingUsers = new();

        public ChatHub(
            IChatbotService chatbotService,
            IChatbotHistoryService historyService,
            ILogger<ChatHub> logger)
        {
            _chatbotService = chatbotService;
            _historyService = historyService;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier ?? Context.ConnectionId;
            var sessionId = Context.GetHttpContext()?.Request.Query["sessionId"].FirstOrDefault()
                          ?? Context.ConnectionId;

            _connections[Context.ConnectionId] = userId;

            _logger.LogInformation("Client connected: {ConnectionId}, User: {UserId}", Context.ConnectionId, userId);

            var convResult = await _historyService.CreateConversationAsync(
                userId, sessionId, "User", null);

            if (convResult.Data != null)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
                await Clients.Caller.SendAsync("ConversationCreated", convResult.Data);
            }

            var unreadCount = await _historyService.GetUnreadCountAsync();
            if (unreadCount.Data > 0)
                await Clients.Group("admins").SendAsync("UnreadCountUpdate", unreadCount.Data);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _connections.Remove(Context.ConnectionId);
            _typingUsers.Remove(Context.ConnectionId);

            _logger.LogInformation("Client disconnected: {ConnectionId}", Context.ConnectionId);

            await Clients.Group("admins").SendAsync("UserDisconnected", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string message, string? conversationId = null)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            var userId = Context.UserIdentifier ?? Context.ConnectionId;
            var sessionId = Context.GetHttpContext()?.Request.Query["sessionId"].FirstOrDefault()
                          ?? Context.ConnectionId;

            var request = new ChatbotRequestDto
            {
                Message = message,
                SessionId = sessionId,
                ConversationId = conversationId
            };

            var result = await _chatbotService.ProcessMessageAsync(request, userId);

            if (result.Data != null)
            {
                await Clients.Caller.SendAsync("ReceiveBotMessage", result.Data);

                if (result.Data.ShouldHandover)
                {
                    await Clients.Group("admins").SendAsync("NewHandoverRequest", new
                    {
                        UserId = userId,
                        Message = message,
                        ConnectionId = Context.ConnectionId
                    });
                }
            }
        }

        public async Task Typing(bool isTyping)
        {
            var userId = Context.UserIdentifier ?? Context.ConnectionId;

            if (isTyping)
                _typingUsers[Context.ConnectionId] = true;
            else
                _typingUsers.Remove(Context.ConnectionId);

            await Clients.Others.SendAsync("UserTyping", userId, isTyping);
        }

        public async Task MarkAsRead(int conversationId)
        {
            await _historyService.MarkConversationReadAsync(conversationId);
            await Clients.Group("admins").SendAsync("ConversationRead", conversationId);
        }

        [Authorize(Roles = "Admin")]
        public async Task JoinAdminGroup()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "admins");
            _logger.LogInformation("Admin joined: {ConnectionId}", Context.ConnectionId);

            var conversations = await _historyService.GetActiveConversationsAsync();
            await Clients.Caller.SendAsync("ActiveConversations", conversations.Data);
        }

        [Authorize(Roles = "Admin")]
        public async Task AdminSendMessage(int conversationId, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            await _historyService.SaveMessageAsync(conversationId, message, "admin", "ar");

            var messages = await _historyService.GetConversationMessagesAsync(conversationId);
            var conversation = await _historyService.GetConversationAsync(conversationId);

            if (conversation.Data != null && !string.IsNullOrEmpty(conversation.Data.UserId))
            {
                await Clients.Group($"user_{conversation.Data.UserId}")
                    .SendAsync("AdminMessage", conversationId, message);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task AdminCloseConversation(int conversationId)
        {
            await _historyService.CloseConversationAsync(conversationId);

            var conversation = await _historyService.GetConversationAsync(conversationId);
            if (conversation.Data != null && !string.IsNullOrEmpty(conversation.Data.UserId))
            {
                await Clients.Group($"user_{conversation.Data.UserId}")
                    .SendAsync("ConversationClosed", conversationId);
            }
        }
    }
}
