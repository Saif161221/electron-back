using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Dashboard;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly StoreContext _context;
        private readonly ILogger<AdminDashboardService> _logger;

        public AdminDashboardService(StoreContext context, ILogger<AdminDashboardService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<DashboardCountDto>> GetCountsAsync()
        {
            try
            {
                var dto = new DashboardCountDto
                {
                    UsersCount = await _context.Users.CountAsync(),
                    ProductsCount = await _context.Products.CountAsync(),
                    CategoriesCount = await _context.Categories.CountAsync(),
                    BrandsCount = await _context.Brands.CountAsync(),
                    OrdersCount = await _context.Orders.CountAsync(),
                    BannersCount = await _context.Sliders.CountAsync(),
                    CouponsCount = await _context.Coupons.CountAsync(),
                    DeliveryMethodsCount = await _context.DeliveryMethods.CountAsync(),
                    DiscountedProductsCount = await _context.Products.CountAsync(p => p.Discount != null)
                };

                return new ApiResponse<DashboardCountDto>(200, "تم جلب إحصائيات الداشبورد بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب إحصائيات الداشبورد");
                return new ApiResponse<DashboardCountDto>(500, "حدث خطأ أثناء جلب إحصائيات الداشبورد");
            }
        }

        // اكثر المنتجات مبيعا
        public async Task<ApiResponse<List<TopSellingProductDto>>> GetTopSellingProductsAsync(int top = 10)
        {
            try
            {
                var topProducts = await _context.OrderItems
                    .Include(oi => oi.Product)
                    .GroupBy(oi => new { oi.ProductId, oi.Product.Name })
                    .Select(g => new TopSellingProductDto
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.Name,
                        QuantitySold = g.Sum(x => x.Quantity)
                    })
                    .OrderByDescending(p => p.QuantitySold)
                    .Take(top)
                    .ToListAsync();

                return new ApiResponse<List<TopSellingProductDto>>(200, $"تم جلب أعلى {top} منتجات مبيعًا", topProducts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب المنتجات الأعلى مبيعًا");
                return new ApiResponse<List<TopSellingProductDto>>(500, "حدث خطأ أثناء جلب المنتجات الأعلى مبيعًا");
            }
        }

        public async Task<ApiResponse<List<CouponUsageDto>>> GetCouponUsageStatsAsync()
        {
            try
            {
                var groupedData = await _context.Orders
                    .Where(o => o.CouponId != null)
                    .GroupBy(o => o.CouponId)
                    .Select(g => new
                    {
                        CouponId = g.Key.Value,
                        UsageCount = g.Count()
                    })
                    .ToListAsync(); 


                var couponIds = groupedData.Select(g => g.CouponId).ToList();

                var couponCodes = await _context.Coupons
                    .Where(c => couponIds.Contains(c.Id))
                    .Select(c => new { c.Id, c.Code })
                    .ToListAsync();

                var result = groupedData
                    .Join(couponCodes,
                        usage => usage.CouponId,
                        coupon => coupon.Id,
                        (usage, coupon) => new CouponUsageDto
                        {
                            CouponId = usage.CouponId,
                            CouponCode = coupon.Code,
                            UsageCount = usage.UsageCount
                        })
                    .ToList();

                return new ApiResponse<List<CouponUsageDto>>(200, "تم جلب عدد مرات استخدام الكوبونات", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب إحصائيات استخدام الكوبونات");
                return new ApiResponse<List<CouponUsageDto>>(500, "حدث خطأ أثناء جلب بيانات الكوبونات");
            }
        }



        // عدد الاوردرات كل يوم 
        public async Task<ApiResponse<PaginatedResult<DailySalesDto>>> GetSalesPerDayAsync(QueryOptions options)
        {
            try
            {
                var fromDate = options.StartDate ?? DateTime.UtcNow.AddDays(-30);
                var toDate = options.EndDate ?? DateTime.UtcNow;

                var query = _context.Orders
                    .Where(o => o.CreatedAt.Date >= fromDate.Date && o.CreatedAt.Date <= toDate.Date)
                    .GroupBy(o => o.CreatedAt.Date)
                    .Select(g => new DailySalesDto
                    {
                        Date = g.Key,
                        TotalSales = g.Sum(o => o.TotalAmount)
                    });


                query = options.SortDescending
                    ? query.OrderByDescending(x => x.Date)
                    : query.OrderBy(x => x.Date);


                var totalCount = await query.CountAsync();
                var items = await query
                    .Skip((options.PageNumber - 1) * options.PageSize)
                    .Take(options.PageSize)
                    .ToListAsync();

                var result = new PaginatedResult<DailySalesDto>(items, totalCount, options.PageNumber, options.PageSize);

                return new ApiResponse<PaginatedResult<DailySalesDto>>(200, "تم جلب المبيعات اليومية بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب المبيعات اليومية");
                return new ApiResponse<PaginatedResult<DailySalesDto>>(500, "حدث خطأ أثناء جلب بيانات المبيعات اليومية");
            }
        }

        public async Task<ApiResponse<List<LowStockProductDto>>> GetLowStockProductsAsync(int LowStock = 20)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.StockQuantity <= LowStock)
                    .Select(p => new LowStockProductDto
                    {
                        ProductId = p.Id,
                        Name = p.Name,
                        StockQuantity = p.StockQuantity
                    })
                    .ToListAsync();

                return new ApiResponse<List<LowStockProductDto>>(200, $"تم جلب المنتجات التي مخزونها أقل من أو يساوي {LowStock}", products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب المنتجات منخفضة المخزون");
                return new ApiResponse<List<LowStockProductDto>>(500, "حدث خطأ أثناء معالجة الطلب");
            }
        }


    }
}
