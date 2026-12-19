using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using Poktco.Core.Models.Account;
using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using Poktco.Core.Services;
using System.IO;
using System.Threading.Tasks;

namespace Poktco.Repository.Services
{

    #region Class
    //public class EmailService : IEmailService
    //{
    //    private readonly MailSettings _mailSettings;

    //    public EmailService(IOptions<MailSettings> mailSettings)
    //    {
    //        _mailSettings = mailSettings.Value;
    //    }

    //    public async Task SendOrderConfirmationAsync(AppUser user, Order order, byte[] pdfBytes)
    //    {
    //        // مسار ملف الـ HTML
    //        var htmlPath = Path.Combine("wwwroot", "HTML", "OrderConfirmation.html");
    //        var htmlTemplate = await File.ReadAllTextAsync(htmlPath);

    //        // استبدال القيم داخل الـ template
    //        var emailBody = htmlTemplate
    //            .Replace("{user.FirstName}", user.FirstName)
    //            .Replace("{order.Id}", order.Id.ToString())
    //            .Replace("{order.OrderDate:yyyy/MM/dd}", order.OrderDate.ToString("yyyy/MM/dd"))
    //            .Replace("{order.TotalAmount}", order.TotalAmount.ToString("0.00"))
    //            .Replace("{order.DeliveryPrice}", order.DeliveryPrice.ToString("0.00"))
    //            .Replace("{order.FinalPrice}", order.FinalPrice.ToString("0.00"));

    //        var email = new MimeMessage();
    //        email.From.Add(new MailboxAddress(_mailSettings.DisplayedName, _mailSettings.Email));
    //        email.To.Add(MailboxAddress.Parse(user.Email));
    //        email.Subject = "تأكيد طلبك من Poktco";

    //        var builder = new BodyBuilder
    //        {
    //            HtmlBody = emailBody
    //        };

    //        // 👇 مش هنضيف الـ PDF كـ attachment 
    //        // لكن لو في المستقبل محتاج تبعته تقدر تفعل الجزء ده:
    //        /*
    //        if (pdfBytes != null)
    //        {
    //            builder.Attachments.Add("OrderReceipt.pdf", pdfBytes, new ContentType("application", "pdf"));
    //        }
    //        */

    //        email.Body = builder.ToMessageBody();

    //        using var smtp = new SmtpClient();
    //        await smtp.ConnectAsync(_mailSettings.SmtpServer, _mailSettings.Port, SecureSocketOptions.StartTls);
    //        await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
    //        await smtp.SendAsync(email);
    //        await smtp.DisconnectAsync(true);
    //    }
    //} 
    #endregion
    public class EmailService : IEmailService
    {
        private readonly MailSettings _mailSettings;

        public EmailService(IOptions<MailSettings> mailSettings)
        {
            _mailSettings = mailSettings.Value;
        }

        public async Task SendOrderConfirmationAsync(AppUser user, Order order, byte[] pdfBytes)
        {
            var htmlPath = Path.Combine("wwwroot", "HTML", "OrderConfirmation.html");
            var htmlTemplate = await File.ReadAllTextAsync(htmlPath);

            // if coupon is applied, calculate discount
            var discountText = order.DiscountAmount > 0
                ? order.DiscountAmount.ToString("0.00")
                : "0.00";

            // replace placeholders in the HTML template
            var emailBody = htmlTemplate
                .Replace("{user.FirstName}", user.FirstName)
                .Replace("{order.Id}", order.Id.ToString())
                .Replace("{order.OrderDate:yyyy/MM/dd}", order.OrderDate.ToString("yyyy/MM/dd"))

                // prices
                .Replace("{order.SubTotalAmount}", order.SubTotalAmount.ToString("0.00"))   // قبل الخصم
                .Replace("{order.Discount}", discountText)                                 // الخصم
                .Replace("{order.TotalAmount}", order.TotalAmount.ToString("0.00"))        // بعد الخصم
                .Replace("{order.TaxAmount}", order.TaxAmount.ToString("0.00"))            // الضريبة
                .Replace("{order.DeliveryPrice}", order.DeliveryPrice.ToString("0.00"))    // التوصيل
                .Replace("{order.FinalPrice}", order.FinalPrice.ToString("0.00"));         // النهائي

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_mailSettings.DisplayedName, _mailSettings.Email));
            email.To.Add(MailboxAddress.Parse(user.Email));
            email.Subject = "تأكيد طلبك من Poktco";

            var builder = new BodyBuilder
            {
                HtmlBody = emailBody
            };

            // تفعيل/تعطيل المرفق حسب الحاجة
            /*
            if (pdfBytes != null)
            {
                builder.Attachments.Add("OrderReceipt.pdf", pdfBytes, new ContentType("application", "pdf"));
            }
            */

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.SmtpServer, _mailSettings.Port, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }
    }

}
