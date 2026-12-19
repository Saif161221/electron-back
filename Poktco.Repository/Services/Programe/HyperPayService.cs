using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using Poktco.Core.DTOs.Payment;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class HyperPayService : IHyperPayService
    {
        
        private readonly HttpClient _client;
        private readonly IConfiguration _config;
        private readonly StoreContext _context;
        private readonly HyperPaySettings _settings;

        public HyperPayService(HttpClient client, IOptions<HyperPaySettings> settings
            ,IConfiguration configuration
            , StoreContext context
            )
        {
            _client = client;
            _config = configuration;
            _context = context;
            _settings = settings.Value;
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _settings.AccessToken);
        }
        private PaymentMethod GetPaymentMethod(string payment)
        {
            PaymentMethod paymentMethod = payment.ToLower() switch
            {
                "mada" =>  PaymentMethod.Mada,
                "visa" =>  PaymentMethod.Visa,
                "master" => PaymentMethod.Master,
                _ => PaymentMethod.CashOnDelivery
            };
            return paymentMethod;
        }
        public async Task<CheckoutResponse> CreateCheckoutAsync(Order order, string paymentMethod, AppUser user, Address address)
        {
            string entityId = paymentMethod.ToLower() switch
            {
                "mada" => _config["HyperPay:Entities:MADA"],
                "visa" => _config["HyperPay:Entities:VISA"],
                "master" => _config["HyperPay:Entities:MASTER"],
                _ => throw new Exception("طريقة الدفع غير مدعومة")
            };

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _config["HyperPay:AccessToken"]);

            var requestData = new Dictionary<string, string>
        {
           { "entityId", entityId},
        { "amount", Math.Round(order.FinalPrice, 0).ToString("0.00", CultureInfo.InvariantCulture) },
        { "currency", "SAR" },
        { "paymentType", "DB" },
        { "merchantTransactionId", order.Id.ToString().PadLeft(8, '0') },// "00000012" },
        { "integrity","true" },

        // Test mode parameters
       // { "testMode", "EXTERNAL" },
        //{ "customParameters[3DS2_enrolled]", "true" },

        // Customer info
        { "customer.email", user.Email },
        { "customer.givenName", user.FirstName},
        { "customer.surname", user.LastName },
        {"customer.phone", user.PhoneNumber },

        // Billing info
        { "billing.street1", address.Street },
        { "billing.city", address.City },
        { "billing.state", "SA-01" },
        { "billing.postcode", address.PostalCode },
        { "billing.country", "SA" }
          };

            var response = await client.PostAsync(
                $"{_config["HyperPay:ApiBaseUrl"]}/v1/checkouts",
                new FormUrlEncodedContent(requestData)
            );

            var json = await response.Content.ReadAsStringAsync();
            var checkoutResponse = JsonConvert.DeserializeObject<HyperPayCheckoutResponse>(json);

            if (checkoutResponse == null || string.IsNullOrEmpty(checkoutResponse.Id))
                throw new Exception("فشل إنشاء الـ checkout مع HyperPay");
            var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
            var nowInSaudi = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saTimeZone);
            // حفظ الدفع في جدول Payments
            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = Math.Round(order.FinalPrice, 0),
                CheckoutId = checkoutResponse.Id,
                TransactionId = order.Id.ToString().PadLeft(8, '0'),
                PaidAt = nowInSaudi,
                Method = GetPaymentMethod(paymentMethod)
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            var checkout = new CheckoutResponse()
            {
                CheckoutId = checkoutResponse.Id,
                Integrity = checkoutResponse.Integrity,
                NonceId = Guid.NewGuid().ToString()
            };
            return checkout;
        }
        public async Task<ApiResponse<PaymentStatusResult>> GetPaymentStatusAsync(string resourcePath)
        {
             
           
            if (string.IsNullOrEmpty(resourcePath))
                return new ApiResponse<PaymentStatusResult>(400,"resourcePath is required");

            // أكّد أنه يبدأ بـ "/v1/checkouts/"
            if (!resourcePath.StartsWith("/v1/checkouts/"))
                return new ApiResponse<PaymentStatusResult>(400, "Invalid resourcePath");

            var segments = resourcePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var checkoutId = segments.Length >= 3 ? segments[2] : null;

            if (string.IsNullOrEmpty(checkoutId))
                return new ApiResponse<PaymentStatusResult>(400, "Invalid resourcePath - checkoutId not found");
            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.CheckoutId == checkoutId);
            string entityId = payment.Method.ToString().ToLower() switch
            {
                "mada" => _config["HyperPay:Entities:MADA"],
                "visa" => _config["HyperPay:Entities:VISA"],
                "master" => _config["HyperPay:Entities:MASTER"],
                _ => throw new Exception("طريقة الدفع غير مدعومة")
            };
            var url = $"https://eu-prod.oppwa.com{resourcePath}?entityId={entityId}";

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _config["HyperPay:AccessToken"]);

            var response = await client.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return new ApiResponse<PaymentStatusResult>(400, $"{json}");

            var paymentStatus = JsonConvert.DeserializeObject<HyperPayPaymentStatusResponse>(json);

            // تقدر تعدل حسب نتيجة الدفع
            var isPaid = paymentStatus.Result.Code == "000.000.000" || paymentStatus.Result.Code == "000.100.110";
            if (isPaid == true)
            {
                if (payment != null)
                {
                    payment.PaidAt = DateTime.UtcNow;
                    _context.Payments.Update(payment);

                    var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == payment.OrderId);
                    if (order != null)
                    {
                        order.PaymentStatus = PaymentStatus.Paid;
                        _context.Orders.Update(order);
                    }

                    await _context.SaveChangesAsync();
                }
                return new ApiResponse<PaymentStatusResult>(200,$"{paymentStatus.Result.Description}", new PaymentStatusResult()
                {
                    Code = paymentStatus.Result.Code,
                    Description = paymentStatus.Result.Description,
                    IsPaid = isPaid
                });
            }
            return new ApiResponse<PaymentStatusResult>(400, $"{paymentStatus.Result.Description}", new PaymentStatusResult()
            {
                Code = paymentStatus.Result.Code,
                Description = paymentStatus.Result.Description,
                IsPaid = isPaid
            });
        }

        public async Task<bool> IsPaid(int orderId)
        {
            var paymentOrder = await _context.Set<Payment>()
                .Include(x => x.Order)
                .Where(x => x.OrderId ==  orderId)
                .FirstOrDefaultAsync();
            if (paymentOrder != null)
            {
                if (paymentOrder.Order.PaymentStatus == PaymentStatus.Paid)
                    return true;
                else
                 return false;
                
            }
            return false;
        }

    }

}

