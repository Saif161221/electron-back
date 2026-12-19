using Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using System.Globalization;
using QuestPDF.Drawing;
using QRCoder;

namespace Poktco.Core.Helpers
{
    public static class OrderInvoiceHelper
    {
        private static bool _pdfFontsRegistered = false;

        public static void EnsurePdfFontsRegistered()
        {
            if (_pdfFontsRegistered) return;

            var fontsRoot = Path.Combine(AppContext.BaseDirectory, "Resources", "Fonts");
            var regular = Path.Combine(fontsRoot, "Cairo-Regular.ttf");
            var bold = Path.Combine(fontsRoot, "Cairo-Bold.ttf");

            if (File.Exists(regular))
                FontManager.RegisterFont(File.OpenRead(regular));
            if (File.Exists(bold))
                FontManager.RegisterFont(File.OpenRead(bold));

            _pdfFontsRegistered = true;
        }

        public static ApiResponse<byte[]> GenerateOrderInvoicePdf(OrderDetailsDto dto)
        {
            try
            {
                if (dto == null)
                    return new ApiResponse<byte[]>(404, "الطلب غير موجود");

                EnsurePdfFontsRegistered();

                var company = new CompanyInfo
                {
                    Name = "Poktco Store",
                    //Address = "القاهرة، مصر",
                    //Phone = "0100 000 0000",
                    Email = "info@poktco.com",
                };

               
                var culture = new CultureInfo("ar-EG");
                var document = new OrderInvoiceDocument(dto, company, culture);

                var pdfBytes = document.GeneratePdf();
                return new ApiResponse<byte[]>(200, "تم إنشاء فاتورة الطلب بنجاح", pdfBytes);
            }
            catch (Exception ex)
            {
                return new ApiResponse<byte[]>(500, $"حدث خطأ أثناء إنشاء ملف الفاتورة: {ex.Message}");
            }
        }

        public static byte[] GenerateOrderQr(int orderId, OrderDetailsDto dto)
        {
            var payload = $"ORDER:{orderId}|DATE:{dto.OrderDate:yyyy-MM-dd}|TOTAL:{dto.PriceAfterDiscount}";
            var gen = new QRCodeGenerator();
            var data = gen.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            var png = new PngByteQRCode(data);
            return png.GetGraphic(20);
        }

        public class CompanyInfo
        {
            public string Name { get; set; } = "";
            public string Address { get; set; } = "";
            public string Phone { get; set; } = "";
            public string Email { get; set; } = "";
        }
    }
}
