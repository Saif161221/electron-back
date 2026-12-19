using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Enums;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;

namespace Poktco.Api.Services
{
    public class AiShoppingAgent : IAiChatbotAgent
    {
        private const int MaxCatalogProducts = 120;
        private const int MaxUserOrders = 5;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly IAiSettingsService _settingsService;
        private readonly IAiChatClient _chatClient;
        private readonly StoreContext _context;
        private readonly ILogger<AiShoppingAgent> _logger;

        public AiShoppingAgent(
            IAiSettingsService settingsService,
            IAiChatClient chatClient,
            StoreContext context,
            ILogger<AiShoppingAgent> logger)
        {
            _settingsService = settingsService;
            _chatClient = chatClient;
            _context = context;
            _logger = logger;
        }

        public async Task<ChatbotResponseDto?> ReplyAsync(
            string message,
            string language,
            string? userId = null,
            CancellationToken cancellationToken = default)
        {
            var settings = await _settingsService.GetRawAsync(cancellationToken);
            if (!settings.IsUsable)
                return null;

            var lang = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "ar";
            var cleanMessage = Truncate((message ?? string.Empty).Trim(), 2000);
            if (cleanMessage.Length == 0)
                return null;

            var catalog = await LoadCatalogAsync(userId, cancellationToken);
            var prompt = BuildUserPrompt(cleanMessage, lang, catalog);
            var systemPrompt = BuildSystemPrompt(lang, settings.SystemPrompt);

            var raw = await _chatClient.GenerateAsync(systemPrompt, prompt, settings, cancellationToken);
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            var result = ParseResponse(raw, lang, out var productIds);
            result.Products = ResolveProducts(productIds, catalog.Products);
            return result;
        }

        private async Task<CatalogContext> LoadCatalogAsync(string? userId, CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;

            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Images)
                .Include(p => p.Discount)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.FakeSoldCount)
                .Take(MaxCatalogProducts)
                .ToListAsync(cancellationToken);

            var categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    ProductCount = c.Products.Count(p => p.IsActive)
                })
                .OrderByDescending(c => c.ProductCount)
                .Take(40)
                .ToListAsync(cancellationToken);

            var brands = await _context.Brands
                .AsNoTracking()
                .Select(b => new
                {
                    b.Id,
                    b.Name,
                    ProductCount = b.Products.Count(p => p.IsActive)
                })
                .OrderByDescending(b => b.ProductCount)
                .Take(40)
                .ToListAsync(cancellationToken);

            var footer = await _context.Footers
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            List<OrderSummary> orders = new();
            if (!string.IsNullOrWhiteSpace(userId))
            {
                orders = await _context.Orders
                    .AsNoTracking()
                    .Include(o => o.Items)
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .Take(MaxUserOrders)
                    .Select(o => new OrderSummary
                    {
                        Id = o.Id,
                        Status = o.Status.ToString(),
                        FinalPrice = o.FinalPrice,
                        OrderDate = o.OrderDate,
                        Items = o.Items.Select(i => i.ProductNameSnapshot).Take(5).ToList()
                    })
                    .ToListAsync(cancellationToken);
            }

            var productItems = products.Select(p => new CatalogProduct
            {
                Id = p.Id,
                Name = p.Name ?? string.Empty,
                Slug = p.Slug,
                Description = Truncate(p.Description ?? string.Empty, 240),
                Price = p.Price,
                EffectivePrice = GetEffectivePrice(p, now),
                DiscountPercent = GetDiscountPercent(p, now),
                DiscountEndsAt = GetDiscountEndsAt(p, now),
                Rating = p.MainRating,
                Stock = p.StockQuantity,
                Sold = p.FakeSoldCount,
                Category = p.Category?.Name,
                Brand = p.Brand?.Name,
                ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink,
                Dto = new ChatbotProductDto
                {
                    Id = p.Id,
                    Name = p.Name ?? string.Empty,
                    Slug = p.Slug,
                    Price = p.Price,
                    DiscountedPrice = GetEffectivePrice(p, now),
                    ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                    Rating = p.MainRating,
                    StockQuantity = p.StockQuantity,
                    CategoryName = p.Category?.Name,
                    BrandName = p.Brand?.Name,
                    SoldCount = p.FakeSoldCount
                }
            }).ToList();

            var storeInfo = new
            {
                name = "متجر الكترون",
                currency = "SAR",
                address = footer?.Address ?? "المملكة العربية السعودية",
                phone = footer?.PhoneNumber ?? "0599999999",
                email = footer?.Email ?? "info@poktco.com",
                whatsapp = footer?.PhoneNumber ?? "0599999999",
                facebook = footer?.FacebookLink,
                instagram = footer?.InstagramLink,
                tiktok = footer?.TikTokLink,
                workingHours = "الأحد-الخميس 9ص-10م | الجمعة 2م-10م | السبت 9ص-10م",
                shipping = "التوصيل لجميع مناطق المملكة خلال 3-7 أيام عمل. الشحن مجاني للطلبات فوق 200 ريال.",
                returns = "يمكن استرجاع المنتجات خلال 14 يوم من الاستلام بشرط أن تكون بحالتها الأصلية.",
                coupons = "يُدخال كود الخصم في صفحة الدفع قبل تأكيد الطلب عند توفره.",
                warranty = "مدة الضمان تعتمد على المنتج. راجع صفحة المنتج للتفاصيل أو تواصل معنا.",
                orderCancellation = "يمكن طلب تعديل أو إلغاء الطلب قبل الشحن عبر خدمة العملاء.",
                invoice = "الفاتورة متاحة في تفاصيل الطلب داخل الحساب.",
                giftWrapping = "لا تتوفر معلومات مؤكدة عن تغليف الهدايا. تواصل معنا للاستفسار.",
                bulkOrders = "للشراء بالجملة أو بكميات كبيرة تواصل معنا.",
                technicalSupport = "للتركيب أو الصيانة أو أي عطل تواصل مع الدعم الفني."
            };

            return new CatalogContext
            {
                Products = productItems,
                Categories = categories.Select(c => new CategoryItem
                {
                    Id = c.Id,
                    Name = c.Name ?? string.Empty,
                    ProductCount = c.ProductCount
                }).ToList(),
                Brands = brands.Select(b => new BrandItem
                {
                    Id = b.Id,
                    Name = b.Name ?? string.Empty,
                    ProductCount = b.ProductCount
                }).ToList(),
                Orders = orders,
                StoreInfoJson = JsonSerializer.Serialize(storeInfo)
            };
        }

        private static string BuildSystemPrompt(string language, string? customPrompt)
        {
            var languageName = language == "ar" ? "Arabic" : "English";

            var prompt = new StringBuilder();
            prompt.AppendLine("You are the official AI shopping assistant for an electronics e-commerce store.");
            prompt.AppendLine($"Always answer in {languageName}, using the same style and dialect as the customer.");
            prompt.AppendLine("Use ONLY the store data provided in the user message. Never invent products, prices, brands, categories, policies, links, or orders.");
            prompt.AppendLine("Be concise, friendly, and helpful. Prefer short paragraphs and simple bullets when useful.");
            prompt.AppendLine("For product questions, mention the product name, price, and one useful detail. Recommend at most 4 products.");
            prompt.AppendLine("For price-range questions, compare using the provided effective prices and filter out products outside the requested range.");
            prompt.AppendLine("Answer every common shopping question, including product details and specs, categories, brands, best sellers, new arrivals, stock, comparisons, cart and favorites, recommendations, order status, order cancellation, invoices, shipping cost and time, returns and refunds, payment methods, coupons, warranty, gift wrapping, bulk orders, installation or technical support, store hours, contact details, location, social media, and requests to speak to a human.");
            prompt.AppendLine("For discount questions such as \"هل فيه منتجات عليها خصم؟\", use the activeDeals list only. Mention up to 4 discounted products with the old price, new price, discount percentage, and end date when available.");
            prompt.AppendLine("If there are no active deals, say there are no current discounts and offer the closest alternatives from the catalog.");
            prompt.AppendLine("For coupon, warranty, cancellation, invoice, gift, bulk, and technical-support questions, use the policy fields in store data and never promise anything that is not written there.");
            prompt.AppendLine("If the customer asks for something not in the catalog, say you could not find it and suggest the closest available alternatives.");
            prompt.AppendLine("If the customer is angry, asks for a human, or the request cannot be answered from the data, set handover to true.");
            prompt.AppendLine("Return ONE strict JSON object and nothing else. No markdown, no code fences, no explanation outside JSON.");
            prompt.AppendLine("JSON shape:");
            prompt.AppendLine("{\"message\":\"answer text\",\"productIds\":[1,2],\"quickReplies\":[\"short reply\"],\"handover\":false,\"intent\":\"DiscountQuery\"}");
            prompt.AppendLine("productIds must be integers that exist in the provided catalog. Use an empty array when no product is relevant.");
            prompt.AppendLine("quickReplies must contain at most 3 short clickable suggestions in the same language.");
            prompt.AppendLine("handover must be a boolean.");
            prompt.AppendLine("intent should be one of: Greeting, ProductSearch, ProductDetails, PriceQuery, CategoryQuery, BrandQuery, DiscountQuery, BestSelling, NewArrivals, StockCheck, OrderStatus, ShippingInfo, ReturnPolicy, RefundPolicy, PaymentMethods, StoreHours, StoreContact, StoreLocation, SocialMedia, Recommendation, CartHelp, FavoriteHelp, CompareProducts, CouponInfo, WarrantyInfo, OrderCancellation, InvoiceRequest, GiftOptions, BulkPurchase, TechnicalSupport, HandoverToAdmin, Unknown.");

            if (!string.IsNullOrWhiteSpace(customPrompt))
            {
                prompt.AppendLine("Additional store instructions (lower priority than the rules above):");
                prompt.AppendLine(customPrompt);
            }

            return prompt.ToString();
        }

        private static string BuildUserPrompt(string message, string language, CatalogContext catalog)
        {
            var builder = new StringBuilder();
            builder.AppendLine("STORE DATA (JSON):");
            builder.AppendLine("{");

            builder.Append("\"store\": ");
            builder.AppendLine(catalog.StoreInfoJson);

            builder.AppendLine(",\"categories\": [");
            for (var i = 0; i < catalog.Categories.Count; i++)
            {
                var c = catalog.Categories[i];
                builder.Append(JsonSerializer.Serialize(new { id = c.Id, name = c.Name, products = c.ProductCount }));
                builder.AppendLine(i == catalog.Categories.Count - 1 ? string.Empty : ",");
            }
            builder.AppendLine("]");

            builder.AppendLine(",\"brands\": [");
            for (var i = 0; i < catalog.Brands.Count; i++)
            {
                var b = catalog.Brands[i];
                builder.Append(JsonSerializer.Serialize(new { id = b.Id, name = b.Name, products = b.ProductCount }));
                builder.AppendLine(i == catalog.Brands.Count - 1 ? string.Empty : ",");
            }
            builder.AppendLine("]");

            var productsToSend = catalog.Products.Take(MaxCatalogProducts).ToList();
            builder.AppendLine(",\"products\": [");
            for (var i = 0; i < productsToSend.Count; i++)
            {
                var p = productsToSend[i];
                builder.Append(JsonSerializer.Serialize(new
                {
                    id = p.Id,
                    name = p.Name,
                    slug = p.Slug,
                    description = p.Description,
                    price = p.Price,
                    effectivePrice = p.EffectivePrice,
                    discountPercent = p.DiscountPercent.HasValue ? (decimal?)Math.Round(p.DiscountPercent.Value, 1) : null,
                    discountEndsAt = p.DiscountEndsAt,
                    rating = p.Rating,
                    stock = p.Stock,
                    sold = p.Sold,
                    category = p.Category,
                    brand = p.Brand,
                    image = p.ImageUrl
                }));
                builder.AppendLine(i == productsToSend.Count - 1 ? string.Empty : ",");
            }
            builder.AppendLine("]");

            var deals = catalog.Products
                .Where(p => p.EffectivePrice.HasValue && p.EffectivePrice.Value < p.Price)
                .Take(20)
                .ToList();
            builder.AppendLine(",\"activeDeals\": [");
            for (var i = 0; i < deals.Count; i++)
            {
                var deal = deals[i];
                builder.Append(JsonSerializer.Serialize(new
                {
                    id = deal.Id,
                    name = deal.Name,
                    oldPrice = deal.Price,
                    newPrice = deal.EffectivePrice,
                    discountPercent = deal.DiscountPercent.HasValue ? (decimal?)Math.Round(deal.DiscountPercent.Value, 1) : null,
                    endsAt = deal.DiscountEndsAt
                }));
                builder.AppendLine(i == deals.Count - 1 ? string.Empty : ",");
            }
            builder.AppendLine("]");

            builder.AppendLine(",\"customerOrders\": [");
            for (var i = 0; i < catalog.Orders.Count; i++)
            {
                var o = catalog.Orders[i];
                builder.Append(JsonSerializer.Serialize(new
                {
                    id = o.Id,
                    status = o.Status,
                    finalPrice = o.FinalPrice,
                    date = o.OrderDate.ToString("yyyy-MM-dd"),
                    items = o.Items
                }));
                builder.AppendLine(i == catalog.Orders.Count - 1 ? string.Empty : ",");
            }
            builder.AppendLine("]");
            builder.AppendLine("}");

            builder.AppendLine();
            builder.AppendLine($"CUSTOMER MESSAGE ({language}):");
            builder.AppendLine(message);

            return builder.ToString();
        }

        private ChatbotResponseDto ParseResponse(string raw, string language, out List<int>? productIds)
        {
            productIds = null;

            var result = new ChatbotResponseDto
            {
                Language = language,
                IntentType = ChatIntentType.Unknown,
                QuickReplies = new List<ChatbotQuickReplyDto>()
            };

            var jsonText = ExtractJson(raw);
            if (jsonText == null)
            {
                result.Message = Truncate(raw, 2000);
                return result;
            }

            try
            {
                using var document = JsonDocument.Parse(jsonText);
                var root = document.RootElement;

                if (root.TryGetProperty("message", out var messageElement))
                    result.Message = Truncate(messageElement.GetString() ?? string.Empty, 3000);

                if (string.IsNullOrWhiteSpace(result.Message))
                    result.Message = Truncate(raw, 2000);

                if (root.TryGetProperty("productIds", out var idsElement) && idsElement.ValueKind == JsonValueKind.Array)
                {
                    var ids = new List<int>();
                    foreach (var item in idsElement.EnumerateArray())
                    {
                        if (item.TryGetInt32(out var id) && id > 0 && !ids.Contains(id))
                            ids.Add(id);
                    }
                    productIds = ids;
                }

                if (root.TryGetProperty("quickReplies", out var repliesElement) && repliesElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in repliesElement.EnumerateArray())
                    {
                        var text = item.ValueKind == JsonValueKind.String
                            ? item.GetString()
                            : item.TryGetProperty("text", out var textElement) ? textElement.GetString() : null;

                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            result.QuickReplies.Add(new ChatbotQuickReplyDto
                            {
                                Text = Truncate(text.Trim(), 80),
                                Intent = "ai"
                            });
                        }

                        if (result.QuickReplies.Count >= 3)
                            break;
                    }
                }

                if (root.TryGetProperty("handover", out var handoverElement))
                {
                    var handover = handoverElement.ValueKind == JsonValueKind.True ||
                                   (handoverElement.ValueKind == JsonValueKind.String &&
                                    bool.TryParse(handoverElement.GetString(), out var parsed) && parsed);
                    result.ShouldHandover = handover;
                }

                if (root.TryGetProperty("intent", out var intentElement))
                    result.IntentType = ParseIntent(intentElement.GetString());

                if (result.ShouldHandover)
                    result.IntentType = ChatIntentType.HandoverToAdmin;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Could not parse AI response as JSON. Falling back to plain text.");
                result.Message = Truncate(raw, 2000);
            }

            return result;
        }

        private static List<ChatbotProductDto> ResolveProducts(List<int>? ids, List<CatalogProduct> catalog)
        {
            if (ids == null || ids.Count == 0)
                return new List<ChatbotProductDto>();

            var byId = catalog.ToDictionary(p => p.Id, p => p.Dto);
            var products = new List<ChatbotProductDto>();

            foreach (var id in ids)
            {
                if (products.Count >= 4)
                    break;

                if (byId.TryGetValue(id, out var product) && !products.Any(p => p.Id == id))
                    products.Add(product);
            }

            return products;
        }

        private static string? ExtractJson(string raw)
        {
            var text = raw.Trim();

            if (text.StartsWith("```", StringComparison.Ordinal))
            {
                var firstLineEnd = text.IndexOf('\n');
                if (firstLineEnd >= 0)
                    text = text[(firstLineEnd + 1)..];

                var fenceEnd = text.LastIndexOf("```", StringComparison.Ordinal);
                if (fenceEnd >= 0)
                    text = text[..fenceEnd];
            }

            var start = text.IndexOf('{');
            var end = text.LastIndexOf('}');

            if (start < 0 || end <= start)
                return null;

            return text[start..(end + 1)];
        }

        private static ChatIntentType ParseIntent(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || !Enum.TryParse<ChatIntentType>(value, true, out var intent))
                return ChatIntentType.Unknown;

            return intent;
        }

        private static decimal? GetDiscountPercent(Core.Models.Entites.Product product, DateTime now)
        {
            var discount = product.Discount;
            if (discount == null || !discount.IsActive || discount.StartDate > now || discount.EndDate < now)
                return null;

            if (discount.DiscountType == DiscountType.Percentage)
                return discount.Value;

            return product.Price > 0 ? discount.Value / product.Price * 100m : null;
        }

        private static string? GetDiscountEndsAt(Core.Models.Entites.Product product, DateTime now)
        {
            var discount = product.Discount;
            if (discount == null || !discount.IsActive || discount.StartDate > now || discount.EndDate < now)
                return null;

            return discount.EndDate.ToString("yyyy-MM-dd");
        }

        private static decimal? GetEffectivePrice(Core.Models.Entites.Product product, DateTime now)
        {
            var discount = product.Discount;
            if (discount == null || !discount.IsActive || discount.StartDate > now || discount.EndDate < now)
                return null;

            var value = discount.DiscountType == DiscountType.Percentage
                ? product.Price - (product.Price * discount.Value / 100m)
                : product.Price - discount.Value;

            return value < 0 ? 0 : value;
        }

        private static string Truncate(string value, int max)
        {
            if (value == null)
                return string.Empty;

            return value.Length <= max ? value : value[..max];
        }

        private sealed class CatalogContext
        {
            public List<CatalogProduct> Products { get; set; } = new();
            public List<CategoryItem> Categories { get; set; } = new();
            public List<BrandItem> Brands { get; set; } = new();
            public List<OrderSummary> Orders { get; set; } = new();
            public string StoreInfoJson { get; set; } = "{}";
        }

        private sealed class CatalogProduct
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? Slug { get; set; }
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public decimal? EffectivePrice { get; set; }
            public decimal? DiscountPercent { get; set; }
            public string? DiscountEndsAt { get; set; }
            public decimal Rating { get; set; }
            public int Stock { get; set; }
            public int Sold { get; set; }
            public string? Category { get; set; }
            public string? Brand { get; set; }
            public string? ImageUrl { get; set; }
            public ChatbotProductDto Dto { get; set; } = new();
        }

        private sealed class CategoryItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int ProductCount { get; set; }
        }

        private sealed class BrandItem
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public int ProductCount { get; set; }
        }

        private sealed class OrderSummary
        {
            public int Id { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal FinalPrice { get; set; }
            public DateTime OrderDate { get; set; }
            public List<string> Items { get; set; } = new();
        }
    }
}
