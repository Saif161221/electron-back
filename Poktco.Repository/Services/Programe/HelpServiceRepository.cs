

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.HelpService;
using Poktco.Core.Interfaces;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class HelpServiceRepository : IHelpServiceRepository
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILogger<HelpServiceRepository> _logger;

        public HelpServiceRepository(
            StoreContext context,
            IMapper mapper,
            IFileService fileService,
            ILogger<HelpServiceRepository> logger)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<ApiResponse<IEnumerable<HelpServiceDto>>> GetAllAsync()
        {
            try
            {
                var services = await _context.HelpServices
                    .Include(h => h.Image)
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<HelpServiceDto>>(services);

                return new ApiResponse<IEnumerable<HelpServiceDto>>(200, "تم جلب جميع الخدمات المساعدة بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب جميع الخدمات المساعدة");
                return new ApiResponse<IEnumerable<HelpServiceDto>>(500, "حدث خطأ أثناء جلب البيانات");
            }
        }

        public async Task<ApiResponse<HelpServiceDto>> GetByIdAsync(int id)
        {
            try
            {
                var service = await _context.HelpServices
                    .Include(h => h.Image)
                    .FirstOrDefaultAsync(h => h.Id == id);

                if (service == null)
                    return new ApiResponse<HelpServiceDto>(404, "الخدمة غير موجودة");

                var result = _mapper.Map<HelpServiceDto>(service);
                return new ApiResponse<HelpServiceDto>(200, "تم جلب الخدمة بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الخدمة. Id: {HelpServiceId}", id);
                return new ApiResponse<HelpServiceDto>(500, "حدث خطأ أثناء جلب البيانات");
            }
        }

        public async Task<ApiResponse<HelpServiceDto>> CreateAsync(CreateHelpServiceDto dto)
        {
            try
            {
                var currentCount = await _context.HelpServices.CountAsync();
                if (currentCount >= 3)
                {
                    return new ApiResponse<HelpServiceDto>(
                        400,
                        "لا يمكنك إضافة أكثر من 3 خدمات مساعدة. يرجى حذف خدمة قديمة قبل إضافة جديدة."
                    );
                }

                Image? image = null;

                if (dto.ImageFile != null)
                {
                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "HelpService");
                    if (!result.Success)
                        return new ApiResponse<HelpServiceDto>(400, result.Message);

                    image = new Image { ImageLink = $"/Images/HelpService/{result.FileName}" };
                }

                var entity = _mapper.Map<HelpService>(dto);
                entity.Image = image;

                _context.HelpServices.Add(entity);
                await _context.SaveChangesAsync();

                var resultDto = _mapper.Map<HelpServiceDto>(entity);
                return new ApiResponse<HelpServiceDto>(201, "تم إنشاء الخدمة المساعدة بنجاح", resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الخدمة المساعدة");
                return new ApiResponse<HelpServiceDto>(500, "حدث خطأ أثناء إنشاء الخدمة");
            }
        }


        public async Task<ApiResponse<HelpServiceDto>> UpdateAsync(int id, UpdateHelpServiceDto dto)
        {
            try
            {
                var entity = await _context.HelpServices
                    .Include(h => h.Image)
                    .FirstOrDefaultAsync(h => h.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("الخدمة غير موجودة. Id: {HelpServiceId}", id);
                    return new ApiResponse<HelpServiceDto>(404, "الخدمة غير موجودة");
                }

                // Update base fields
                entity.Name = dto.Name;
                entity.Description = dto.Description;
                entity.Link = dto.Link;

                // Handle image update
                if (dto.ImageFile != null)
                {
                    if (entity.Image != null && entity.Image.ImageLink?.StartsWith("/Images/HelpService/") == true)
                    {
                        var oldFileName = Path.GetFileName(entity.Image.ImageLink);
                        await _fileService.DeleteImageAsync(oldFileName, "HelpService");

                        _context.Images.Remove(entity.Image);
                    }

                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "HelpService");
                    if (!result.Success)
                        return new ApiResponse<HelpServiceDto>(400, result.Message);

                    var newImage = new Image { ImageLink = $"/Images/HelpService/{result.FileName}" };
                    entity.Image = newImage;
                }

                await _context.SaveChangesAsync();

                var resultDto = _mapper.Map<HelpServiceDto>(entity);
                return new ApiResponse<HelpServiceDto>(200, "تم تحديث الخدمة المساعدة بنجاح", resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث الخدمة. Id: {HelpServiceId}", id);
                return new ApiResponse<HelpServiceDto>(500, "حدث خطأ أثناء تحديث الخدمة");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var entity = await _context.HelpServices
                    .Include(h => h.Image)
                    .FirstOrDefaultAsync(h => h.Id == id);

                if (entity == null)
                {
                    _logger.LogWarning("الخدمة غير موجودة للحذف. Id: {HelpServiceId}", id);
                    return new ApiResponse<bool>(404, "الخدمة غير موجودة");
                }

                if (entity.Image != null && entity.Image.ImageLink?.StartsWith("/Images/HelpService/") == true)
                {
                    var oldFileName = Path.GetFileName(entity.Image.ImageLink);
                    await _fileService.DeleteImageAsync(oldFileName, "HelpService");

                    _context.Images.Remove(entity.Image);
                }

                _context.HelpServices.Remove(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف الخدمة المساعدة. Id: {HelpServiceId}", id);
                return new ApiResponse<bool>(200, "تم حذف الخدمة المساعدة بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف الخدمة. Id: {HelpServiceId}", id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف الخدمة");
            }
        }
    }
}
