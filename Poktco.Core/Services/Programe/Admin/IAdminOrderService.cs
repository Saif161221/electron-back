using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminOrderService
    {
        Task<ApiResponse<PaginatedResult<OrderDto>>> GetAllOrdersAsync(OrderQueryOptions options);
        Task<ApiResponse<OrderDetailsDto>> GetOrderDetailsByIdAsync(int orderId);
        Task<ApiResponse<bool>> UpdateOrderStatusAsync(UpdateOrderStatusDto dto);
        Task<ApiResponse<bool>> UpdateOrderPaymentStatusAsync(int orderId);

    }
}
