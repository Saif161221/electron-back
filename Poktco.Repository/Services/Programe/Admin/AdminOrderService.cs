using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.Enums;
using Poktco.Core.Services.Programe;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminOrderService : IAdminOrderService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminOrderService> _logger;
        private readonly IHyperPayService _hyperPayService;

        public AdminOrderService(StoreContext context, IMapper mapper, ILogger<AdminOrderService> logger
            ,IHyperPayService hyperPayService)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _hyperPayService = hyperPayService;
        }

        #region Getall 2
        //public async Task<ApiResponse<PaginatedResult<OrderDto>>> GetAllOrdersAsync(OrderQueryOptions options)
        //{
        //    try
        //    {
        //        var query = _context.Orders
        //            .Include(o => o.Items)
        //            .Include(o => o.Coupon)
        //            .Include(o => o.User)
        //            .Include(o => o.Address)
        //            .Include(o => o.PhoneNumber)
        //            .Include(o => o.DeliveryMethod)
        //            .Include(o => o.Payment)
        //            .AsQueryable();

        //        // فلترة بالبحث
        //        if (!string.IsNullOrWhiteSpace(options.Search))
        //        {
        //            query = query.Where(o =>
        //                o.User.FirstName.Contains(options.Search) ||
        //                o.User.LastName.Contains(options.Search) ||
        //                o.User.Email.Contains(options.Search));
        //        }

        //        // فلترة بطريقة الدفع
        //        if (options.PaymentMethod.HasValue)
        //        {
        //            query = query.Where(o => o.Payment.Method == options.PaymentMethod.Value);
        //        }

        //        // ترتيب
        //        if (!string.IsNullOrWhiteSpace(options.SortField))
        //        {
        //            query = options.SortField.ToLower() switch
        //            {
        //                "date" => options.SortDescending
        //                    ? query.OrderByDescending(o => o.OrderDate)
        //                    : query.OrderBy(o => o.OrderDate),

        //                "total" => options.SortDescending
        //                    ? query.OrderByDescending(o => o.TotalAmount)
        //                    : query.OrderBy(o => o.TotalAmount),

        //                _ => options.SortDescending
        //                    ? query.OrderByDescending(o => o.Id)
        //                    : query.OrderBy(o => o.Id)
        //            };
        //        }

        //        var data = await query.AsSplitQuery().ToListAsync();

        //        // تحويل لـ DTO مع حساب IsPaid
        //        var dtoList = new List<OrderDto>();
        //        foreach (var order in data)
        //        {
        //            var dto = _mapper.Map<OrderDto>(order);
        //            dto.IsPaid = await _hyperPayService.IsPaid(order.Id);
        //            dtoList.Add(dto);
        //        }

        //        // فلترة بالـ IsPaid
        //        if (options.IsPaid.HasValue)
        //        {
        //            dtoList = dtoList.Where(o => o.IsPaid == options.IsPaid.Value).ToList();
        //        }

        //        // إعادة حساب العدد بعد الفلاتر
        //        var totalCount = dtoList.Count;

        //        // Pagination
        //        dtoList = dtoList
        //            .Skip((options.PageNumber - 1) * options.PageSize)
        //            .Take(options.PageSize)
        //            .ToList();

        //        var paginatedResult = new PaginatedResult<OrderDto>(dtoList, totalCount, options.PageNumber, options.PageSize);

        //        return new ApiResponse<PaginatedResult<OrderDto>>(200, "تم تحميل الطلبات بنجاح", paginatedResult);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء تحميل كل الطلبات (Admin)");
        //        return new ApiResponse<PaginatedResult<OrderDto>>(500, "حدث خطأ أثناء تحميل الطلبات.");
        //    }
        //} 
        #endregion

        public async Task<ApiResponse<PaginatedResult<OrderDto>>> GetAllOrdersAsync(OrderQueryOptions options)
        {
            try
            {
                var query = _context.Orders
                    .Include(o => o.Items)
                    .Include(o => o.Coupon)
                    .Include(o => o.User)
                    .Include(o => o.Address)
                    .Include(o => o.PhoneNumber)
                    .Include(o => o.DeliveryMethod)
                    .Include(o => o.Payment)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(options.Search))
                {
                    query = query.Where(o =>
                        o.User.FirstName.Contains(options.Search) ||
                        o.User.LastName.Contains(options.Search) ||
                        o.User.Email.Contains(options.Search));
                }

                if (options.PaymentMethod.HasValue)
                {
                    var pm = options.PaymentMethod.Value;
                    query = query.Where(o =>
                        (o.Payment != null && o.Payment.Method == pm) ||
                        (o.Payment == null && o.PaymentMethod == pm)
                    );
                }

                if (options.IsPaid.HasValue)
                {
                    bool paid = options.IsPaid.Value;
                    query = query.Where(o => (o.PaymentStatus == PaymentStatus.Paid) == paid);
                }

                if (options.Status.HasValue)
                {
                    var status = options.Status.Value;
                    query = query.Where(o => o.Status == status);
                }

                if (options.StartDate.HasValue)
                {
                    query = query.Where(o => o.OrderDate >= options.StartDate.Value);
                }

                if (options.EndDate.HasValue)
                {
                    var endDateExclusive = options.EndDate.Value.AddDays(1);
                    query = query.Where(o => o.OrderDate < endDateExclusive);
                }

                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "date" => options.SortDescending ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
                        "total" => options.SortDescending ? query.OrderByDescending(o => o.TotalAmount) : query.OrderBy(o => o.TotalAmount),
                        _ => options.SortDescending ? query.OrderByDescending(o => o.Id) : query.OrderBy(o => o.Id)
                    };
                }

                var totalCount = await query.CountAsync();

                var data = await query
                    .Skip((options.PageNumber - 1) * options.PageSize)
                    .Take(options.PageSize)
                    .AsSplitQuery()
                    .ToListAsync();

                var dtoList = new List<OrderDto>();
                foreach (var order in data)
                {
                    var dto = _mapper.Map<OrderDto>(order);
                    dto.IsPaid = order.PaymentStatus == PaymentStatus.Paid;
                    dtoList.Add(dto);
                }

                var paginatedResult = new PaginatedResult<OrderDto>(dtoList, totalCount, options.PageNumber, options.PageSize);
                return new ApiResponse<PaginatedResult<OrderDto>>(200, "تم تحميل الطلبات بنجاح", paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحميل كل الطلبات (Admin)");
                return new ApiResponse<PaginatedResult<OrderDto>>(500, "حدث خطأ أثناء تحميل الطلبات.");
            }
        }

        public async Task<ApiResponse<OrderDetailsDto>> GetOrderDetailsByIdAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Items)
                    .Include(o => o.Coupon)
                    .Include(o => o.DeliveryMethod)
                    .Include(o => o.Address)
                    .Include(o => o.PhoneNumber)
                    .Include(o => o.User)
                    .Include(o=>o.Payment)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                    return new ApiResponse<OrderDetailsDto>(404, "الطلب غير موجود.");

                var dto = _mapper.Map<OrderDetailsDto>(order);
                dto.IsPaid = await _hyperPayService.IsPaid(orderId);
                return new ApiResponse<OrderDetailsDto>(200, "تم تحميل تفاصيل الطلب بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"خطأ أثناء تحميل تفاصيل الطلب للـ Admin (OrderId: {orderId})");
                return new ApiResponse<OrderDetailsDto>(500, "حدث خطأ أثناء تحميل تفاصيل الطلب.");
            }
        }
        public async Task<ApiResponse<bool>> UpdateOrderStatusAsync(UpdateOrderStatusDto dto)
        {
            try
            {
                var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == dto.OrderId);

                if (order == null)
                    return new ApiResponse<bool>(404, "الطلب غير موجود.");

                order.Status = dto.Status;

                if (dto.Status == OrderStatus.Shipped && order.ShipDate == null)
                {
                    order.ShipDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("تم تحديث حالة الطلب (Id: {OrderId}) إلى {Status}", order.Id, dto.Status);

                return new ApiResponse<bool>(200, "تم تحديث حالة الطلب بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحديث حالة الطلب.");
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث حالة الطلب.");
            }
        }
        public async Task<ApiResponse<bool>> UpdateOrderPaymentStatusAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);

                if (order == null)
                    return new ApiResponse<bool>(404, "الطلب غير موجود.");

                order.PaymentStatus = order.PaymentStatus == PaymentStatus.Paid
                    ? PaymentStatus.Pending
                    : PaymentStatus.Paid;

                await _context.SaveChangesAsync();

                _logger.LogInformation("تم تغيير حالة الدفع للطلب (Id: {OrderId}) إلى {PaymentStatus}", order.Id, order.PaymentStatus);

                return new ApiResponse<bool>(200, "تم تغيير حالة الدفع بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تغيير حالة الدفع للطلب.");
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تغيير حالة الدفع.");
            }
        }



    }
}
