using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Order;
using Poktco.Core.DTOs.Payment;
using Poktco.Core.Enums;
using Poktco.Core.Helpers;
using Poktco.Core.Models.Entites;
using Poktco.Core.Models.Identity;
using Poktco.Core.Services;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class OrderService : IOrderService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderService> _logger;
        private readonly IEmailService _emailService;
        private readonly IHyperPayService _hyperPayService;
        private readonly UserManager<AppUser> _userManager;

        public OrderService(StoreContext context, IMapper mapper, ILogger<OrderService> logger
            , IEmailService emailService
            , IHyperPayService hyperPayService
            , UserManager<AppUser> userManager)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _emailService = emailService;
            _hyperPayService = hyperPayService;
            _userManager = userManager;
        }



        public async Task<ApiResponse<CheckoutResponse>> CreateOrderAsync(CreateOrderDto dto, string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
                var nowInSaudi = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saTimeZone);

                int? addressId = null;
                Address? address = null;
                PhoneNumber? phone = null;

                if (!dto.AddressId.HasValue)
                {
                    address = await _context.Addresses
                        .Where(a => a.UserId == userId && a.IsPrimary)
                        .FirstOrDefaultAsync();

                    if (address == null)
                        return new ApiResponse<CheckoutResponse>(400, "برجاء إدخال العنوان أو تعيين عنوان أساسي في ملفك الشخصي.");

                    addressId = address.Id;
                }
                else
                {
                    address = await _context.Addresses
                        .FirstOrDefaultAsync(a => a.Id == dto.AddressId && a.UserId == userId);

                    if (address == null)
                        return new ApiResponse<CheckoutResponse>(400, "العنوان غير موجود أو لا يخص المستخدم.");

                    addressId = address.Id;
                }

                phone = await _context.PhoneNumbers.FirstOrDefaultAsync(p => p.UserId == userId && p.IsPrimary);

                if (phone == null)
                    return new ApiResponse<CheckoutResponse>(400, "برجاء إدخال رقم هاتف أساسي في ملفك الشخصي.");

                // التحقق من طريقة التوصيل
                var isValidDeliveryMethod = await _context.DeliveryMethods
                    .AnyAsync(d => d.Id == dto.DeliveryMethodId);

                if (!isValidDeliveryMethod)
                    return new ApiResponse<CheckoutResponse>(400, "برجاء إدخال طريقة توصيل صحيحة.");

                // جلب طريقة التوصيل لأخذ السعر (Snapshot)
                var deliveryMethod = await _context.DeliveryMethods
                    .AsNoTracking()
                    .FirstAsync(d => d.Id == dto.DeliveryMethodId);

                var cart = await _context.Carts
                    .Include(c => c.Items)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p.Images)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.Items.Any())
                    return new ApiResponse<CheckoutResponse>(400, "سلة المشتريات فارغة");

                var orderItems = new List<OrderItem>();
                decimal subtotal = 0;

                foreach (var item in cart.Items)
                {
                    var product = item.Product;

                    if (product == null)
                        return new ApiResponse<CheckoutResponse>(400, $"المنتج غير موجود في الكارت: {item.ProductId.ToString()}");

                    if (product.StockQuantity < item.Quantity)
                        return new ApiResponse<CheckoutResponse>(400, $"الكمية غير متاحة للمنتج: {product.Name}");

                    var discountedPrice = product.GetLiveDiscountedPrice();

                    var orderItem = new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        OriginalPrice = product.Price,
                        DiscountedPrice = discountedPrice,
                        //ProductNameSnapshot = item.ProductNameSnapshot,
                        //ProductImageSnapshot = item.ProductImageSnapshot
                        ProductNameSnapshot = product.Name ?? string.Empty,
                        ProductImageSnapshot = product.Images?.FirstOrDefault()?.ImageLink ?? string.Empty
                    };


                    subtotal += orderItem.TotalPrice;
                    orderItems.Add(orderItem);

                    product.StockQuantity -= item.Quantity;
                    product.RealSoldCount += item.Quantity;
                }

                Coupon? coupon = null;
                decimal discountAmount = 0;

                if (!string.IsNullOrWhiteSpace(dto.CouponId))
                {
                    coupon = await _context.Coupons
                        .FirstOrDefaultAsync(c => c.Code == dto.CouponId && c.IsActive);

                    if (coupon == null || coupon.ValidTo < nowInSaudi || coupon.ValidFrom > nowInSaudi)
                        return new ApiResponse<CheckoutResponse>(400, "الكوبون غير صالح أو منتهي.");

                    if (coupon.MaxUsage.HasValue && coupon.UsageCount >= coupon.MaxUsage)
                        return new ApiResponse<CheckoutResponse>(400, "تم استخدام الكوبون الحد الأقصى من المرات.");

                    var alreadyUsed = await _context.UserCoupons
                         .AnyAsync(uc => uc.UserId == userId && uc.CouponId == coupon.Id);

                    if (alreadyUsed)
                        return new ApiResponse<CheckoutResponse>(403, "لا يمكنك استخدام نفس الكوبون أكثر من مرة.");
                    discountAmount = coupon.DiscountType == DiscountType.Percentage
                        ? subtotal * (coupon.DiscountValue / 100)
                        : coupon.DiscountValue;

                    if (discountAmount > subtotal)
                        discountAmount = subtotal;

                    coupon.UsageCount++;

                    _context.UserCoupons.Add(new UserCoupon
                    {
                        UserId = userId,
                        CouponId = coupon.Id,
                        UsedAt = nowInSaudi
                    });
                }

                var totalAmount = subtotal - discountAmount;

                subtotal = Math.Max(subtotal, 0);             // Price Before Discount
                discountAmount = Math.Max(discountAmount, 0); // Discount Amount
                totalAmount = Math.Max(totalAmount, 0);       // Price After Discount
                //decimal taxAmount = totalAmount * 0.15m;      // Claculating tax price
                decimal taxAmount = totalAmount - (totalAmount / 1.15m);      // Claculating tax price
                decimal deliveryPrice = deliveryMethod.Price; // Claculating delivery price
                decimal finalPrice = totalAmount + deliveryPrice; // Claculating final price = totalAmount + taxAmount + deliveryPrice

                var order = new Order
                {
                    UserId = userId,
                    AddressId = address.Id,
                    PhoneNumberId = phone.Id,
                    PhoneNumberSnapshot = phone.Number,
                    AddressStreetSnapshot = address.Street,
                    AddressCitySnapshot = address.City,
                    AddressCountrySnapshot = address.Country,
                    CouponId = coupon?.Id,
                    DeliveryMethodId = dto.DeliveryMethodId,

                    PaymentMethod = dto.PaymentMethod,
                    PaymentStatus = PaymentStatus.Pending, // Initial status before payment
                    SubTotalAmount = subtotal,             // السعر الأصلي (قبل الخصم)
                    DiscountAmount = discountAmount,       // قيمة الخصم
                    TotalAmount = totalAmount,             // السعر بعد الخصم
                    TaxAmount = taxAmount,                 // الضريبة 15% من بعد الخصم
                    DeliveryPrice = deliveryPrice,         // من جدول DeliveryMethod
                    FinalPrice = finalPrice,               // النهائي = بعد الخصم + الضريبة + التوصيل

                    Items = orderItems,
                    OrderDate = nowInSaudi,
                    CreatedAt = nowInSaudi,
                };

                _context.Orders.Add(order);
                _context.CartItems.RemoveRange(cart.Items);
                _context.Carts.Remove(cart);

                await _context.SaveChangesAsync();

                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    //var pdfBytes = OrderPdfGenerator.Generate(order, user);
                    //await _emailService.SendOrderConfirmationAsync(user, order, pdfBytes);
                    await _emailService.SendOrderConfirmationAsync(user, order, null);

                }
                else
                {
                    _logger.LogWarning($"User with ID {userId} not found for order confirmation email.");
                }

                if (!string.Equals(dto.PaymentMethod.ToString(), "CashOnDelivery", StringComparison.OrdinalIgnoreCase))
                {
                    var checkout = await _hyperPayService.CreateCheckoutAsync(order, dto.PaymentMethod.ToString(), user, address);

                    order.PaymentStatus = PaymentStatus.Pending;

                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return new ApiResponse<CheckoutResponse>(200, "تم إنشاء الطلب", checkout);
                }
                else
                {
                    dto.PaymentMethod = PaymentMethod.CashOnDelivery;
                    order.PaymentStatus = PaymentStatus.Pending;

                    _context.Orders.Update(order);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return new ApiResponse<CheckoutResponse>(200, "تم إنشاء الطلب", null);
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء الطلب");
                return new ApiResponse<CheckoutResponse>(500, "حدث خطأ أثناء إنشاء الطلب");
            }
        }

        //public async Task<ApiResponse<List<OrderDto>>> GetUserOrdersAsync(string userId)
        //{
        //    try
        //    {


        //        var orders = await _context.Orders
        //         .Where(o => o.UserId == userId)
        //         .Include(o => o.Items)
        //             .ThenInclude(i => i.Product)
        //                 .ThenInclude(p => p.Images)
        //         .Include(o => o.Coupon)
        //         .Include(o => o.DeliveryMethod)
        //         .OrderByDescending(o => o.OrderDate)
        //         .Include(o => o.Address)
        //         .Include(o => o.PhoneNumber)
        //         .Include(o => o.User)
        //         .Include(o => o.Payment)
        //         .AsSplitQuery()
        //         .ToListAsync();


        //        var result = _mapper.Map<List<OrderDto>>(orders);
        //        foreach (var item in result)
        //        {
        //            item.IsPaid = await _hyperPayService.IsPaid(item.Id);

        //        }
        //        return new ApiResponse<List<OrderDto>>(200, "تم تحميل الطلبات بنجاح", result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "خطأ أثناء تحميل الطلبات الخاصة بالمستخدم");
        //        return new ApiResponse<List<OrderDto>>(500, "حدث خطأ أثناء تحميل الطلبات");
        //    }
        //}


        public async Task<ApiResponse<PaginatedResult<OrderDto>>> GetUserOrdersAsync(string userId, OrderQueryOptions options)
        {
            try
            {
                var query = _context.Orders
                    .Where(o => o.UserId == userId)
                    .Include(o => o.Items)
                        .ThenInclude(i => i.Product)
                            .ThenInclude(p => p.Images)
                    .Include(o => o.Coupon)
                    .Include(o => o.DeliveryMethod)
                    .Include(o => o.Address)
                    .Include(o => o.PhoneNumber)
                    .Include(o => o.User)
                    .Include(o => o.Payment)
                    .AsQueryable();

                // search filter
                if (!string.IsNullOrWhiteSpace(options.Search))
                {
                    query = query.Where(o =>
                        o.Coupon != null && o.Coupon.Code.Contains(options.Search) ||
                        o.Id.ToString().Contains(options.Search)
                    );
                }

                // order payment method filter
                if (options.PaymentMethod.HasValue)
                {
                    var pm = options.PaymentMethod.Value;
                    query = query.Where(o =>
                        (o.Payment != null && o.Payment.Method == pm) ||
                        (o.Payment == null && o.PaymentMethod == pm)
                    );
                }

                // order payment status filter
                if (options.IsPaid.HasValue)
                {
                    bool paid = options.IsPaid.Value;
                    query = query.Where(o => (o.PaymentStatus == PaymentStatus.Paid) == paid);
                }

                // Order Status Filter
                if (options.Status.HasValue)
                {
                    var status = options.Status.Value;
                    query = query.Where(o => o.Status == status);
                }

                // StartDate 
                if (options.StartDate.HasValue)
                {
                    query = query.Where(o => o.OrderDate >= options.StartDate.Value);
                }

                // EndDate
                if (options.EndDate.HasValue)
                {
                    var endDateExclusive = options.EndDate.Value.AddDays(1);
                    query = query.Where(o => o.OrderDate < endDateExclusive);
                }

                // Sorting
                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "date" => options.SortDescending ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
                        "total" => options.SortDescending ? query.OrderByDescending(o => o.TotalAmount) : query.OrderBy(o => o.TotalAmount),
                        _ => options.SortDescending ? query.OrderByDescending(o => o.Id) : query.OrderBy(o => o.Id)
                    };
                }
                else
                {
                    query = query.OrderByDescending(o => o.OrderDate); // Default sorting
                }

                //  Pagination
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
                    dto.IsPaid = await _hyperPayService.IsPaid(dto.Id);
                    dtoList.Add(dto);
                }

                var paginatedResult = new PaginatedResult<OrderDto>(dtoList, totalCount, options.PageNumber, options.PageSize);

                return new ApiResponse<PaginatedResult<OrderDto>>(200, "تم تحميل الطلبات بنجاح", paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحميل الطلبات الخاصة بالمستخدم");
                return new ApiResponse<PaginatedResult<OrderDto>>(500, "حدث خطأ أثناء تحميل الطلبات");
            }
        }

        public async Task<ApiResponse<OrderDetailsDto>> GetOrderDetailsAsync(int orderId, string userId)
        {
            try
            {
                var order = await _context.Orders
                    .Where(o => o.Id == orderId && o.UserId == userId)
                    .Include(o => o.Items)
                    .Include(o => o.Coupon)
                    .Include(o => o.DeliveryMethod)
                    .Include(o => o.Address)
                    .Include(o => o.PhoneNumber)
                    .Include(o => o.User)
                    .Include(o => o.Payment)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync();

                if (order == null)
                    return new ApiResponse<OrderDetailsDto>(404, "الطلب غير موجود");

                var result = _mapper.Map<OrderDetailsDto>(order);
                result.IsPaid = await _hyperPayService.IsPaid(order.Id);
                return new ApiResponse<OrderDetailsDto>(200, "تم تحميل تفاصيل الطلب بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحميل تفاصيل الطلب");
                return new ApiResponse<OrderDetailsDto>(500, "حدث خطأ أثناء تحميل تفاصيل الطلب");
            }
        }
    }
}
