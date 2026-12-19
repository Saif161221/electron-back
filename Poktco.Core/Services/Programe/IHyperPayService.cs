using Poktco.Core.Common;
using Poktco.Core.DTOs.Payment;
using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IHyperPayService
    {
        Task<CheckoutResponse> CreateCheckoutAsync(Order order, string paymentMethod, AppUser user, Address address);
        Task<ApiResponse<PaymentStatusResult>> GetPaymentStatusAsync(string resourcePath);
        Task<bool> IsPaid(int orderId);
    }
}
