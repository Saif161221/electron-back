using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminSliderService : IAdminSliderService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILogger<AdminSliderService> _logger;

        public AdminSliderService(StoreContext context, IMapper mapper, IFileService fileService, ILogger<AdminSliderService> logger)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateSliderAsync(CreateSliderDto dto)
        {
            try
            {
                var slider = _mapper.Map<Slider>(dto);
                _context.Sliders.Add(slider);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم إنشاء السلايدر. رقم السلايدر: {SliderId}, الاسم: {SliderName}", slider.Id, slider.Name);
                return new ApiResponse<int>(200, "تم إنشاء السلايدر بنجاح", slider.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء السلايدر.");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إنشاء السلايدر.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateSliderAsync(UpdateSliderDto dto)
        {
            try
            {
                var slider = await _context.Sliders.FindAsync(dto.Id);
                if (slider == null)
                    return new ApiResponse<bool>(404, "السلايدر غير موجود.");

                _mapper.Map(dto, slider);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم تحديث السلايدر. رقم السلايدر: {SliderId}", slider.Id);
                return new ApiResponse<bool>(200, "تم تحديث السلايدر بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحديث السلايدر. رقم السلايدر: {SliderId}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث السلايدر.");
            }
        }

        public async Task<ApiResponse<bool>> AddSliderImagesAsync(CreateSliderImageDto dto)
        {
            try
            {
                var slider = await _context.Sliders.FindAsync(dto.SliderId);
                if (slider == null)
                    return new ApiResponse<bool>(404, "السلايدر غير موجود.");

                if (dto.ImageFile != null && !string.IsNullOrWhiteSpace(dto.ImageUrl))
                    return new ApiResponse<bool>(400, "لا يمكن رفع صورة من الملف والرابط في نفس الوقت.");

                var image = new Image
                {
                    Caption = dto.Caption,
                    IsActive = dto.IsActive,
                    SliderId = dto.SliderId
                };

                if (dto.ImageFile != null)
                {
                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "Sliders");
                    if (!result.Success)
                        return new ApiResponse<bool>(400, result.Message);

                    image.ImageLink = $"/Images/Sliders/{result.FileName}";
                }
                else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                {
                    image.ImageLink = dto.ImageUrl;
                }

                _context.Images.Add(image);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم إضافة صورة للسلايدر. رقم السلايدر: {SliderId}, رقم الصورة: {ImageId}", dto.SliderId, image.Id);
                return new ApiResponse<bool>(200, "تم إضافة الصورة للسلايدر بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إضافة صورة للسلايدر. رقم السلايدر: {SliderId}", dto.SliderId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء إضافة الصورة للسلايدر.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateSliderImageAsync(UpdateSliderImageDto dto)
        {
            try
            {
                var image = await _context.Images.FirstOrDefaultAsync(i => i.Id == dto.Id && i.SliderId == dto.SliderId);
                if (image == null)
                    return new ApiResponse<bool>(404, "الصورة غير موجودة لهذا السلايدر.");

                if (dto.ImageFile != null && !string.IsNullOrWhiteSpace(dto.ImageUrl))
                    return new ApiResponse<bool>(400, "لا يمكن رفع صورة من الملف والرابط في نفس الوقت.");

                image.Caption = dto.Caption;
                image.IsActive = dto.IsActive;

                if (dto.ImageFile != null)
                {
                    // Delete old image
                    if (!string.IsNullOrWhiteSpace(image.ImageLink) && image.ImageLink.StartsWith("/Images"))
                    {
                        var oldFileName = Path.GetFileName(image.ImageLink);
                        await _fileService.DeleteImageAsync(oldFileName, "Sliders");

                    }

                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "Sliders");
                    if (!result.Success)
                        return new ApiResponse<bool>(400, result.Message);

                    image.ImageLink = $"/Images/Sliders/{result.FileName}";
                }
                else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                {
                    image.ImageLink = dto.ImageUrl;
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("تم تحديث صورة السلايدر. رقم الصورة: {ImageId}", dto.Id);
                return new ApiResponse<bool>(200, "تم تحديث صورة السلايدر بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحديث صورة السلايدر. رقم الصورة: {ImageId}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث صورة السلايدر.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteSliderImageAsync(DeleteSliderImageDto dto)
        {
            try
            {
                var image = await _context.Images.FirstOrDefaultAsync(i => i.Id == dto.Id && i.SliderId == dto.SliderId);
                if (image == null)
                    return new ApiResponse<bool>(404, "الصورة غير موجودة.");

                if (!string.IsNullOrWhiteSpace(image.ImageLink) && image.ImageLink.StartsWith("/Images"))
                {
                    var oldFileName = Path.GetFileName(image.ImageLink);
                    await _fileService.DeleteImageAsync(oldFileName, "Sliders");

                }

                _context.Images.Remove(image);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف صورة من السلايدر. رقم الصورة: {ImageId}, رقم السلايدر: {SliderId}", dto.Id, dto.SliderId);
                return new ApiResponse<bool>(200, "تم حذف الصورة من السلايدر بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف صورة السلايدر. رقم الصورة: {ImageId}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف صورة السلايدر.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAllSliderImagesAsync(int sliderId)
        {
            try
            {
                var images = await _context.Images.Where(i => i.SliderId == sliderId).ToListAsync();
                if (!images.Any())
                    return new ApiResponse<bool>(404, "لا توجد صور لهذا السلايدر.");

                foreach (var img in images)
                {
                    if (!string.IsNullOrWhiteSpace(img.ImageLink) && img.ImageLink.StartsWith("/Images"))
                    {
                        var oldFileName = Path.GetFileName(img.ImageLink);
                        await _fileService.DeleteImageAsync(oldFileName, "Sliders");

                    }
                }

                _context.Images.RemoveRange(images);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف جميع صور السلايدر. رقم السلايدر: {SliderId}", sliderId);
                return new ApiResponse<bool>(200, "تم حذف جميع صور السلايدر بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف جميع صور السلايدر. رقم السلايدر: {SliderId}", sliderId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف جميع صور السلايدر.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteSliderAsync(int sliderId)
        {
            try
            {
                var slider = await _context.Sliders
                    .Include(s => s.Images)
                    .FirstOrDefaultAsync(s => s.Id == sliderId);

                if (slider == null)
                    return new ApiResponse<bool>(404, "السلايدر غير موجود.");

                if (slider.Images != null && slider.Images.Any())
                {
                    foreach (var img in slider.Images)
                    {
                        if (!string.IsNullOrWhiteSpace(img.ImageLink) && img.ImageLink.StartsWith("/Images"))
                        {
                            var fileName = Path.GetFileName(img.ImageLink);
                            await _fileService.DeleteImageAsync(fileName, "Sliders");
                        }
                    }

                    _context.Images.RemoveRange(slider.Images);
                }

                _context.Sliders.Remove(slider);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف السلايدر رقم {SliderId} والصور المرتبطة به.", sliderId);
                return new ApiResponse<bool>(200, "تم حذف السلايدر بنجاح.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف السلايدر. رقم السلايدر: {SliderId}", sliderId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف السلايدر.");
            }
        }

    }
}
