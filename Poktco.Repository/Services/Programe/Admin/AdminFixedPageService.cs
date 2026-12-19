using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.FixedPage;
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
    public class AdminFixedPageService : IAdminFixedPageService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminFixedPageService> _logger;

        public AdminFixedPageService(StoreContext context, IMapper mapper, ILogger<AdminFixedPageService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateFixedPageAsync(CreateFixedPageDto dto)
        {
            try
            {
                var entity = _mapper.Map<FixedPage>(dto);
                _context.FixedPages.Add(entity);
                await _context.SaveChangesAsync();
                return new ApiResponse<int>(200, "تم إنشاء الصفحة بنجاح", entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إنشاء الصفحة الثابتة");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إنشاء الصفحة");
            }
        }

        public async Task<ApiResponse<bool>> UpdateFixedPageAsync(UpdateFixedPageDto dto)
        {
            try
            {
                var entity = await _context.FixedPages.FindAsync(dto.Id);
                if (entity == null)
                    return new ApiResponse<bool>(404, "الصفحة غير موجودة");

                _mapper.Map(dto, entity);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(200, "تم تعديل الصفحة بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تعديل الصفحة Id: {PageId}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تعديل الصفحة");
            }
        }

        public async Task<ApiResponse<bool>> DeleteFixedPageAsync(int id)
        {
            try
            {
                var entity = await _context.FixedPages.FindAsync(id);
                if (entity == null)
                    return new ApiResponse<bool>(404, "الصفحة غير موجودة");

                _context.FixedPages.Remove(entity);
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(200, "تم حذف الصفحة بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف الصفحة Id: {PageId}", id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف الصفحة");
            }
        }

    }
}
