using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.FixedPage;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using Poktco.Repository.Services.Programe.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class FixedPageService : IFixedPageService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminFixedPageService> _logger;

        public FixedPageService(StoreContext context, IMapper mapper, ILogger<AdminFixedPageService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }


        public async Task<ApiResponse<FixedPageDto>> GetFixedPageByIdAsync(int id)
        {
            try
            {
                var entity = await _context.FixedPages.FindAsync(id);
                if (entity == null)
                    return new ApiResponse<FixedPageDto>(404, "الصفحة غير موجودة");

                var dto = _mapper.Map<FixedPageDto>(entity);
                return new ApiResponse<FixedPageDto>(200, "تم جلب بيانات الصفحة بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الصفحة Id: {PageId}", id);
                return new ApiResponse<FixedPageDto>(500, "حدث خطأ أثناء جلب الصفحة");
            }
        }

        public async Task<ApiResponse<List<FixedPageDto>>> GetAllFixedPagesAsync()
        {
            try
            {
                var pages = await _context.FixedPages.ToListAsync();
                var dtoList = _mapper.Map<List<FixedPageDto>>(pages);
                return new ApiResponse<List<FixedPageDto>>(200, "تم جلب الصفحات بنجاح", dtoList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب الصفحات الثابتة");
                return new ApiResponse<List<FixedPageDto>>(500, "حدث خطأ أثناء جلب الصفحات");
            }
        }
    }
}
