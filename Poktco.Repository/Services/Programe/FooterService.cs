using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Footer;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class FooterService : IFooterService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<FooterService> _logger;

        public FooterService(StoreContext context, IMapper mapper, ILogger<FooterService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<FooterDto>> GetFooterAsync()
        {
            try
            {
                var footer = await _context.Footers.FirstOrDefaultAsync();

                if (footer == null)
                    return new ApiResponse<FooterDto>(404, "الفوتر غير موجود");

                var dto = _mapper.Map<FooterDto>(footer);
                return new ApiResponse<FooterDto>(200, "تم جلب بيانات الفوتر بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الفوتر");
                return new ApiResponse<FooterDto>(500, "حدث خطأ أثناء جلب الفوتر");
            }
        }

        public async Task<ApiResponse<FooterDto>> CreateFooterAsync(CreateFooterDto dto)
        {
            try
            {
                var existingFooter = await _context.Footers.FirstOrDefaultAsync();
                if (existingFooter != null)
                    return new ApiResponse<FooterDto>(400, "يوجد فوتر بالفعل، قم بحذفه أولاً قبل إنشاء جديد");

                var footer = _mapper.Map<Footer>(dto);
                _context.Footers.Add(footer);
                await _context.SaveChangesAsync();

                var result = _mapper.Map<FooterDto>(footer);
                return new ApiResponse<FooterDto>(201, "تم إنشاء الفوتر بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الفوتر");
                return new ApiResponse<FooterDto>(500, "حدث خطأ أثناء إنشاء الفوتر");
            }
        }

        public async Task<ApiResponse<FooterDto>> UpdateFooterAsync(int id, UpdateFooterDto dto)
        {
            try
            {
                var footer = await _context.Footers.FirstOrDefaultAsync(f => f.Id == id);
                if (footer == null)
                    return new ApiResponse<FooterDto>(404, "الفوتر غير موجود");

                _mapper.Map(dto, footer);
                _context.Footers.Update(footer);
                await _context.SaveChangesAsync();

                var result = _mapper.Map<FooterDto>(footer);
                return new ApiResponse<FooterDto>(200, "تم تحديث الفوتر بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث الفوتر");
                return new ApiResponse<FooterDto>(500, "حدث خطأ أثناء تحديث الفوتر");
            }
        }


        public async Task<ApiResponse<bool>> DeleteFooterAsync()
        {
            try
            {
                var footer = await _context.Footers.FirstOrDefaultAsync();
                if (footer == null)
                    return new ApiResponse<bool>(404, "الفوتر غير موجود");

                _context.Footers.Remove(footer);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم حذف الفوتر بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف الفوتر");
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف الفوتر");
            }
        }


        public async Task<ApiResponse<FooterDto>> UpdateFooterTogglesAsync(int id, FooterToggleDto dto)
        {
            try
            {
                var footer = await _context.Footers.FindAsync(id);
                if (footer == null)
                    return new ApiResponse<FooterDto>(404, "الفوتر غير موجود");

                if (dto.IsAboutStoreEnabled.HasValue) footer.IsAboutStoreEnabled = dto.IsAboutStoreEnabled.Value;
                if (dto.IsTaxNumberEnabled.HasValue) footer.IsTaxNumberEnabled = dto.IsTaxNumberEnabled.Value;
                if (dto.IsFacebookEnabled.HasValue) footer.IsFacebookEnabled = dto.IsFacebookEnabled.Value;
                if (dto.IsTwitterEnabled.HasValue) footer.IsTwitterEnabled = dto.IsTwitterEnabled.Value;
                if (dto.IsInstagramEnabled.HasValue) footer.IsInstagramEnabled = dto.IsInstagramEnabled.Value;
                if (dto.IsSnapchatEnabled.HasValue) footer.IsSnapchatEnabled = dto.IsSnapchatEnabled.Value;
                if (dto.IsTikTokEnabled.HasValue) footer.IsTikTokEnabled = dto.IsTikTokEnabled.Value;
                if (dto.IsYouTubeEnabled.HasValue) footer.IsYouTubeEnabled = dto.IsYouTubeEnabled.Value;
                if (dto.IsLocationEnabled.HasValue) footer.IsLocationEnabled = dto.IsLocationEnabled.Value;
                if (dto.IsAddressEnabled.HasValue) footer.IsAddressEnabled = dto.IsAddressEnabled.Value;
                if (dto.IsPhoneEnabled.HasValue) footer.IsPhoneEnabled = dto.IsPhoneEnabled.Value;
                if (dto.IsEmailEnabled.HasValue) footer.IsEmailEnabled = dto.IsEmailEnabled.Value;

                _context.Footers.Update(footer);
                await _context.SaveChangesAsync();

                var result = _mapper.Map<FooterDto>(footer);
                return new ApiResponse<FooterDto>(200, "تم تحديث إعدادات التفعيل للفوتر بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث إعدادات التفعيل للفوتر");
                return new ApiResponse<FooterDto>(500, "حدث خطأ أثناء تحديث إعدادات التفعيل للفوتر");
            }
        }

    }
}
