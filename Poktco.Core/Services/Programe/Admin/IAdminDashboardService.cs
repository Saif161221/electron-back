using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminDashboardService
    {
        Task<ApiResponse<DashboardCountDto>> GetCountsAsync();
        Task<ApiResponse<List<TopSellingProductDto>>> GetTopSellingProductsAsync(int top = 10);
        Task<ApiResponse<List<CouponUsageDto>>> GetCouponUsageStatsAsync();
        Task<ApiResponse<PaginatedResult<DailySalesDto>>> GetSalesPerDayAsync(QueryOptions options);
        Task<ApiResponse<List<LowStockProductDto>>> GetLowStockProductsAsync(int LowStock = 20);


    }
}
