using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.DTOs.Users;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe.user;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe.User
{
    public class UserCouponService : IUserCouponService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserCouponService> _logger;

        public UserCouponService(StoreContext context, IMapper mapper, ILogger<UserCouponService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<List<CouponDto>>> GetAvailableCouponsAsync()
        {
            try
            {
                var now = DateTime.UtcNow;

                var coupons = await _context.Coupons
                    .Where(c => c.IsActive &&
                                c.ValidFrom <= now &&
                                c.ValidTo >= now &&
                                (c.MaxUsage == null || c.UsageCount < c.MaxUsage))
                    .ToListAsync();

                var result = _mapper.Map<List<CouponDto>>(coupons);

                _logger.LogInformation("تم استرجاع {Count} من الكوبونات المتاحة", result.Count);
                return new ApiResponse<List<CouponDto>>(200, "تم استرجاع الكوبونات المتاحة بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع الكوبونات المتاحة");
                return new ApiResponse<List<CouponDto>>(500, "حدث خطأ أثناء استرجاع الكوبونات المتاحة");
            }
        }

        public async Task<ApiResponse<bool>> UseCouponAsync(int couponId, string userId)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(couponId);
                if (coupon == null || !coupon.IsActive || coupon.ValidTo < DateTime.UtcNow)
                    return new ApiResponse<bool>(400, "هذا الكوبون غير صالح أو انتهت صلاحيته.");

                var alreadyUsed = await _context.UserCoupons
                    .AnyAsync(x => x.CouponId == couponId && x.UserId == userId);
                if (alreadyUsed)
                    return new ApiResponse<bool>(400, "لقد قمت باستخدام هذا الكوبون من قبل.");

                if (coupon.MaxUsage != null && coupon.UsageCount >= coupon.MaxUsage)
                    return new ApiResponse<bool>(400, "تم الوصول إلى الحد الأقصى لاستخدام هذا الكوبون.");

                var userCoupon = new UserCoupon
                {
                    CouponId = couponId,
                    UserId = userId,
                    UsedAt = DateTime.UtcNow
                };

                coupon.UsageCount += 1;

                _context.UserCoupons.Add(userCoupon);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم استخدام الكوبون {CouponId} من قبل المستخدم {UserId}", couponId, userId);
                return new ApiResponse<bool>(200, "تم استخدام الكوبون بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استخدام الكوبون. CouponId: {CouponId}, UserId: {UserId}", couponId, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء استخدام الكوبون.");
            }
        }

        public async Task<ApiResponse<UserWithCouponsDto>> GetUserUsedCouponsAsync(string userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserCoupons)
                    .ThenInclude(uc => uc.Coupon)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                    return new ApiResponse<UserWithCouponsDto>(404, "المستخدم غير موجود.");

                var dto = new UserWithCouponsDto
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    CouponsUsed = user.UserCoupons.Select(uc => new CouponUsageDto
                    {
                        CouponId = uc.CouponId,
                        Code = uc.Coupon?.Code ?? string.Empty,
                        DiscountType = uc.Coupon?.DiscountType ?? default,
                        DiscountValue = uc.Coupon?.DiscountValue ?? 0,
                        UsedAt = uc.UsedAt
                    }).ToList()
                };

                return new ApiResponse<UserWithCouponsDto>(200, "تم استرجاع الكوبونات التي استخدمها المستخدم بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع كوبونات المستخدم. UserId: {UserId}", userId);
                return new ApiResponse<UserWithCouponsDto>(500, "حدث خطأ أثناء استرجاع كوبونات المستخدم.");
            }
        }
    }

}
