using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Poktco.Core.Enums;
using Poktco.Core.Services;

namespace Poktco.Repository.Services.Programe
{
    public class ChatIntentDetector : IChatIntentDetector
    {
        private readonly ILogger<ChatIntentDetector> _logger;

        private static readonly Dictionary<string, string[]> ArabicKeywords = new()
        {
            ["greeting"] = new[] { "السلام", "مرحبا", "اهلا", "هلا", "مساء", "صباح", "تحية", "hello", "hi", "hey", "مرحباً", "مساء الخير", "صباح الخير" },
            ["product_search"] = new[] { "عندك", "يوجد", "منتجات", "منتج", "المنتجات", "اريد", "ابحث", "بحث", "عرض", "اشياء", "اقترح", "احتاج", "ادور", "دور", "شوف", "اوريك" },
            ["price_query"] = new[] { "سعر", "كم سعر", "كم ثمن", "بكم", "السعر", "اسعار", "الاسعار", "رخيص", "غالي", "مكلف", "اقل سعر", "اعلى سعر", "price", "cost", "cheap", "expensive", "budget" },
            ["category_query"] = new[] { "تصنيف", "اقسام", "قسم", "فئة", "فئات", "تصنيفات", "category", "categories" },
            ["brand_query"] = new[] { "ماركة", "ماركات", "براند", "برند", "الماركة", "البراند", "brand", "علامة" },
            ["discount_query"] = new[] { "تخفيض", "خصم", "عرض", "عروض", "اوفر", "صفقة", "تخفيضات", "خصومات", "مخفض", "بخصم", "عليها خصم", "فيها خصم", "اي منتجات عليها خصم", "هل فيه خصم", "discount", "offer", "sale", "deal", "promo", "discounted" },
            ["best_selling"] = new[] { "اكثر مبيع", "الاكثر مبيع", "الافضل", "الاشهر", "popular", "bestseller", "best seller", "top selling", "most popular", "trending", "مشهور", "اعلى تقييم", "اعلى مبيع" },
            ["new_arrivals"] = new[] { "جديد", "جديدة", "اخر", "احدث", "الوصول", "وصل حديث", "new arrival", "newest", "latest", "just arrived", "جديدنا" },
            ["stock_check"] = new[] { "متوفر", "متاحة", "مخزون", "توفر", "الكمية", "availability", "in stock", "available", "stock" },
            ["order_status"] = new[] { "طلب", "طلبية", "طلبات", "اوردر", "حالة طلب", "تتبع", "track order", "order status", "my order", "my orders" },
            ["shipping_info"] = new[] { "شحن", "توصيل", "التوصيل", "مدة", "وصل", "استلام", "الشحن", "shipping", "delivery", "ship", "توصيل" },
            ["return_policy"] = new[] { "استرجاع", "ارجاع", "استبدال", "مرتجع", "return policy", "return", "refund", "exchange" },
            ["refund_policy"] = new[] { "استرداد", "تعويض", "refund" },
            ["payment_methods"] = new[] { "دفع", "الدفع", "طريقة دفع", "فيزا", "مدى", "ماستر", "كاش", "payment", "pay", "cash", "visa", "mada", "mastercard" },
            ["store_hours"] = new[] { "دوام", "اوقات", "ساعات", "مواعيد", "متى تفتح", "متى تقفل", "working hours", "open", "hours", "business hours" },
            ["store_contact"] = new[] { "اتصال", "تواصل", "رقم", "هاتف", "واتس", "واتساب", "contact", "phone", "call", "whatsapp", "رقمكم" },
            ["store_location"] = new[] { "موقع", "مكان", "عنوان", "المحل", "الفرع", "location", "address", "store location" },
            ["social_media"] = new[] { "انستغرام", "انستا", "فيسبوك", "تويتر", "تيك توك", "سناب", "سناب شات", "يوتيوب", "social media", "facebook", "instagram", "twitter", "tiktok", "snapchat", "youtube" },
            ["recommendation"] = new[] { "انصح", "توصية", "تقترح", "ايش تنصح", "وش تنصح", "recommend", "suggestion", "suggest", "what do you recommend" },
            ["cart_help"] = new[] { "سلة", "عربة", "عربة التسوق", "اضافة", "cart", "add to cart", "عربتي" },
            ["favorite_help"] = new[] { "مفضلة", "المفضلة", "المفضله", "قلب", "wishlist", "favorite", "save" },
            ["compare"] = new[] { "مقارنة", "فرق", "قارن", "ايهما افضل", "compare", "comparison", "difference between", "vs", "versus" },
            ["product_details"] = new[] { "مواصفات", "تفاصيل", "شرح", "مميزات", "الابعاد", "اللون", "الوزن", "specifications", "specs", "details", "features" },
            ["coupon_info"] = new[] { "كوبون", "قسيمة", "قسيمه", "كود خصم", "كود", "promo code", "coupon code", "coupon", "voucher" },
            ["warranty_info"] = new[] { "ضمان", "كفالة", "مدة الضمان", "ضمان المنتج", "warranty", "guarantee" },
            ["order_cancellation"] = new[] { "الغاء الطلب", "إلغاء الطلب", "الغاء", "إلغاء", "تعديل الطلب", "تغيير الطلب", "cancel order", "modify order", "change order" },
            ["invoice_request"] = new[] { "فاتورة", "الفاتورة", "invoice", "receipt" },
            ["gift_options"] = new[] { "هدية", "هدايا", "تغليف", "تغليف هدايا", "gift", "gift wrapping", "wrapping" },
            ["bulk_purchase"] = new[] { "جملة", "بالجملة", "كمية كبيرة", "طلب كمية", "wholesale", "bulk order", "bulk" },
            ["technical_support"] = new[] { "تركيب", "صيانة", "دعم فني", "مشكلة", "لا يعمل", "اعطال", "installation", "technical support", "repair", "support ticket" },
            ["farewell"] = new[] { "مع السلامة", "باي", "شكرا", "thanks", "thank you", "bye", "goodbye", "تمام", "ok", "اشكرك", "يعطيك العافية" },
            ["help"] = new[] { "مساعدة", "قائمة", "الاوامر", "ماذا", "help", "what can you do", "commands", "options", "features" },
            ["handover"] = new[] { "موظف", "بشري", "دعم فني", "وكيل", "human", "agent", "support", "representative", "speak to" }
        };

        private static readonly Dictionary<string, string[]> EnglishKeywords = new()
        {
            ["greeting"] = new[] { "hello", "hi", "hey", "good morning", "good evening", "greetings", "howdy" },
            ["product_search"] = new[] { "product", "products", "have", "looking for", "search", "find", "show", "want", "need", "recommend" },
            ["price_query"] = new[] { "price", "cost", "how much", "cheap", "expensive", "affordable", "budget", "pricing" },
            ["category_query"] = new[] { "category", "categories", "department", "section" },
            ["brand_query"] = new[] { "brand", "brands", "make" },
            ["discount_query"] = new[] { "discount", "discounted", "sale", "offer", "deal", "promo", "promotion", "on sale", "anything on discount", "any deals", "special offers" },
            ["best_selling"] = new[] { "best selling", "popular", "trending", "top rated", "most popular", "bestseller" },
            ["new_arrivals"] = new[] { "new", "newest", "latest", "new arrival", "just in" },
            ["stock_check"] = new[] { "available", "in stock", "stock", "availability" },
            ["order_status"] = new[] { "order", "my order", "track", "order status" },
            ["shipping_info"] = new[] { "shipping", "delivery", "ship" },
            ["return_policy"] = new[] { "return", "return policy", "exchange" },
            ["refund_policy"] = new[] { "refund", "money back" },
            ["payment_methods"] = new[] { "payment", "pay", "visa", "mastercard", "cash", "mada" },
            ["store_hours"] = new[] { "hours", "open", "working hours", "business hours", "when" },
            ["store_contact"] = new[] { "contact", "phone", "call", "whatsapp", "number" },
            ["store_location"] = new[] { "location", "address", "where" },
            ["social_media"] = new[] { "facebook", "instagram", "twitter", "tiktok", "social media", "youtube", "snapchat" },
            ["recommendation"] = new[] { "recommend", "suggestion", "suggest", "advise", "what should" },
            ["cart_help"] = new[] { "cart", "add to cart", "shopping cart", "bag" },
            ["favorite_help"] = new[] { "wishlist", "favorite", "save", "heart" },
            ["compare"] = new[] { "compare", "comparison", "vs", "versus" },
            ["product_details"] = new[] { "specifications", "specs", "details", "features", "dimensions", "color", "weight" },
            ["coupon_info"] = new[] { "coupon", "coupon code", "promo code", "voucher", "discount code" },
            ["warranty_info"] = new[] { "warranty", "guarantee", "warranty period" },
            ["order_cancellation"] = new[] { "cancel order", "modify order", "change order", "cancel my order" },
            ["invoice_request"] = new[] { "invoice", "receipt", "tax invoice" },
            ["gift_options"] = new[] { "gift", "gift wrapping", "wrapping" },
            ["bulk_purchase"] = new[] { "wholesale", "bulk order", "bulk", "large quantity" },
            ["technical_support"] = new[] { "installation", "setup", "repair", "maintenance", "technical support", "not working" },
            ["farewell"] = new[] { "bye", "goodbye", "thanks", "thank you", "okay", "got it" },
            ["help"] = new[] { "help", "what can you do", "commands", "options", "menu" },
            ["handover"] = new[] { "agent", "human", "representative", "support", "talk to" }
        };

        public ChatIntentDetector(ILogger<ChatIntentDetector> logger)
        {
            _logger = logger;
        }

        public (ChatIntentType Intent, string Language, Dictionary<string, string> Entities) DetectIntent(string message)
        {
            try
            {
                var language = DetectLanguage(message);
                var normalized = Normalize(message);
                var entities = new Dictionary<string, string>();

                var keywords = language == "ar" ? ArabicKeywords : EnglishKeywords;
                var scores = new Dictionary<ChatIntentType, int>();

                foreach (var kvp in keywords)
                {
                    var intent = MapToIntent(kvp.Key);
                    var score = kvp.Value.Sum(keyword =>
                        normalized.Contains(Normalize(keyword)) ? keyword.Length : 0);

                    if (score > 0)
                        scores[intent] = score;
                }

                ExtractEntities(normalized, language, entities);

                var bestIntent = scores.Count > 0
                    ? scores.OrderByDescending(x => x.Value).First().Key
                    : ChatIntentType.Unknown;

                if (bestIntent == ChatIntentType.Unknown && !string.IsNullOrWhiteSpace(message))
                {
                    var wordCount = message.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                    if (wordCount <= 3)
                        bestIntent = ChatIntentType.ProductSearch;
                }

                _logger.LogInformation("Detected intent: {Intent}, Language: {Lang}, Message: {Msg}",
                    bestIntent, language, message);

                return (bestIntent, language, entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error detecting intent for: {Message}", message);
                return (ChatIntentType.Unknown, "ar", new Dictionary<string, string>());
            }
        }

        public string DetectLanguage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return "ar";

            var arabicCount = message.Count(c => c >= 0x0600 && c <= 0x06FF);
            var englishCount = message.Count(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));

            return arabicCount >= englishCount ? "ar" : "en";
        }

        private static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            text = text.ToLowerInvariant().Trim();
            text = Regex.Replace(text, @"[^\w\s]", " ");
            text = Regex.Replace(text, @"\s+", " ");

            text = text.Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا");
            text = text.Replace("ة", "ه").Replace("ى", "ي");

            return text;
        }

        private static void ExtractEntities(string normalized, string language, Dictionary<string, string> entities)
        {
            var pricePattern = language == "ar"
                ? @"(\d+[.,]?\d*)\s*(ريال|دولار|جنيه|\$)"
                : @"(\$|usd)?\s*(\d+[.,]?\d*)";

            var priceMatch = Regex.Match(normalized, pricePattern);
            if (priceMatch.Success)
            {
                if (language == "ar")
                    entities["price"] = priceMatch.Groups[1].Value.Replace(",", ".");
                else
                    entities["price"] = priceMatch.Groups[2].Success
                        ? priceMatch.Groups[2].Value.Replace(",", ".")
                        : priceMatch.Groups[1].Value.Replace(",", ".");

                if (normalized.Contains("تحت") || normalized.Contains("اقل") || normalized.Contains("under") || normalized.Contains("less than") || normalized.Contains("max"))
                    entities["price_type"] = "max";
                else if (normalized.Contains("فوق") || normalized.Contains("اعلى") || normalized.Contains("over") || normalized.Contains("more than") || normalized.Contains("min"))
                    entities["price_type"] = "min";
            }

            if (normalized.Contains("gaming") || normalized.Contains("قيمنق") || normalized.Contains("قيمنج") || normalized.Contains("gamer"))
                entities["type"] = "gaming";
        }

        private static ChatIntentType MapToIntent(string key) => key switch
        {
            "greeting" => ChatIntentType.Greeting,
            "product_search" => ChatIntentType.ProductSearch,
            "price_query" => ChatIntentType.PriceQuery,
            "category_query" => ChatIntentType.CategoryQuery,
            "brand_query" => ChatIntentType.BrandQuery,
            "discount_query" => ChatIntentType.DiscountQuery,
            "best_selling" => ChatIntentType.BestSelling,
            "new_arrivals" => ChatIntentType.NewArrivals,
            "stock_check" => ChatIntentType.StockCheck,
            "order_status" => ChatIntentType.OrderStatus,
            "shipping_info" => ChatIntentType.ShippingInfo,
            "return_policy" => ChatIntentType.ReturnPolicy,
            "refund_policy" => ChatIntentType.RefundPolicy,
            "payment_methods" => ChatIntentType.PaymentMethods,
            "store_hours" => ChatIntentType.StoreHours,
            "store_contact" => ChatIntentType.StoreContact,
            "store_location" => ChatIntentType.StoreLocation,
            "social_media" => ChatIntentType.SocialMedia,
            "recommendation" => ChatIntentType.Recommendation,
            "cart_help" => ChatIntentType.CartHelp,
            "favorite_help" => ChatIntentType.FavoriteHelp,
            "compare" => ChatIntentType.CompareProducts,
            "product_details" => ChatIntentType.ProductDetails,
            "coupon_info" => ChatIntentType.CouponInfo,
            "warranty_info" => ChatIntentType.WarrantyInfo,
            "order_cancellation" => ChatIntentType.OrderCancellation,
            "invoice_request" => ChatIntentType.InvoiceRequest,
            "gift_options" => ChatIntentType.GiftOptions,
            "bulk_purchase" => ChatIntentType.BulkPurchase,
            "technical_support" => ChatIntentType.TechnicalSupport,
            "farewell" => ChatIntentType.Farewell,
            "help" => ChatIntentType.Help,
            "handover" => ChatIntentType.HandoverToAdmin,
            _ => ChatIntentType.Unknown
        };
    }
}
