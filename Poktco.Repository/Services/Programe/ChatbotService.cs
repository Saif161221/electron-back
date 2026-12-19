using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Enums;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;

namespace Poktco.Repository.Services.Programe
{
    public class ChatbotService : IChatbotService
    {
        private readonly IChatIntentDetector _intentDetector;
        private readonly IChatResponseBuilder _responseBuilder;
        private readonly IChatbotHistoryService _historyService;
        private readonly IAiChatbotAgent _aiAgent;
        private readonly StoreContext _context;
        private readonly ILogger<ChatbotService> _logger;

        public ChatbotService(
            IChatIntentDetector intentDetector,
            IChatResponseBuilder responseBuilder,
            IChatbotHistoryService historyService,
            IAiChatbotAgent aiAgent,
            StoreContext context,
            ILogger<ChatbotService> logger)
        {
            _intentDetector = intentDetector;
            _responseBuilder = responseBuilder;
            _historyService = historyService;
            _aiAgent = aiAgent;
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<ChatbotResponseDto>> ProcessMessageAsync(
            ChatbotRequestDto request, string? userId = null)
        {
            try
            {
                var (intent, language, entities) = _intentDetector.DetectIntent(request.Message);

                int conversationId;
                if (!string.IsNullOrEmpty(request.ConversationId) && int.TryParse(request.ConversationId, out var existingId))
                {
                    conversationId = existingId;
                }
                else
                {
                    var sessionId = request.SessionId ?? Guid.NewGuid().ToString("N");

                    string? userName = null;
                    string? userEmail = null;
                    if (!string.IsNullOrEmpty(userId))
                    {
                        var user = await _context.Users.FindAsync(userId);
                        userName = user != null ? $"{user.FirstName} {user.LastName}" : null;
                        userEmail = user?.Email;
                    }

                    var convResult = await _historyService.CreateConversationAsync(
                        userId, sessionId, userName, userEmail);

                    if (convResult.Data == null)
                        return new ApiResponse<ChatbotResponseDto>(500, "فشل إنشاء المحادثة");

                    conversationId = convResult.Data.Id;
                }

                await _historyService.SaveMessageAsync(
                    conversationId, request.Message, "user", language, intent.ToString());

                try
                {
                    var aiResponse = await _aiAgent.ReplyAsync(request.Message, language, userId);
                    if (aiResponse != null)
                    {
                        aiResponse.ConversationId = conversationId;
                        await _historyService.SaveMessageAsync(
                            conversationId, aiResponse.Message, "bot", language, aiResponse.IntentType.ToString());

                        if (aiResponse.ShouldHandover || aiResponse.IntentType == ChatIntentType.HandoverToAdmin)
                        {
                            await _historyService.HandoverToAdminAsync(conversationId);
                        }

                        return new ApiResponse<ChatbotResponseDto>(200, "تم إرسال الرسالة", aiResponse);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "AI agent failed, falling back to the rule-based chatbot");
                }

                var response = await _responseBuilder.BuildResponseAsync(
                    intent, entities, language, conversationId, userId);

                if (response.Data != null)
                {
                    response.Data.ConversationId = conversationId;
                    var botMessage = response.Data.Message;
                    await _historyService.SaveMessageAsync(
                        conversationId, botMessage, "bot", language, intent.ToString());
                }

                if (intent == ChatIntentType.HandoverToAdmin)
                {
                    await _historyService.HandoverToAdminAsync(conversationId);
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chatbot message");
                return new ApiResponse<ChatbotResponseDto>(500, "حدث خطأ أثناء معالجة الرسالة", new ChatbotResponseDto
                {
                    Message = "عذراً، حدث خطأ تقني. الرجاء المحاولة لاحقاً.",
                    Language = "ar",
                    IntentType = ChatIntentType.Unknown
                });
            }
        }

        public async Task<ApiResponse<List<ChatbotProductDto>>> SearchProductsAsync(
            string query, decimal? maxPrice = null, decimal? minPrice = null)
        {
            try
            {
                var q = _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Discount)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Where(p => p.IsActive)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(query))
                {
                    var searchTerm = query.ToLower();
                    q = q.Where(p => p.Name.ToLower().Contains(searchTerm) ||
                                    (p.Description != null && p.Description.ToLower().Contains(searchTerm)));
                }

                if (minPrice.HasValue)
                    q = q.Where(p => p.Price >= minPrice.Value);
                if (maxPrice.HasValue)
                    q = q.Where(p => p.Price <= maxPrice.Value);

                var products = await q.Take(10).ToListAsync();

                var result = products.Select(p => new ChatbotProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Price = p.Price,
                    DiscountedPrice = GetDiscountedPrice(p),
                    ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                    Rating = p.MainRating,
                    StockQuantity = p.StockQuantity,
                    CategoryName = p.Category?.Name,
                    BrandName = p.Brand?.Name,
                    SoldCount = p.FakeSoldCount
                }).ToList();

                return new ApiResponse<List<ChatbotProductDto>>(200, "تم جلب المنتجات", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                return new ApiResponse<List<ChatbotProductDto>>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<List<ChatbotCategoryDto>>> GetCategoriesAsync()
        {
            try
            {
                var categories = await _context.Categories
                    .Select(c => new ChatbotCategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        ProductCount = c.Products.Count(p => p.IsActive)
                    })
                    .OrderByDescending(c => c.ProductCount)
                    .ToListAsync();

                return new ApiResponse<List<ChatbotCategoryDto>>(200, "تم جلب التصنيفات", categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return new ApiResponse<List<ChatbotCategoryDto>>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<List<ChatbotBrandDto>>> GetBrandsAsync()
        {
            try
            {
                var brands = await _context.Brands
                    .Select(b => new ChatbotBrandDto
                    {
                        Id = b.Id,
                        Name = b.Name,
                        ProductCount = b.Products.Count(p => p.IsActive)
                    })
                    .OrderByDescending(b => b.ProductCount)
                    .ToListAsync();

                return new ApiResponse<List<ChatbotBrandDto>>(200, "تم جلب الماركات", brands);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting brands");
                return new ApiResponse<List<ChatbotBrandDto>>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<ChatbotStoreInfoDto>> GetStoreInfoAsync()
        {
            try
            {
                var footer = await _context.Footers.FirstOrDefaultAsync();

                var info = new ChatbotStoreInfoDto
                {
                    WorkingHours = "الأحد-الخميس 9ص-10م | الجمعة 2م-10م | السبت 9ص-10م",
                    Address = footer?.Address ?? "المملكة العربية السعودية",
                    Phone = footer?.PhoneNumber ?? "0599999999",
                    Email = footer?.Email ?? "info@poktco.com",
                    WhatsApp = "0599999999",
                    Facebook = footer?.FacebookLink,
                    Instagram = footer?.InstagramLink,
                    TikTok = footer?.TikTokLink,
                    ShippingPolicy = "التوصيل لجميع مناطق المملكة خلال 3-7 أيام عمل. الشحن مجاني للطلبات فوق 200 ريال.",
                    ReturnPolicy = "يمكن استرجاع المنتجات خلال 14 يوم من الاستلام بشرط أن تكون بحالتها الأصلية."
                };

                return new ApiResponse<ChatbotStoreInfoDto>(200, "تم جلب معلومات المتجر", info);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting store info");
                return new ApiResponse<ChatbotStoreInfoDto>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<ChatbotOrderDto>> GetOrderStatusAsync(int orderId, string userId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Items)
                    .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

                if (order == null)
                    return new ApiResponse<ChatbotOrderDto>(404, "الطلب غير موجود");

                var dto = new ChatbotOrderDto
                {
                    OrderId = order.Id,
                    Status = order.Status.ToString(),
                    TotalAmount = order.FinalPrice,
                    OrderDate = order.OrderDate,
                    ItemCount = order.Items.Count
                };

                return new ApiResponse<ChatbotOrderDto>(200, "تم جلب حالة الطلب", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting order status");
                return new ApiResponse<ChatbotOrderDto>(500, "حدث خطأ");
            }
        }

        public async Task<ApiResponse<ChatbotResponseDto>> GetRecommendationsAsync(string? userId = null)
        {
            return await _responseBuilder.BuildResponseAsync(
                ChatIntentType.Recommendation,
                new Dictionary<string, string>(),
                "ar",
                userId: userId);
        }

        private static decimal? GetDiscountedPrice(Core.Models.Entites.Product product)
        {
            if (product.Discount != null && product.Discount.IsActive &&
                product.Discount.StartDate <= DateTime.UtcNow && product.Discount.EndDate >= DateTime.UtcNow)
            {
                return product.Discount.DiscountType == DiscountType.Percentage
                    ? product.Price - (product.Price * product.Discount.Value / 100)
                    : product.Price - product.Discount.Value;
            }
            return null;
        }
    }
}
