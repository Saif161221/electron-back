using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Coupons;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminCouponService : IAdminCouponService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminCouponService> _logger;

        public AdminCouponService(StoreContext context, IMapper mapper, ILogger<AdminCouponService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateCouponAsync(CreateCouponDto dto)
        {
            try
            {
                var coupon = _mapper.Map<Coupon>(dto);
                _context.Coupons.Add(coupon);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم إنشاء الكوبون. Id: {CouponId}, Code: {Code}", coupon.Id, coupon.Code);
                return new ApiResponse<int>(200, "تم إنشاء الكوبون بنجاح", coupon.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء الكوبون.");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إنشاء الكوبون.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateCouponAsync(UpdateCouponDto dto)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(dto.Id);
                if (coupon == null)
                {
                    _logger.LogWarning("لم يتم العثور على الكوبون. Id: {CouponId}", dto.Id);
                    return new ApiResponse<bool>(404, "لم يتم العثور على الكوبون.");
                }

                _mapper.Map(dto, coupon);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم تحديث الكوبون. Id: {CouponId}, Code: {Code}", coupon.Id, coupon.Code);
                return new ApiResponse<bool>(200, "تم تحديث الكوبون بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحديث الكوبون. Id: {CouponId}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث الكوبون.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteCouponAsync(int id)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(id);
                if (coupon == null)
                {
                    _logger.LogWarning("لم يتم العثور على الكوبون للحذف. Id: {CouponId}", id);
                    return new ApiResponse<bool>(404, "لم يتم العثور على الكوبون.");
                }

                _context.Coupons.Remove(coupon);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف الكوبون. Id: {CouponId}", id);
                return new ApiResponse<bool>(200, "تم حذف الكوبون بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف الكوبون. Id: {CouponId}", id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف الكوبون.");
            }
        }

        public async Task<ApiResponse<List<CouponDto>>> GetAllCouponsAsync()
        {
            try
            {
                var coupons = await _context.Coupons.ToListAsync();
                var result = _mapper.Map<List<CouponDto>>(coupons);

                _logger.LogInformation("تم استرجاع عدد {Count} من الكوبونات", result.Count);
                return new ApiResponse<List<CouponDto>>(200, "تم استرجاع الكوبونات بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع الكوبونات.");
                return new ApiResponse<List<CouponDto>>(500, "حدث خطأ أثناء استرجاع الكوبونات.");
            }
        }

        #region Get all 
        //public async Task<ApiResponse<List<CouponDto>>> GetAllCouponsAsync()
        //{
        //    try
        //    {
        //        var coupons = await _context.Coupons
        //            .Include(c => c.UserCoupons)
        //            .ThenInclude(uc => uc.User)
        //            .ToListAsync();

        //        var result = _mapper.Map<List<CouponDto>>(coupons);

        //        _logger.LogInformation("تم استرجاع عدد {Count} من الكوبونات", result.Count);
        //        return new ApiResponse<List<CouponDto>>(200, "تم استرجاع الكوبونات بنجاح", result);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء استرجاع الكوبونات.");
        //        return new ApiResponse<List<CouponDto>>(500, "حدث خطأ أثناء استرجاع الكوبونات.");
        //    }
        //} 
        #endregion


        public async Task<ApiResponse<CouponDetailsDto>> GetCouponDetailsAsync(int id)
        {
            try
            {
                var coupon = await _context.Coupons
                    .Include(c => c.UserCoupons)
                    .ThenInclude(uc => uc.User)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (coupon == null)
                {
                    _logger.LogWarning("لم يتم العثور على تفاصيل الكوبون. Id: {CouponId}", id);
                    return new ApiResponse<CouponDetailsDto>(404, "لم يتم العثور على الكوبون.");
                }

                var result = _mapper.Map<CouponDetailsDto>(coupon);

                _logger.LogInformation("تم استرجاع تفاصيل الكوبون. Id: {CouponId}, Code: {Code}", coupon.Id, coupon.Code);
                return new ApiResponse<CouponDetailsDto>(200, "تم استرجاع تفاصيل الكوبون بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع تفاصيل الكوبون. Id: {CouponId}", id);
                return new ApiResponse<CouponDetailsDto>(500, "حدث خطأ أثناء استرجاع تفاصيل الكوبون.");
            }
        }
    }
}
