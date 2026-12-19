using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using Poktco.Core.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IOrderService
    {
        Task<ApiResponse<CheckoutResponse>> CreateOrderAsync(CreateOrderDto dto, string userId);
        Task<ApiResponse<PaginatedResult<OrderDto>>> GetUserOrdersAsync(string userId, OrderQueryOptions options);
        Task<ApiResponse<OrderDetailsDto>> GetOrderDetailsAsync(int orderId, string userId);
    }
}
