using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Enums;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;

namespace Poktco.Repository.Services.Programe
{
    public class ChatResponseBuilder : IChatResponseBuilder
    {
        private readonly StoreContext _context;
        private readonly ILogger<ChatResponseBuilder> _logger;

        public ChatResponseBuilder(StoreContext context, ILogger<ChatResponseBuilder> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<ChatbotResponseDto>> BuildResponseAsync(
            ChatIntentType intent,
            Dictionary<string, string> entities,
            string language,
            int? conversationId = null,
            string? userId = null)
        {
            try
            {
                return intent switch
                {
                    ChatIntentType.Greeting => await BuildGreetingResponse(language),
                    ChatIntentType.ProductSearch => await BuildProductSearchResponse(entities, language),
                    ChatIntentType.PriceQuery => await BuildPriceQueryResponse(entities, language),
                    ChatIntentType.CategoryQuery => await BuildCategoryListResponse(language),
                    ChatIntentType.BrandQuery => await BuildBrandListResponse(language),
                    ChatIntentType.DiscountQuery => await BuildDiscountResponse(language),
                    ChatIntentType.BestSelling => await BuildBestSellingResponse(language),
                    ChatIntentType.NewArrivals => await BuildNewArrivalsResponse(language),
                    ChatIntentType.StockCheck => await BuildStockCheckResponse(entities, language),
                    ChatIntentType.OrderStatus => await BuildOrderStatusResponse(userId, language),
                    ChatIntentType.ShippingInfo => BuildShippingInfoResponse(language),
                    ChatIntentType.ReturnPolicy => BuildReturnPolicyResponse(language),
                    ChatIntentType.RefundPolicy => BuildRefundPolicyResponse(language),
                    ChatIntentType.PaymentMethods => BuildPaymentMethodsResponse(language),
                    ChatIntentType.StoreHours => BuildStoreHoursResponse(language),
                    ChatIntentType.StoreContact => await BuildStoreContactResponse(language),
                    ChatIntentType.StoreLocation => BuildStoreLocationResponse(language),
                    ChatIntentType.SocialMedia => await BuildSocialMediaResponse(language),
                    ChatIntentType.Recommendation => await BuildRecommendationResponse(language, userId),
                    ChatIntentType.ProductDetails => await BuildProductSearchResponse(entities, language),
                    ChatIntentType.CompareProducts => BuildCompareResponse(language),
                    ChatIntentType.CartHelp => BuildCartHelpResponse(language),
                    ChatIntentType.FavoriteHelp => BuildFavoriteHelpResponse(language),
                    ChatIntentType.CouponInfo => BuildCouponInfoResponse(language),
                    ChatIntentType.WarrantyInfo => BuildWarrantyInfoResponse(language),
                    ChatIntentType.OrderCancellation => BuildOrderCancellationResponse(language),
                    ChatIntentType.InvoiceRequest => BuildInvoiceResponse(language),
                    ChatIntentType.GiftOptions => BuildGiftResponse(language),
                    ChatIntentType.BulkPurchase => BuildBulkPurchaseResponse(language),
                    ChatIntentType.TechnicalSupport => BuildTechnicalSupportResponse(language),
                    ChatIntentType.Farewell => BuildFarewellResponse(language),
                    ChatIntentType.Help => BuildHelpResponse(language),
                    ChatIntentType.HandoverToAdmin => BuildHandoverResponse(language),
                    _ => BuildUnknownResponse(language)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building chatbot response for intent: {Intent}", intent);
                return new ApiResponse<ChatbotResponseDto>(500, "حدث خطأ", new ChatbotResponseDto
                {
                    Message = GetErrorMessage(language),
                    Language = language,
                    IntentType = intent,
                    QuickReplies = GetQuickReplies(language, intent)
                });
            }
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildGreetingResponse(string language)
        {
            var productCount = await _context.Products.CountAsync(p => p.IsActive);
            var categoryCount = await _context.Categories.CountAsync();

            var message = language == "ar"
                ? $"مرحباً بك في بوكستكو! 🎉\n\nأنا مساعدك الذكي للتسوق. يمكنني مساعدتك في:\n\n🛍️ البحث عن منتجات ({productCount}+ منتج)\n📦 متابعة الطلبات\n🏷️ عروض وتخفيضات\n💡 اقتراح منتجات\n📞 معلومات المتجر\n\nكيف يمكنني مساعدتك اليوم؟"
                : $"Welcome to Poktco! 🎉\n\nI'm your AI shopping assistant. I can help you with:\n\n🛍️ Product search ({productCount}+ products)\n📦 Order tracking\n🏷️ Offers & discounts\n💡 Product recommendations\n📞 Store information\n\nHow can I help you today?";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.Greeting,
                QuickReplies = GetQuickReplies(language, ChatIntentType.Greeting)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildProductSearchResponse(Dictionary<string, string> entities, string language)
        {
            var query = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Discount)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (entities.TryGetValue("type", out var type) && type == "gaming")
            {
                query = query.Where(p => p.Name.Contains("Gaming") || p.Name.Contains("gaming") ||
                                        p.Name.Contains("قيمنق") || p.Name.Contains("قيمنج") ||
                                        p.Description.Contains("gaming") || p.Description.Contains("Gaming"));
            }

            var searchTerm = entities.TryGetValue("search", out var search) ? search : null;
            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));

            var products = await query
                .OrderByDescending(p => p.RealSoldCount)
                .Take(5)
                .ToListAsync();

            string message;
            var productDtos = new List<ChatbotProductDto>();

            if (products.Count == 0)
            {
                message = language == "ar"
                    ? "عذراً، لم أجد منتجات تطابق بحثك. هل تريد تصفح جميع المنتجات أو فئة معينة؟"
                    : "Sorry, I couldn't find products matching your search. Would you like to browse all products or a specific category?";
            }
            else
            {
                productDtos = products.Select(p =>
                {
                    var discountedPrice = GetDiscountedPrice(p);
                    return new ChatbotProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Slug = p.Slug,
                        Price = p.Price,
                        DiscountedPrice = discountedPrice,
                        ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                        Rating = p.MainRating,
                        StockQuantity = p.StockQuantity,
                        CategoryName = p.Category?.Name,
                        BrandName = p.Brand?.Name,
                        SoldCount = p.FakeSoldCount
                    };
                }).ToList();

                var names = string.Join(language == "ar" ? "\n• " : "\n• ", productDtos.Select(p => p.Name));
                message = language == "ar"
                    ? $"وجدت هذه المنتجات:\n\n• {names}\n\nيمكنك الضغط على أي منتج لمزيد من التفاصيل."
                    : $"I found these products:\n\n• {names}\n\nYou can click on any product for more details.";
            }

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.ProductSearch,
                Products = productDtos.Count > 0 ? productDtos : null,
                QuickReplies = GetQuickReplies(language, ChatIntentType.ProductSearch)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildPriceQueryResponse(Dictionary<string, string> entities, string language)
        {
            var now = DateTime.UtcNow;
            var query = _context.Products
                .Include(p => p.Images)
                .Include(p => p.Discount)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (entities.TryGetValue("type", out var type) && type == "gaming")
                query = query.Where(p => p.Name.Contains("Gaming") || p.Name.Contains("gaming"));

            if (entities.TryGetValue("price", out var priceStr) && decimal.TryParse(priceStr, out var price))
            {
                if (entities.TryGetValue("price_type", out var priceType))
                {
                    query = priceType == "max"
                        ? query.Where(p => p.Price <= price)
                        : query.Where(p => p.Price >= price);
                }
                else
                {
                    query = query.Where(p => p.Price <= price + 50 && p.Price >= price - 50);
                }
            }

            var products = await query
                .Take(5)
                .ToListAsync();

            string message;
            var productDtos = new List<ChatbotProductDto>();

            if (products.Count == 0)
            {
                message = language == "ar"
                    ? "عذراً، لم أجد منتجات ضمن هذا النطاق السعري."
                    : "Sorry, I couldn't find products in this price range.";
            }
            else
            {
                productDtos = products.Select(p => new ChatbotProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    Price = p.Price,
                    DiscountedPrice = GetDiscountedPrice(p),
                    ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                    StockQuantity = p.StockQuantity
                }).ToList();

                var cheapest = productDtos.Min(p => p.DiscountedPrice ?? p.Price);
                var mostExpensive = productDtos.Max(p => p.DiscountedPrice ?? p.Price);

                message = language == "ar"
                    ? $"إليك بعض المنتجات:\n\n• {string.Join("\n• ", productDtos.Select(p => $"{p.Name} - {(p.DiscountedPrice.HasValue ? $"🟢 {p.DiscountedPrice:N2} ريال (بدلاً من {p.Price:N2})" : $"{p.Price:N2} ريال")}"))}\n\n💡 المدى السعري: {cheapest:N2} - {mostExpensive:N2} ريال"
                    : $"Here are some products:\n\n• {string.Join("\n• ", productDtos.Select(p => $"{p.Name} - {(p.DiscountedPrice.HasValue ? $"🟢 {p.DiscountedPrice:N2} SAR (was {p.Price:N2})" : $"{p.Price:N2} SAR")}"))}\n\n💡 Price range: {cheapest:N2} - {mostExpensive:N2} SAR";
            }

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.PriceQuery,
                Products = productDtos.Count > 0 ? productDtos : null,
                QuickReplies = GetQuickReplies(language, ChatIntentType.PriceQuery)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildCategoryListResponse(string language)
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

            var message = language == "ar"
                ? $"الأقسام المتاحة ({categories.Count}):\n\n" + string.Join("\n", categories.Select(c => $"📁 {c.Name} ({c.ProductCount} منتج)"))
                : $"Available categories ({categories.Count}):\n\n" + string.Join("\n", categories.Select(c => $"📁 {c.Name} ({c.ProductCount} products)"));

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.CategoryQuery,
                Categories = categories,
                QuickReplies = categories.Take(4).Select(c => new ChatbotQuickReplyDto
                {
                    Text = language == "ar" ? $"منتجات {c.Name}" : $"{c.Name} products",
                    Intent = "category"
                }).ToList()
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildBrandListResponse(string language)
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

            var message = language == "ar"
                ? $"الماركات المتاحة ({brands.Count}):\n\n" + string.Join("\n", brands.Select(b => $"🏷️ {b.Name} ({b.ProductCount} منتج)"))
                : $"Available brands ({brands.Count}):\n\n" + string.Join("\n", brands.Select(b => $"🏷️ {b.Name} ({b.ProductCount} products)"));

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.BrandQuery,
                Brands = brands,
                QuickReplies = brands.Take(4).Select(b => new ChatbotQuickReplyDto
                {
                    Text = language == "ar" ? $"منتجات {b.Name}" : $"{b.Name} products",
                    Intent = "brand"
                }).ToList()
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildDiscountResponse(string language)
        {
            var now = DateTime.UtcNow;
            var products = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Discount)
                .Where(p => p.IsActive && p.Discount != null && p.Discount.IsActive &&
                           p.Discount.StartDate <= now && p.Discount.EndDate >= now)
                .Take(5)
                .ToListAsync();

            string message;
            var productDtos = new List<ChatbotProductDto>();

            if (products.Count == 0)
            {
                message = language == "ar"
                    ? "لا توجد عروض حالياً. تابعنا لتصلك أحدث التخفيضات!"
                    : "There are no active offers right now. Stay tuned for upcoming deals!";
            }
            else
            {
                productDtos = products.Select(p => new ChatbotProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    DiscountedPrice = GetDiscountedPrice(p),
                    ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                    StockQuantity = p.StockQuantity
                }).ToList();

                message = language == "ar"
                    ? $"🟢 عروض وتخفيضات حصرية!\n\n" + string.Join("\n", productDtos.Select(p =>
                        $"🔥 {p.Name}\n   كان: {p.Price:N2} ريال | الآن: {p.DiscountedPrice:N2} ريال"))
                    : $"🟢 Exclusive Deals!\n\n" + string.Join("\n", productDtos.Select(p =>
                        $"🔥 {p.Name}\n   Was: {p.Price:N2} SAR | Now: {p.DiscountedPrice:N2} SAR"));
            }

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.DiscountQuery,
                Products = productDtos.Count > 0 ? productDtos : null,
                QuickReplies = GetQuickReplies(language, ChatIntentType.DiscountQuery)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildBestSellingResponse(string language)
        {
            var topProducts = await _context.OrderItems
                .GroupBy(oi => new { oi.ProductId, oi.ProductNameSnapshot })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.ProductNameSnapshot,
                    QuantitySold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToListAsync();

            if (topProducts.Count == 0)
            {
                var fallback = await _context.Products
                    .Include(p => p.Images)
                    .OrderByDescending(p => p.FakeSoldCount)
                    .Take(5)
                    .ToListAsync();

                topProducts = fallback.Select(p => new
                {
                    ProductId = (int?)p.Id,
                    ProductNameSnapshot = p.Name,
                    QuantitySold = p.FakeSoldCount
                }).ToList();
            }

            var message = language == "ar"
                ? "🏆 الأكثر مبيعاً:\n\n" + string.Join("\n", topProducts.Select((p, i) =>
                    $"#{i + 1} {p.ProductNameSnapshot} - {p.QuantitySold} تم بيع"))
                : "🏆 Best Sellers:\n\n" + string.Join("\n", topProducts.Select((p, i) =>
                    $"#{i + 1} {p.ProductNameSnapshot} - {p.QuantitySold} sold"));

            var productDtos = topProducts.Select(p => new ChatbotProductDto
            {
                Id = p.ProductId ?? 0,
                Name = p.ProductNameSnapshot,
                SoldCount = p.QuantitySold
            }).ToList();

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.BestSelling,
                Products = productDtos,
                QuickReplies = GetQuickReplies(language, ChatIntentType.BestSelling)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildNewArrivalsResponse(string language)
        {
            var products = await _context.Products
                .Include(p => p.Images)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();

            var productDtos = products.Select(p => new ChatbotProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DiscountedPrice = GetDiscountedPrice(p),
                ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                Rating = p.MainRating
            }).ToList();

            var message = language == "ar"
                ? "🆕 أحدث المنتجات:\n\n" + string.Join("\n", productDtos.Select(p =>
                    $"✨ {p.Name} - {p.DiscountedPrice ?? p.Price:N2} ريال"))
                : "🆕 New Arrivals:\n\n" + string.Join("\n", productDtos.Select(p =>
                    $"✨ {p.Name} - {(p.DiscountedPrice ?? p.Price):N2} SAR"));

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.NewArrivals,
                Products = productDtos,
                QuickReplies = GetQuickReplies(language, ChatIntentType.NewArrivals)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildStockCheckResponse(Dictionary<string, string> entities, string language)
        {
            var productCount = await _context.Products.CountAsync(p => p.IsActive && p.StockQuantity > 0);
            var outOfStock = await _context.Products.CountAsync(p => p.IsActive && p.StockQuantity <= 0);

            var message = language == "ar"
                ? $"📦 حالة المخزون:\n\n✅ منتجات متوفرة: {productCount}\n❌ نفدت الكمية: {outOfStock}"
                : $"📦 Stock Status:\n\n✅ In Stock: {productCount}\n❌ Out of Stock: {outOfStock}";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.StockCheck,
                QuickReplies = GetQuickReplies(language, ChatIntentType.StockCheck)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildOrderStatusResponse(string? userId, string language)
        {
            if (string.IsNullOrEmpty(userId))
            {
                var msg = language == "ar"
                    ? "يرجى تسجيل الدخول أولاً لعرض حالة طلباتك."
                    : "Please login first to check your orders.";
                return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
                {
                    Message = msg,
                    Language = language,
                    IntentType = ChatIntentType.OrderStatus,
                    QuickReplies = GetQuickReplies(language, ChatIntentType.OrderStatus)
                });
            }

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .ToListAsync();

            if (orders.Count == 0)
            {
                var msg = language == "ar"
                    ? "لا توجد طلبات سابقة. هل تريد تصفح المنتجات؟"
                    : "You have no previous orders. Would you like to browse products?";
                return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
                {
                    Message = msg,
                    Language = language,
                    IntentType = ChatIntentType.OrderStatus,
                    QuickReplies = GetQuickReplies(language, ChatIntentType.OrderStatus)
                });
            }

            var message = language == "ar"
                ? "📋 طلباتك الأخيرة:\n\n" + string.Join("\n", orders.Select(o =>
                    $"طلب #{o.Id} - {o.Status} - {o.FinalPrice:N2} ريال ({o.OrderDate:dd/MM/yyyy})"))
                : "📋 Your Recent Orders:\n\n" + string.Join("\n", orders.Select(o =>
                    $"Order #{o.Id} - {o.Status} - {o.FinalPrice:N2} SAR ({o.OrderDate:dd/MM/yyyy})"));

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.OrderStatus,
                QuickReplies = GetQuickReplies(language, ChatIntentType.OrderStatus)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildShippingInfoResponse(string language)
        {
            var message = language == "ar"
                ? "🚚 معلومات الشحن:\n\n📍 نوصل لكل مناطق المملكة\n⏱️ مدة التوصيل: 3-7 أيام عمل\n💰 الشحن مجاني للطلبات فوق 200 ريال\n📦 يتم الشحن عبر شركات موثوقة\n📞 تتبع الشحنة عبر الرقم المرفق"
                : "🚚 Shipping Information:\n\n📍 We deliver to all regions of Saudi Arabia\n⏱️ Delivery time: 3-7 business days\n💰 Free shipping on orders over 200 SAR\n📦 Shipped via trusted carriers\n📞 Track your shipment";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.ShippingInfo,
                QuickReplies = GetQuickReplies(language, ChatIntentType.ShippingInfo)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildReturnPolicyResponse(string language)
        {
            var message = language == "ar"
                ? "🔄 سياسة الاسترجاع والاستبدال:\n\n✅ يمكن استرجاع أو استبدال المنتجات خلال 14 يوم من الاستلام\n📦 يجب أن يكون المنتج بحالته الأصلية\n🏷️ المنتجات المخفضة نهائية ولا تقبل الاسترجاع\n💳 يتم رد المبلغ خلال 5-7 أيام عمل\n📞 للتواصل: 0599999999"
                : "🔄 Return & Exchange Policy:\n\n✅ Products can be returned or exchanged within 14 days of receipt\n📦 Product must be in original condition\n🏷️ Sale items are final sale\n💳 Refund processed within 5-7 business days\n📞 Contact: 0599999999";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.ReturnPolicy,
                QuickReplies = GetQuickReplies(language, ChatIntentType.ReturnPolicy)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildRefundPolicyResponse(string language)
        {
            var message = language == "ar"
                ? "💰 سياسة الاسترداد:\n\n✅ يتم استرداد المبلغ خلال 5-7 أيام عمل\n💳 الاسترداد عبر نفس طريقة الدفع\n📞 للمساعدة: 0599999999"
                : "💰 Refund Policy:\n\n✅ Refund processed within 5-7 business days\n💳 Refunded to original payment method\n📞 Need help: 0599999999";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.RefundPolicy,
                QuickReplies = GetQuickReplies(language, ChatIntentType.RefundPolicy)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildPaymentMethodsResponse(string language)
        {
            var message = language == "ar"
                ? "💳 طرق الدفع المتاحة:\n\n• فيزا (Visa) ✅\n• مدى (Mada) ✅\n• ماستركارد (MasterCard) ✅\n• الدفع عند الاستلام ✅\n\nجميع المدفوعات آمنة ومشفرة."
                : "💳 Available Payment Methods:\n\n• Visa ✅\n• Mada (مدى) ✅\n• MasterCard ✅\n• Cash on Delivery ✅\n\nAll payments are secure and encrypted.";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.PaymentMethods,
                QuickReplies = GetQuickReplies(language, ChatIntentType.PaymentMethods)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildStoreHoursResponse(string language)
        {
            var message = language == "ar"
                ? "🕒 أوقات العمل:\n\nالأحد - الخميس: 9:00 صباحاً - 10:00 مساءً\nالجمعة: 2:00 مساءً - 10:00 مساءً\nالسبت: 9:00 صباحاً - 10:00 مساءً"
                : "🕒 Working Hours:\n\nSunday - Thursday: 9:00 AM - 10:00 PM\nFriday: 2:00 PM - 10:00 PM\nSaturday: 9:00 AM - 10:00 PM";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.StoreHours,
                QuickReplies = GetQuickReplies(language, ChatIntentType.StoreHours)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildStoreContactResponse(string language)
        {
            var footer = await _context.Footers.FirstOrDefaultAsync();
            var phone = footer?.PhoneNumber;
            var email = footer?.Email;

            var message = language == "ar"
                ? $"📞 معلومات التواصل:\n\n📱 الهاتف: {phone ?? "0599999999"}\n📧 البريد: {email ?? "info@poktco.com"}\n💬 واتساب: 0599999999\n\nساعات العمل: 9ص - 10م (عدا الجمعة 2م - 10م)"
                : $"📞 Contact Information:\n\n📱 Phone: {phone ?? "0599999999"}\n📧 Email: {email ?? "info@poktco.com"}\n💬 WhatsApp: 0599999999\n\nHours: 9AM - 10PM (Fri 2PM - 10PM)";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.StoreContact,
                QuickReplies = GetQuickReplies(language, ChatIntentType.StoreContact)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildStoreLocationResponse(string language)
        {
            var message = language == "ar"
                ? "📍 موقع المتجر:\n\nالمملكة العربية السعودية\n\n📍 يمكنك زيارة موقعنا على الخريطة: [رابط الموقع]\n📞 للاستفسار: 0599999999"
                : "📍 Store Location:\n\nSaudi Arabia\n\n📍 Visit our location on map: [Location Link]\n📞 For inquiries: 0599999999";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.StoreLocation,
                QuickReplies = GetQuickReplies(language, ChatIntentType.StoreLocation)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildSocialMediaResponse(string language)
        {
            var footer = await _context.Footers.FirstOrDefaultAsync();

            var message = language == "ar"
                ? "🌐 تابعنا على وسائل التواصل:\n\n" +
                  $"📘 فيسبوك: {footer?.FacebookLink ?? "facebook.com/poktco"}\n" +
                  $"📸 انستغرام: {footer?.InstagramLink ?? "instagram.com/poktco"}\n" +
                  $"🎵 تيك توك: {footer?.TikTokLink ?? "tiktok.com/@poktco"}\n" +
                  $"🐦 تويتر: {footer?.TwitterLink ?? "twitter.com/poktco"}\n" +
                  $"👻 سناب شات: {footer?.SnapchatLink ?? "snapchat.com/poktco"}\n" +
                  $"▶️ يوتيوب: {footer?.YouTubeLink ?? "youtube.com/@poktco"}"
                : "🌐 Follow us on Social Media:\n\n" +
                  $"📘 Facebook: {footer?.FacebookLink ?? "facebook.com/poktco"}\n" +
                  $"📸 Instagram: {footer?.InstagramLink ?? "instagram.com/poktco"}\n" +
                  $"🎵 TikTok: {footer?.TikTokLink ?? "tiktok.com/@poktco"}\n" +
                  $"🐦 Twitter: {footer?.TwitterLink ?? "twitter.com/poktco"}\n" +
                  $"👻 Snapchat: {footer?.SnapchatLink ?? "snapchat.com/poktco"}\n" +
                  $"▶️ YouTube: {footer?.YouTubeLink ?? "youtube.com/@poktco"}";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.SocialMedia,
                QuickReplies = GetQuickReplies(language, ChatIntentType.SocialMedia)
            });
        }

        private async Task<ApiResponse<ChatbotResponseDto>> BuildRecommendationResponse(string language, string? userId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                var favoriteCategoryIds = await _context.Favorites
                    .Where(f => f.UserId == userId && f.Product != null)
                    .Select(f => f.Product.CategoryId)
                    .Distinct()
                    .ToListAsync();

                if (favoriteCategoryIds.Count > 0)
                {
                    var recommended = await _context.Products
                        .Include(p => p.Images)
                        .Include(p => p.Discount)
                        .Where(p => p.IsActive && favoriteCategoryIds.Contains(p.CategoryId) &&
                                   !_context.Favorites.Any(f => f.UserId == userId && f.ProductId == p.Id))
                        .OrderByDescending(p => p.MainRating)
                        .Take(5)
                        .ToListAsync();

                    if (recommended.Count > 0)
                    {
                        var productDtos = recommended.Select(p => new ChatbotProductDto
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Price = p.Price,
                            DiscountedPrice = GetDiscountedPrice(p),
                            ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                            Rating = p.MainRating,
                            StockQuantity = p.StockQuantity
                        }).ToList();

                        var message = language == "ar"
                            ? "💡 بناءً على إعجابك، أقترح لك:\n\n" + string.Join("\n", productDtos.Select(p =>
                                $"⭐ {p.Name} - {(p.DiscountedPrice ?? p.Price):N2} ريال"))
                            : "💡 Based on your preferences, I recommend:\n\n" + string.Join("\n", productDtos.Select(p =>
                                $"⭐ {p.Name} - {(p.DiscountedPrice ?? p.Price):N2} SAR"));

                        return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
                        {
                            Message = message,
                            Language = language,
                            IntentType = ChatIntentType.Recommendation,
                            Products = productDtos,
                            QuickReplies = GetQuickReplies(language, ChatIntentType.Recommendation)
                        });
                    }
                }
            }

            var topRated = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Discount)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.MainRating)
                .ThenByDescending(p => p.RealSoldCount)
                .Take(5)
                .ToListAsync();

            var ratingDtos = topRated.Select(p => new ChatbotProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DiscountedPrice = GetDiscountedPrice(p),
                ImageUrl = p.Images?.FirstOrDefault(i => i.IsActive)?.ImageLink ?? string.Empty,
                Rating = p.MainRating,
                StockQuantity = p.StockQuantity
            }).ToList();

            var msg = language == "ar"
                ? "💡 أفضل المنتجات المقترحة:\n\n" + string.Join("\n", ratingDtos.Select(p =>
                    $"⭐ {p.Name} - {(p.DiscountedPrice ?? p.Price):N2} ريال"))
                : "💡 Top Recommended Products:\n\n" + string.Join("\n", ratingDtos.Select(p =>
                    $"⭐ {p.Name} - {(p.DiscountedPrice ?? p.Price):N2} SAR"));

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = msg,
                Language = language,
                IntentType = ChatIntentType.Recommendation,
                Products = ratingDtos,
                QuickReplies = GetQuickReplies(language, ChatIntentType.Recommendation)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildFarewellResponse(string language)
        {
            var message = language == "ar"
                ? "شكراً لتواصلك مع بوكستكو! 😊\n\nإذا احتجت أي مساعدة أخرى، أنا هنا.\nتسوق سعيد! 🛍️"
                : "Thank you for contacting Poktco! 😊\n\nIf you need any further assistance, I'm here.\nHappy Shopping! 🛍️";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.Farewell,
                QuickReplies = GetQuickReplies(language, ChatIntentType.Farewell)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildHelpResponse(string language)
        {
            var message = language == "ar"
                ? "يمكنك أن تسألني عن أي مما يلي:\n\n• البحث عن منتج أو مواصفاته\n• الأسعار والمدى السعري\n• هل فيه منتجات عليها خصم؟\n• كود الخصم والكوبونات\n• الأقسام والماركات\n• الأكثر مبيعاً وأحدث المنتجات\n• المقارنة بين منتجين\n• التوفر والمخزون\n• السلة والمفضلة\n• توصية بم منتج مناسب\n• متابعة الطلب أو تعديله أو إلغاؤه\n• الفاتورة\n• الشحن والتوصيل ومدة الوصول\n• الاسترجاع والاسترداد\n• طرق الدفع\n• الضمان\n• الهدايا وتغليفها\n• الشراء بالجملة\n• التركيب والصيانة والدعم الفني\n• أوقات العمل وبيانات التواصل والموقع\n• التحدث مع موظف\n\nاكتب سؤالك بالعربي أو الإنجليزي وسأفهمه."
                : "You can ask me about any of these:\n\n• Search for a product or its specs\n• Prices and price ranges\n• Anything on discount?\n• Coupon and promo codes\n• Categories and brands\n• Best sellers and new arrivals\n• Compare two products\n• Availability and stock\n• Cart and favorites\n• Product recommendations\n• Track, modify, or cancel an order\n• Invoices\n• Shipping, delivery time, and cost\n• Returns and refunds\n• Payment methods\n• Warranty\n• Gifts and gift wrapping\n• Bulk or wholesale orders\n• Installation, maintenance, and technical support\n• Store hours, contact details, and location\n• Speak to a human\n\nAsk in Arabic or English and I will understand.";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.Help,
                QuickReplies = GetQuickReplies(language, ChatIntentType.Help)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildCompareResponse(string language)
        {
            return BuildSimpleResponse(
                "أرسل لي اسم المنتجين اللذين تريد مقارنتهما، وسأقارن بين السعر والتقييم والمواصفات المتاحة.",
                "Send me the names of the two products you want to compare, and I will compare price, rating, and available specs.",
                ChatIntentType.CompareProducts, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildCartHelpResponse(string language)
        {
            return BuildSimpleResponse(
                "يمكنك إضافة المنتجات إلى السلة من صفحة المنتج، ثم مراجعة السلة وإتمام الطلب من صفحة الدفع.",
                "You can add products to the cart from the product page, review the cart, and complete checkout from the payment page.",
                ChatIntentType.CartHelp, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildFavoriteHelpResponse(string language)
        {
            return BuildSimpleResponse(
                "احفظ المنتجات التي تعجبك في المفضلة بالضغط على أيقونة القلب، وستجدها لاحقاً في صفحة المفضلة.",
                "Save products you like by tapping the heart icon, then find them later on the favorites page.",
                ChatIntentType.FavoriteHelp, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildCouponInfoResponse(string language)
        {
            return BuildSimpleResponse(
                "أدخل كود الخصم في صفحة الدفع قبل تأكيد الطلب. وإن لم يكن لديك كود، اسألني عن العروض والمنتجات عليها خصم.",
                "Enter the coupon code on the checkout page before confirming the order. If you do not have a code, ask me about deals and discounted products.",
                ChatIntentType.CouponInfo, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildWarrantyInfoResponse(string language)
        {
            return BuildSimpleResponse(
                "مدة الضمان تعتمد على المنتج. راجع صفحة المنتج للتفاصيل، أو اسألني عن منتج معين لمساعدتك.",
                "Warranty duration depends on the product. Check the product page for details, or ask me about a specific product.",
                ChatIntentType.WarrantyInfo, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildOrderCancellationResponse(string language)
        {
            return BuildSimpleResponse(
                "لإلغاء أو تعديل طلب، تواصل معنا في أقرب وقت قبل شحنه وسيساعدك فريق الدعم.",
                "To cancel or modify an order, contact us as soon as possible before it ships and support will help you.",
                ChatIntentType.OrderCancellation, language, handover: true);
        }

        private ApiResponse<ChatbotResponseDto> BuildInvoiceResponse(string language)
        {
            return BuildSimpleResponse(
                "يمكنك العثور على الفاتورة في تفاصيل الطلب داخل حسابك. إن احتجت مساعدة، تواصل معنا.",
                "You can find the invoice in the order details inside your account. Contact us if you need help.",
                ChatIntentType.InvoiceRequest, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildGiftResponse(string language)
        {
            return BuildSimpleResponse(
                "لا تتوفر معلومات مؤكدة عن تغليف الهدايا حالياً. تواصل معنا للاستفسار عن إمكانية ذلك.",
                "There is no confirmed information about gift wrapping right now. Contact us to ask whether it is available.",
                ChatIntentType.GiftOptions, language);
        }

        private ApiResponse<ChatbotResponseDto> BuildBulkPurchaseResponse(string language)
        {
            return BuildSimpleResponse(
                "للشراء بالجملة أو بكميات كبيرة، تواصل معنا وسنرسل لك التفاصيل والسعر المناسب.",
                "For wholesale or large-quantity orders, contact us and we will send details and the suitable price.",
                ChatIntentType.BulkPurchase, language, handover: true);
        }

        private ApiResponse<ChatbotResponseDto> BuildTechnicalSupportResponse(string language)
        {
            return BuildSimpleResponse(
                "للتركيب أو الصيانة أو أي عطل في المنتج، تواصل مع الدعم الفني وسيساعدك.",
                "For installation, maintenance, or any product issue, contact technical support and they will help you.",
                ChatIntentType.TechnicalSupport, language, handover: true);
        }

        private ApiResponse<ChatbotResponseDto> BuildSimpleResponse(
            string arabicMessage,
            string englishMessage,
            ChatIntentType intent,
            string language,
            bool handover = false)
        {
            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = language == "ar" ? arabicMessage : englishMessage,
                Language = language,
                IntentType = intent,
                ShouldHandover = handover,
                QuickReplies = GetQuickReplies(language, intent)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildHandoverResponse(string language)
        {
            var message = language == "ar"
                ? "🔄 جاري تحويلك إلى أحد ممثلي خدمة العملاء...\n\nسيتم الرد عليك في أقرب وقت ممكن. شكراً لصبرك! 🙏"
                : "🔄 Transferring you to a customer service representative...\n\nYou will be assisted shortly. Thank you for your patience! 🙏";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.HandoverToAdmin,
                ShouldHandover = true,
                QuickReplies = GetQuickReplies(language, ChatIntentType.HandoverToAdmin)
            });
        }

        private ApiResponse<ChatbotResponseDto> BuildUnknownResponse(string language)
        {
            var message = language == "ar"
                ? "عذراً، لم أتمكن من فهم سؤالك تماماً. 😅\n\nيمكنك تجربة:\n• \"ابحث عن منتج\"\n• \"هل فيه منتجات عليها خصم؟\"\n• \"كيف أتتبع طلبي\"\n• \"طرق الدفع\"\n\nأو اكتب \"مساعدة\" لعرض القائمة الكاملة."
                : "Sorry, I couldn't quite understand your question. 😅\n\nYou can try:\n• \"Search products\"\n• \"Show offers\"\n• \"Track my order\"\n• \"Payment methods\"\n\nOr type \"help\" for the full command list.";

            return new ApiResponse<ChatbotResponseDto>(200, "Success", new ChatbotResponseDto
            {
                Message = message,
                Language = language,
                IntentType = ChatIntentType.Unknown,
                QuickReplies = GetQuickReplies(language, ChatIntentType.Unknown)
            });
        }

        public List<ChatbotQuickReplyDto> GetQuickReplies(string language, ChatIntentType? currentIntent = null)
        {
            var replies = new List<ChatbotQuickReplyDto>();

            if (language == "ar")
            {
                replies.Add(new ChatbotQuickReplyDto { Text = "🛍️ تصفح المنتجات", Intent = "products" });
                replies.Add(new ChatbotQuickReplyDto { Text = "هل فيه منتجات عليها خصم؟", Intent = "offers" });
                replies.Add(new ChatbotQuickReplyDto { Text = "🏆 الأكثر مبيعاً", Intent = "bestselling" });
                replies.Add(new ChatbotQuickReplyDto { Text = "كيف أتتبع طلبي؟", Intent = "order_status" });
                replies.Add(new ChatbotQuickReplyDto { Text = "📞 اتصل بنا", Intent = "contact" });
                replies.Add(new ChatbotQuickReplyDto { Text = "🎯 المساعدة", Intent = "help" });
            }
            else
            {
                replies.Add(new ChatbotQuickReplyDto { Text = "🛍️ Browse products", Intent = "products" });
                replies.Add(new ChatbotQuickReplyDto { Text = "Anything on discount?", Intent = "offers" });
                replies.Add(new ChatbotQuickReplyDto { Text = "🏆 Best sellers", Intent = "bestselling" });
                replies.Add(new ChatbotQuickReplyDto { Text = "Track my order", Intent = "order_status" });
                replies.Add(new ChatbotQuickReplyDto { Text = "📞 Contact us", Intent = "contact" });
                replies.Add(new ChatbotQuickReplyDto { Text = "🎯 Help", Intent = "help" });
            }

            return replies;
        }

        private decimal? GetDiscountedPrice(Core.Models.Entites.Product product)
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

        private static string GetErrorMessage(string language)
        {
            return language == "ar"
                ? "عذراً، حدث خطأ تقني. الرجاء المحاولة لاحقاً."
                : "Sorry, a technical error occurred. Please try again later.";
        }
    }
}
