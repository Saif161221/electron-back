using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Review;
using Poktco.Core.Enums;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class ReviewService : IReviewService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(StoreContext context, IMapper mapper, ILogger<ReviewService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        #region Create Review 
        //public async Task<ApiResponse<int>> CreateReviewAsync(CreateReviewDto dto, string userId)
        //{
        //    try
        //    {
        //        if (!await _context.Products.AnyAsync(p => p.Id == dto.ProductId))
        //            return new ApiResponse<int>(404, "المنتج غير موجود");

        //        var review = _mapper.Map<Review>(dto);
        //        review.UserId = userId;

        //        var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
        //        var nowInSaudi = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saTimeZone);
        //        review.CreatedAt = nowInSaudi;

        //        _context.Reviews.Add(review);
        //        await _context.SaveChangesAsync();

        //        return new ApiResponse<int>(200, "تم إضافة التقييم بنجاح", review.Id);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء إنشاء التقييم");
        //        return new ApiResponse<int>(500, "حدث خطأ أثناء إضافة التقييم");
        //    }
        //} 
        #endregion

        public async Task<ApiResponse<int>> CreateReviewAsync(CreateReviewDto dto, string userId)
        {
            try
            {
                // check if the product exists
                if (!await _context.Products.AnyAsync(p => p.Id == dto.ProductId))
                    return new ApiResponse<int>(404, "المنتج غير موجود");

                // check if the user has already reviewed this product
                bool alreadyReviewed = await _context.Reviews
                    .AnyAsync(r => r.ProductId == dto.ProductId && r.UserId == userId);

                if (alreadyReviewed)
                    return new ApiResponse<int>(403, "غير مصرح بإنشاء أكثر من تقييم على نفس المنتج");

                // check if the user has an active order for the product
                bool hasDeliveredOrder = await _context.Orders
                    .Include(o => o.Items)
                    .AnyAsync(o =>
                        o.UserId == userId &&
                        o.Status == OrderStatus.Delivered && 
                        o.Items.Any(oi => oi.ProductId == dto.ProductId)
                    );

                if (!hasDeliveredOrder)
                    return new ApiResponse<int>(403, "يجب أن تكون قد طلبت هذا المنتج وتم توصيله قبل أن تتمكن من كتابة تقييم");

                // create the review
                var review = _mapper.Map<Review>(dto);
                review.UserId = userId;

                var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
                var nowInSaudi = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saTimeZone);
                review.CreatedAt = nowInSaudi;

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                return new ApiResponse<int>(200, "تم إضافة التقييم بنجاح", review.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء التقييم");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إضافة التقييم");
            }
        }


        public async Task<ApiResponse<bool>> UpdateReviewAsync(UpdateReviewDto dto, string userId)
        {
            try
            {
                var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == dto.Id && r.UserId == userId);
                if (review == null)
                    return new ApiResponse<bool>(404, "لم يتم العثور على التقييم");

                _mapper.Map(dto, review);

                var saTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Arab Standard Time");
                var nowInSaudi = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saTimeZone);

                review.CreatedAt = nowInSaudi;

                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم تحديث التقييم بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تعديل التقييم");
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تعديل التقييم");
            }
        }

        public async Task<ApiResponse<bool>> DeleteReviewAsync(int id, string userId)
        {
            try
            {
                var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
                if (review == null)
                {
                    _logger.LogWarning("المستخدم {UserId} حاول حذف التقييم {ReviewId} الذي لا يملكه", userId, id);
                    return new ApiResponse<bool>(404, "لم يتم العثور على التقييم أو ليس لديك صلاحية الحذف");
                }

                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم حذف التقييم بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف التقييم");
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف التقييم");
            }
        }

        public async Task<ApiResponse<PaginatedResult<ReviewDto>>> GetAllProductReviewsAsync(QueryOptions options, int productId)
        {
            try
            {
                var query = _context.Reviews
                    .Where(r => r.ProductId == productId)
                    .Include(r => r.User)
                    .OrderByDescending(r => r.CreatedAt)
                    .AsQueryable();

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var data = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToListAsync();

                var dtoList = _mapper.Map<List<ReviewDto>>(data);

                return new ApiResponse<PaginatedResult<ReviewDto>>(200, "تم جلب التقييمات بنجاح",
                    new PaginatedResult<ReviewDto>(dtoList, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب التقييمات للمنتج رقم: {ProductId}", productId);
                return new ApiResponse<PaginatedResult<ReviewDto>>(500, "حدث خطأ أثناء جلب التقييمات");
            }
        }

        public async Task<ApiResponse<ReviewDto>> GetReviewByIdAsync(int id, string userId)
        {
            try
            {
                var review = await _context.Reviews
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

                if (review == null)
                    return new ApiResponse<ReviewDto>(404, "لم يتم العثور على التقييم");

                var dto = _mapper.Map<ReviewDto>(review);
                return new ApiResponse<ReviewDto>(200, "تم جلب التقييم بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب التقييم");
                return new ApiResponse<ReviewDto>(500, "حدث خطأ أثناء جلب التقييم");
            }
        }

        public async Task<ApiResponse<PaginatedResult<ReviewDto>>> GetUserReviewsAsync(string userId, QueryOptions options)
        {
            try
            {
                var query = _context.Reviews
                    .Where(r => r.UserId == userId)
                    .Include(r => r.Product)
                    .Include(r => r.User)
                    .AsQueryable();

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var data = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToListAsync();

                var result = _mapper.Map<List<ReviewDto>>(data);

                return new ApiResponse<PaginatedResult<ReviewDto>>(200, "تم جلب تقييمات المستخدم بنجاح",
                    new PaginatedResult<ReviewDto>(result, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب تقييمات المستخدم");
                return new ApiResponse<PaginatedResult<ReviewDto>>(500, "حدث خطأ أثناء جلب تقييمات المستخدم");
            }
        }


    }
}
