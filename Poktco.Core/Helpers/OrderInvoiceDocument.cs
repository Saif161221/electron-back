#region All
using Poktco.Core.DTOs.Order;
using Poktco.Core.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Poktco.Core.Helpers.OrderInvoiceHelper;

namespace Poktco.Core.Helpers
{
    public static class QuestPdfExtensions
    {
        public static IContainer Separator(this IContainer container, string color = "#0085fe", float thickness = 1)
        {
            return container
                .PaddingVertical(8)
                .BorderBottom(thickness)
                .BorderColor(color);
        }

        public static IContainer Card(this IContainer container, Color borderColor)
        {
            return container
                .Border(1)
                .BorderColor(borderColor)
                .Padding(15)
                .Background(Colors.White);
        }

        public static IContainer Card(this IContainer container, string borderColor = "#0085fe")
        {
            return container
                .Border(1)
                .BorderColor(borderColor)
                .Padding(15)
                .Background(Colors.White);
        }

        public static IContainer GradientHeader(this IContainer container)
        {
            return container
                .Background("#0085fe")
                .Padding(20);
        }
    }

    public class OrderInvoiceDocument : IDocument
    {
        private readonly OrderDetailsDto _o;
        private readonly CultureInfo _culture;
        private readonly CompanyInfo _c;

        public OrderInvoiceDocument(
            OrderDetailsDto order,
            CompanyInfo company,
            CultureInfo culture)
        {
            _o = order;
            _c = company;
            _culture = culture;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(25);
                page.Background(Colors.Grey.Lighten5);

                page.DefaultTextStyle(x => x
                    .FontFamily("Cairo")
                    .FontSize(11)
                    .LineHeight(1.4f));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Row(row =>
                {
                    // Company Info
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text(_c.Name)
                            .FontSize(18).SemiBold().FontColor("#0085fe");

                        if (!string.IsNullOrWhiteSpace(_c.Address))
                            c.Item().Text(_c.Address).FontSize(10).FontColor(Colors.Grey.Darken1);

                        c.Item().Text($"📧 {_c.Email}").FontSize(10).FontColor(Colors.Grey.Darken1);

                        c.Item().Text("🏢 312900369400003").FontSize(10).FontColor(Colors.Grey.Darken1);

                        if (!string.IsNullOrWhiteSpace(_c.Phone))
                            c.Item().Text($"📞 {_c.Phone}").FontSize(10).FontColor(Colors.Grey.Darken1);
                    });

                    // Invoice Info
                    row.ConstantItem(200).Column(c =>
                    {
                        c.Item().AlignRight().Text($"فاتورة رقم #{_o.Id:D6}")
                            .FontSize(14).SemiBold().FontColor("#0085fe");

                        c.Item().AlignRight().Text($"تاريخ: {_o.OrderDate:dd/MM/yyyy}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);

                        c.Item().AlignRight().Text(GetStatusText(_o.Status))
                            .FontSize(10).Bold()
                            .FontColor(_o.IsPaid ? Colors.Green.Medium : Colors.Orange.Medium);
                    });
                });

                // Divider line as a new item inside the same column
                col.Item().PaddingTop(8).Height(1).Background(Colors.Grey.Lighten2);
            });
        }


        private void ComposeContent(IContainer container)
        {
            container.PaddingTop(20).Column(col =>
            {
                col.Spacing(20);

                col.Item().Element(ComposeCustomerCard);

                col.Item().Element(ComposeItemsTable);

                col.Item().Element(ComposeTotalsCard);

                col.Item().PaddingTop(20).Element(ComposeNotes);
            });
        }

        private void ComposeCustomerCard(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().PaddingBottom(10).Text("👤 بيانات العميل والطلب")
                    .FontSize(16)
                    .SemiBold()
                    .FontColor("#0085fe");

                col.Item().Card("#0085fe").Column(c =>
                {
                    c.Spacing(0);

                    // Name
                    c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                    {
                        r.RelativeItem().Text("الاسم")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(200).AlignRight()
                            .Text($"{_o.FirstName} {_o.LastName}")
                            .FontSize(11).SemiBold();
                    });

                    c.Item().Height(1).Background(Colors.Grey.Lighten3);
                    // Email
                    c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                    {
                        r.RelativeItem().Text("الإيميل")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(200).AlignRight()
                            .Text(_o.Email)
                            .FontSize(11).SemiBold();
                    });

                    c.Item().Height(1).Background(Colors.Grey.Lighten3);

                    if (!string.IsNullOrWhiteSpace(_o.PhoneNumber))
                    {
                        // Phone number
                        c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                        {
                            r.RelativeItem().Text("الهاتف")
                                .FontSize(11).FontColor(Colors.Grey.Darken1);
                            r.ConstantItem(200).AlignRight()
                                .Text(_o.PhoneNumber)
                                .FontSize(11).SemiBold();
                        });

                        c.Item().Height(1).Background(Colors.Grey.Lighten3);
                    }
                    // Address
                    c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                    {
                        r.RelativeItem().Text("العنوان")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(200).AlignRight()
                            .Text(_o.Address)
                            .FontSize(11).SemiBold();
                    });

                    c.Item().Height(1).Background(Colors.Grey.Lighten3);
                    // Delivery method
                    c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                    {
                        r.RelativeItem().Text("طريقة الشحن")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(200).AlignRight()
                            .Text(_o.DeliveryMethod)
                            .FontSize(11).SemiBold();
                    });

                    c.Item().Height(1).Background(Colors.Grey.Lighten3);
                    // Payment method
                    c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                    {
                        r.RelativeItem().Text("طريقة الدفع")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(200).AlignRight()
                            .Text(_o.PaymentMethod)
                            .FontSize(11).SemiBold();
                    });

                    // Coupon code (if exists)
                    if (!string.IsNullOrWhiteSpace(_o.CouponCode))
                    {
                        c.Item().Height(1).Background(Colors.Grey.Lighten3);

                        c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                        {
                            r.RelativeItem().Text("كود الكوبون")
                                .FontSize(11).FontColor(Colors.Grey.Darken1);
                            r.ConstantItem(200).AlignRight().Container()
                                .Background("#0085fe")
                                .PaddingVertical(4)
                                .PaddingHorizontal(8)
                                .Text(_o.CouponCode)
                                .FontSize(10)
                                .SemiBold()
                                .FontColor(Colors.White);
                        });
                    }

                    // Ship date (if exists)
                    if (_o.ShipDate.HasValue)
                    {
                        c.Item().Height(1).Background(Colors.Grey.Lighten3);

                        c.Item().PaddingVertical(8).PaddingHorizontal(15).Row(r =>
                        {
                            r.RelativeItem().Text("تاريخ الشحن")
                                .FontSize(11).FontColor(Colors.Grey.Darken1);
                            r.ConstantItem(200).AlignRight()
                                .Text(_o.ShipDate.Value.ToString("dd/MM/yyyy"))
                                .FontSize(11).SemiBold();
                        });
                    }
                });
            });
        }



        private void ComposeItemsTable(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().PaddingBottom(10).Text("🛍️ تفاصيل الأصناف")
                    .FontSize(16)
                    .SemiBold()
                    .FontColor("#0085fe");

                col.Item().Card().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(5);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1.5f);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellHeader).AlignCenter().Text("المنتج").SemiBold().FontColor(Colors.White);
                        header.Cell().Element(CellHeader).AlignCenter().Text("سعر الوحدة").SemiBold().FontColor(Colors.White);
                        header.Cell().Element(CellHeader).AlignCenter().Text("الكمية").SemiBold().FontColor(Colors.White);
                        header.Cell().Element(CellHeader).AlignCenter().Text("الإجمالي").SemiBold().FontColor(Colors.White);
                    });

                    foreach (var (item, idx) in _o.Items.Select((x, i) => (x, i)))
                    {
                        var isEven = idx % 2 == 0;
                        var bgColor = isEven ? Colors.White : Colors.Grey.Lighten5;

                        table.Cell().Element(c => CellBody(c, bgColor)).Column(itemCol =>
                        {
                            itemCol.Item().Text(item.ProductName)
                                .FontSize(11).SemiBold();

                            if (item.DiscountedPrice < item.OriginalPrice)
                            {
                                itemCol.Item().Text($"السعر الأصلي: {FormatMoney(item.OriginalPrice)}")
                                    .FontSize(9)
                                    .FontColor(Colors.Red.Medium)
                                    .Strikethrough();
                            }
                        });

                        table.Cell().Element(c => CellBody(c, bgColor)).AlignCenter()
                            .Text(FormatMoney(item.DiscountedPrice))
                            .FontSize(11);

                        table.Cell().Element(c => CellBody(c, bgColor)).AlignCenter()
                            .Container()
                            .Background("#0085fe30")
                            .PaddingVertical(4)
                            .PaddingHorizontal(8)
                            .Text(item.Quantity.ToString())
                            .FontSize(11)
                            .SemiBold()
                            .FontColor("#0085fe");

                        table.Cell().Element(c => CellBody(c, bgColor)).AlignCenter()
                            .Text(FormatMoney(item.TotalPrice))
                            .FontSize(11)
                            .SemiBold()
                            .FontColor(Colors.Green.Darken1);
                    }
                });
            });

            static IContainer CellHeader(IContainer c) => c
                .Background("#0085fe")
                .PaddingVertical(10)
                .PaddingHorizontal(8);

            static IContainer CellBody(IContainer c, Color backgroundColor) => c
                .Background(backgroundColor)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten3)
                .PaddingVertical(8)
                .PaddingHorizontal(8);
        }

        private void ComposeTotalsCard(IContainer container)
        {
            container.Card("#0085fe20").Column(c =>
            {
                c.Item().PaddingBottom(12).Text("💰 ملخص الفاتورة")
                    .FontSize(14)
                    .SemiBold()
                    .FontColor("#0085fe");

                c.Spacing(8);

                // السعر قبل الخصم
                c.Item().Row(r =>
                {
                    r.RelativeItem().Text("السعر قبل الخصم:")
                        .FontSize(11)
                        .FontColor(Colors.Grey.Darken1);
                    r.ConstantItem(120).AlignRight()
                        .Text(FormatMoney(_o.PriceBeforeDiscount))
                        .FontSize(11);
                });

                // السعر بعد الخصم
                c.Item().Row(r =>
                {
                    r.RelativeItem().Text("السعر بعد الخصم:")
                        .FontSize(11)
                        .FontColor(Colors.Grey.Darken1);
                    r.ConstantItem(120).AlignRight()
                        .Text(FormatMoney(_o.PriceAfterDiscount))
                        .FontSize(11);
                });

                // الخصم
                if (_o.DiscountValue.HasValue && _o.DiscountValue.Value > 0)
                {
                    c.Item().Row(r =>
                    {
                        r.RelativeItem().Text("الخصم:")
                            .FontSize(11)
                            .FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(120).AlignRight()
                            .Text("- " + FormatMoney(_o.DiscountValue.Value))
                            .FontSize(11)
                            .FontColor(Colors.Red.Medium)
                            .SemiBold();
                    });
                }
                else
                {
                    c.Item().Row(r =>
                    {
                        r.RelativeItem().Text("الخصم:")
                            .FontSize(11)
                            .FontColor(Colors.Grey.Darken1);
                        r.ConstantItem(120).AlignRight()
                            .Text("لا يوجد خصم")
                            .FontSize(11)
                            .FontColor(Colors.Grey.Darken1);
                    });
                }

                // الضريبة
                c.Item().Row(r =>
                {
                    r.RelativeItem().Text("الضريبة:")
                        .FontSize(11)
                        .FontColor(Colors.Grey.Darken1);
                    r.ConstantItem(120).AlignRight()
                        .Text(FormatMoney(_o.TaxAmount))
                        .FontSize(11);
                });

                // التوصيل
                c.Item().Row(r =>
                {
                    r.RelativeItem().Text("التوصيل:")
                        .FontSize(11)
                        .FontColor(Colors.Grey.Darken1);
                    r.ConstantItem(120).AlignRight()
                        .Text(FormatMoney(_o.DeliveryPrice))
                        .FontSize(11);
                });

                // خط فاصل
                c.Item().PaddingVertical(8).Container()
                    .Height(2)
                    .Background(Colors.Grey.Lighten2);

                // السعر الكلي
                var total = _o.FinalPrice > 0
                    ? _o.FinalPrice
                    : _o.PriceAfterDiscount + _o.TaxAmount + _o.DeliveryPrice;

                c.Item().Container()
                    .Background("#0085fe")
                    .PaddingVertical(12)
                    .PaddingHorizontal(15)
                    .Row(r =>
                    {
                        r.RelativeItem().Text("السعر الكلي:")
                            .FontSize(14)
                            .SemiBold()
                            .FontColor(Colors.White);
                        r.ConstantItem(120).AlignRight()
                            .Text(FormatMoney(total))
                            .FontSize(16)
                            .SemiBold()
                            .FontColor(Colors.White);
                    });

                // حالة الدفع
                c.Item().PaddingTop(10).Row(r =>
                {
                    r.RelativeItem().Text("حالة الدفع:")
                        .FontSize(11)
                        .FontColor(Colors.Grey.Darken1);
                    r.ConstantItem(120).AlignRight().Container()
                        .Background(_o.IsPaid ? Colors.Green.Medium : Colors.Orange.Medium)
                        .PaddingVertical(4)
                        .PaddingHorizontal(12)
                        .Text(_o.IsPaid ? "✅ مدفوع" : "⏳ غير مدفوع")
                        .FontSize(10)
                        .SemiBold()
                        .FontColor(Colors.White);
                });
            });
        }

        private void ComposeNotes(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().PaddingBottom(10).Text("📋 ملاحظات مهمة")
                    .FontSize(16)
                    .SemiBold()
                    .FontColor("#0085fe");

                col.Item().Card().Column(c =>
                {
                    c.Item().PaddingHorizontal(4).Text(
                        "• يرجى التأكد من مراجعة الأصناف قبل التسليم\n" +
                        "• في حال وجود أي مشكلة، يرجى التواصل معنا خلال 24 ساعة\n" +
                        "• احتفظ بهذه الفاتورة كإثبات للعملية")
                        .FontSize(10)
                        .LineHeight(1.6f)
                        .FontColor(Colors.Grey.Darken2);
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.PaddingTop(20).Row(r =>
            {
                r.RelativeItem().AlignLeft().Column(leftCol =>
                {
                    leftCol.Item().Text("شكراً لتسوقك معنا! 💙")
                        .FontSize(12)
                        .SemiBold()
                        .FontColor("#0085fe");

                    leftCol.Item().Text($"تاريخ الإنشاء: {DateTime.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);
                });

                r.ConstantItem(150).AlignRight().Container()
                    .Background(Colors.Grey.Lighten4)
                    .Border(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .PaddingVertical(6)
                    .PaddingHorizontal(12)
                    .Text(txt =>
                    {
                        txt.DefaultTextStyle(x => x.FontColor(Colors.Grey.Darken1));
                        txt.Span("صفحة ").FontSize(10);
                        txt.CurrentPageNumber().FontSize(10).SemiBold();
                        txt.Span(" من ").FontSize(10);
                        txt.TotalPages().FontSize(10).SemiBold();
                    });
            });
        }

        private string FormatMoney(decimal value) =>
            string.Format(CultureInfo.InvariantCulture, "{0:N2} ريال", value);

        private static string GetStatusText(OrderStatus status) =>
            status switch
            {
                OrderStatus.Pending => "⏳ قيد المراجعة",
                OrderStatus.Processing => "🔄 جاري التجهيز",
                OrderStatus.Shipped => "🚚 تم الشحن",
                OrderStatus.Delivered => "✅ مكتمل",
                OrderStatus.Cancelled => "❌ ملغي",
                _ => status.ToString()
            };
    }
}
#endregion
