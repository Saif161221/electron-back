using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class SliderService : ISliderService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<SliderService> _logger;

        public SliderService(StoreContext context, IMapper mapper, ILogger<SliderService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<List<SliderWithImagesDto>>> GetAllSliderImagesAsync()
        {
            try
            {
                var sliders = await _context.Sliders
                    .Include(s => s.Images)
                    .Where(s => s.Images.Any(i => i.IsActive))
                    .ToListAsync();

                foreach (var slider in sliders)
                {
                    slider.Images = slider.Images.Where(i => i.IsActive).ToList();
                }

                var result = _mapper.Map<List<SliderWithImagesDto>>(sliders);

                _logger.LogInformation("تم جلب عدد {Count} من السلايدر بالصور النشطة.", result.Count);

                return new ApiResponse<List<SliderWithImagesDto>>(200, "تم جلب السلايدرز بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب صور السلايدر.");
                return new ApiResponse<List<SliderWithImagesDto>>(500, "حدث خطأ أثناء جلب صور السلايدر.");
            }
        }

        public async Task<ApiResponse<SliderImageDto>> GetSliderImageByIdAsync(int imageId)
        {
            try
            {
                var image = await _context.Images
                    .Where(i => i.Id == imageId && i.SliderId != null)
                    .FirstOrDefaultAsync();

                if (image == null)
                    return new ApiResponse<SliderImageDto>(404, "الصورة غير موجودة أو لا تتبع أي سلايدر.");

                var result = _mapper.Map<SliderImageDto>(image);
                return new ApiResponse<SliderImageDto>(200, "تم جلب بيانات الصورة بنجاح.", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب صورة السلايدر. رقم الصورة: {ImageId}", imageId);
                return new ApiResponse<SliderImageDto>(500, "حدث خطأ أثناء جلب الصورة.");
            }
        }

        // Get all sliders with or without images
        public async Task<ApiResponse<List<SliderDto>>> GetAllSlidersAsync()
        {
            try
            {
                var sliders = await _context.Sliders
                    .Include(s => s.Images)
                    .ToListAsync();

                var result = _mapper.Map<List<SliderDto>>(sliders);

                _logger.LogInformation("تم جلب {Count} من السلايدرز.", result.Count);

                return new ApiResponse<List<SliderDto>>(200, "تم جلب السلايدرز بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب السلايدرز.");
                return new ApiResponse<List<SliderDto>>(500, "حدث خطأ أثناء جلب السلايدرز.");
            }
        }

        // Get a single slider by Id
        public async Task<ApiResponse<SliderDto>> GetSliderByIdAsync(int id)
        {
            try
            {
                var slider = await _context.Sliders
                    .Include(s => s.Images)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (slider == null)
                    return new ApiResponse<SliderDto>(404, "السلايدر غير موجود.");

                var result = _mapper.Map<SliderDto>(slider);

                return new ApiResponse<SliderDto>(200, "تم جلب السلايدر بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب السلايدر. رقم السلايدر: {SliderId}", id);
                return new ApiResponse<SliderDto>(500, "حدث خطأ أثناء جلب السلايدر.");
            }
        }




    }
}
