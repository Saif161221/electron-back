using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Poktco.Core.Helpers
{
    public static class OrderPdfGenerator
    {
        public static byte[] Generate(Order order, AppUser user)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);



                    page.Content().Column(col =>
                    {
                        // Logo
                        //var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", "PDF", "Logo.jpeg");

                        //var imageDescriptor = QuestPDF.Infrastructure.Image.FromFile(logoPath);

                        //col.Item().Element(container =>
                        //{
                        //    container
                        //        .AlignCenter()
                        //        .PaddingBottom(10)
                        //        .Height(50)
                        //        .Width(100)
                        //        .Image(imageDescriptor); 
                        //});









                        // Title
                        col.Item().Element(container =>
                        {
                            container
                                .PaddingBottom(20)
                                .AlignCenter()
                                .Text("Order Receipt")
                                    .FontSize(24)
                                    .Bold()
                                    .FontColor(Colors.Blue.Medium);
                        });

                        // Customer Info
                        col.Item().Element(container =>
                        {
                            container
                                .PaddingBottom(5)
                                .Column(info =>
                                {
                                    info.Item().Element(e =>
                                        e.PaddingBottom(5)
                                         .Text($"Customer Name: {user?.FirstName ?? "Unknown"} {user?.LastName ?? ""}")
                                         .FontSize(12)
                                    );

                                    info.Item().Element(e =>
                                        e.PaddingBottom(5)
                                         .Text($"Email: {user?.Email ?? "Not Available"}")
                                         .FontSize(12)
                                    );

                                    info.Item().Element(e =>
                                        e.PaddingBottom(5)
                                         .Text($"Address: {order.AddressStreetSnapshot}, {order.AddressCitySnapshot}, {order.AddressCountrySnapshot}")
                                         .FontSize(12)
                                    );

                                    info.Item().Element(e =>
                                        e.PaddingBottom(5)
                                         .Text($"Phone Number: {order.PhoneNumberSnapshot}")
                                         .FontSize(12)
                                    );
                                });
                        });

                        // Separator
                        col.Item().Element(container =>
                            container
                                .PaddingVertical(10)
                                .LineHorizontal(1)
                                .LineColor(Colors.Grey.Lighten2)
                        );

                        // Order Info
                        col.Item().Element(container =>
                        {
                            container
                                .PaddingBottom(1)
                                .Column(orderInfo =>
                                {
                                    orderInfo.Item().Element(e =>
                                        e.PaddingBottom(5)
                                         .Text($"Order ID: {order.Id}")
                                         .FontSize(12)
                                    );

                                    orderInfo.Item().Element(e =>
                                        e.PaddingBottom(5)
                                         .Text($"Order Date: {order.OrderDate:yyyy/MM/dd - HH:mm}")
                                         .FontSize(12)
                                    );
                                });
                        });

                        // Products Table
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(5);  // Product Name
                                columns.RelativeColumn(2);  // Quantity
                                columns.RelativeColumn(3);  // Total Price
                            });

                            // Header Row
                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Product").Bold().FontColor(Colors.Blue.Medium);
                                header.Cell().Element(CellStyle).AlignCenter().Text("Qty").Bold().FontColor(Colors.Blue.Medium);
                                header.Cell().Element(CellStyle).AlignRight().Text("Price (﷼)").Bold().FontColor(Colors.Blue.Medium);
                            });

                            // Data Rows
                            foreach (var item in order.Items)
                            {
                                table.Cell().Element(CellStyle).Text(item.ProductNameSnapshot);
                                table.Cell().Element(CellStyle).AlignCenter().Text(item.Quantity.ToString());
                                table.Cell().Element(CellStyle).AlignRight().Text($"{item.TotalPrice:N2} ﷼");
                            }

                            // Local function for consistent styling
                            static IContainer CellStyle(IContainer container) =>
                                container
                                    .PaddingVertical(10)
                                    .PaddingHorizontal(2)
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Lighten3);
                        });

                        // Total
                        col.Item().Element(container =>
                            container
                                .PaddingTop(20)
                                .PaddingBottom(10)
                                .PaddingHorizontal(10)
                                .Background(Colors.Grey.Lighten3)
                                .Border(1)
                                .BorderColor(Colors.Grey.Darken1)
                                .AlignCenter()
                                .Height(40)
                                .AlignMiddle()
                                .Text($" Total ➤ {order.TotalAmount:N2} ﷼")
                                    .FontSize(14)
                                    .Bold()
                                    .FontColor(Colors.Blue.Darken2)
                        );
                    });
                });
            });

            return document.GeneratePdf();
        }
    }

}
