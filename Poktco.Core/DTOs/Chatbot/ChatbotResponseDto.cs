using Poktco.Core.DTOs.Product;
using Poktco.Core.DTOs.Brands;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.Enums;

namespace Poktco.Core.DTOs.Chatbot
{
    public class ChatbotResponseDto
    {
        public int? ConversationId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Language { get; set; } = "ar";
        public ChatIntentType IntentType { get; set; } = ChatIntentType.Unknown;
        public List<ChatbotProductDto>? Products { get; set; }
        public List<ChatbotCategoryDto>? Categories { get; set; }
        public List<ChatbotBrandDto>? Brands { get; set; }
        public ChatbotOrderDto? OrderInfo { get; set; }
        public ChatbotStoreInfoDto? StoreInfo { get; set; }
        public List<ChatbotQuickReplyDto>? QuickReplies { get; set; }
        public bool ShouldHandover { get; set; } = false;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class ChatbotProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Slug { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Rating { get; set; }
        public int StockQuantity { get; set; }
        public string? CategoryName { get; set; }
        public string? BrandName { get; set; }
        public int SoldCount { get; set; }
    }

    public class ChatbotCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }

    public class ChatbotBrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }

    public class ChatbotOrderDto
    {
        public int OrderId { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public int ItemCount { get; set; }
    }

    public class ChatbotStoreInfoDto
    {
        public string? WorkingHours { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? WhatsApp { get; set; }
        public string? Facebook { get; set; }
        public string? Instagram { get; set; }
        public string? TikTok { get; set; }
        public string? ShippingPolicy { get; set; }
        public string? ReturnPolicy { get; set; }
    }

    public class ChatbotQuickReplyDto
    {
        public string Text { get; set; } = string.Empty;
        public string? Intent { get; set; }
    }
}
