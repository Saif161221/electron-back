using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class CouponService : ICouponService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CouponService> _logger;

        public CouponService(StoreContext context, IMapper mapper, ILogger<CouponService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<CouponDto>> GetCouponByCodeAsync(string code)
        {
            try
            {
                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == code);

                if (coupon == null)
                {
                    _logger.LogWarning("لم يتم العثور على كوبون بالكود: {Code}", code);
                    return new ApiResponse<CouponDto>(404, "لم يتم العثور على الكوبون.");
                }

                var dto = _mapper.Map<CouponDto>(coupon);

                _logger.LogInformation("تم استرجاع الكوبون بالكود: {Code}", code);
                return new ApiResponse<CouponDto>(200, "تم استرجاع الكوبون بنجاح.", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع الكوبون بالكود: {Code}", code);
                return new ApiResponse<CouponDto>(500, "حدث خطأ أثناء استرجاع الكوبون.");
            }
        }
        public async Task<ApiResponse<bool>> IsCouponValidAsync(string code, string userId)
        {
            try
            {
                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c =>
                        c.Code == code &&
                        c.IsActive &&
                        c.ValidFrom <= DateTime.UtcNow &&
                        c.ValidTo >= DateTime.UtcNow &&
                        (c.MaxUsage == null || c.UsageCount < c.MaxUsage));

                if (coupon == null)
                {
                    _logger.LogWarning("الكوبون غير صالح أو غير موجود. الكود: {Code}", code);
                    return new ApiResponse<bool>(400, "الكوبون غير صالح أو غير موجود.");
                }

                var used = await _context.UserCoupons
                    .AnyAsync(x => x.UserId == userId && x.CouponId == coupon.Id);

                if (used)
                {
                    _logger.LogInformation("المستخدم {UserId} حاول استخدام نفس الكوبون مرة أخرى.", userId);
                    return new ApiResponse<bool>(403, "لقد استخدمت هذا الكوبون من قبل، ولا يمكن استخدامه مرة أخرى.");
                }

                _logger.LogInformation("الكوبون صالح للاستخدام. الكود: {Code}، المستخدم: {UserId}", code, userId);
                return new ApiResponse<bool>(200, "الكوبون صالح للاستخدام.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء التحقق من صلاحية الكوبون. الكود: {Code}، المستخدم: {UserId}", code, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء التحقق من صلاحية الكوبون.");
            }
        }

        #region MyRegion
        //public async Task<bool> IsCouponValidAsync(string code, string userId)
        //{
        //    try
        //    {
        //        var coupon = await _context.Coupons
        //            .FirstOrDefaultAsync(c =>
        //                c.Code == code &&
        //                c.IsActive &&
        //                c.ValidFrom <= DateTime.UtcNow &&
        //                c.ValidTo >= DateTime.UtcNow &&
        //                (c.MaxUsage == null || c.UsageCount < c.MaxUsage));

        //        if (coupon == null)
        //        {
        //            _logger.LogWarning("الكوبون غير صالح أو غير موجود. الكود: {Code}", code);
        //            return false;
        //        }

        //        var used = await _context.UserCoupons
        //            .AnyAsync(x => x.UserId == userId && x.CouponId == coupon.Id);

        //        if (used)
        //        {
        //            _logger.LogInformation("الكوبون تم استخدامه بالفعل بواسطة المستخدم: {UserId}", userId);
        //            return false;
        //        }

        //        _logger.LogInformation("الكوبون صالح للاستخدام. الكود: {Code}، المستخدم: {UserId}", code, userId);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء التحقق من صلاحية الكوبون. الكود: {Code}، المستخدم: {UserId}", code, userId);
        //        return false;
        //    }
        //} 
        #endregion
    }
}
