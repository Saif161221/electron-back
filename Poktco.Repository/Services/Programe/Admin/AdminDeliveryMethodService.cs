using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.DeliveryMethod;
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
    public class AdminDeliveryMethodService : IAdminDeliveryMethodService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminDeliveryMethodService> _logger;

        public AdminDeliveryMethodService(StoreContext context, IMapper mapper, ILogger<AdminDeliveryMethodService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateAsync(CreateDeliveryMethodDto dto)
        {
            try
            {
                var method = _mapper.Map<DeliveryMethod>(dto);
                _context.DeliveryMethods.Add(method);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم إنشاء وسيلة التوصيل. Id: {Id}, Name: {Name}", method.Id, method.Name);
                return new ApiResponse<int>(200, "تم إنشاء وسيلة التوصيل بنجاح", method.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء وسيلة التوصيل.");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إنشاء وسيلة التوصيل.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateAsync(UpdateDeliveryMethodDto dto)
        {
            try
            {
                var method = await _context.DeliveryMethods.FindAsync(dto.Id);
                if (method == null)
                {
                    _logger.LogWarning("وسيلة التوصيل غير موجودة. Id: {Id}", dto.Id);
                    return new ApiResponse<bool>(404, "وسيلة التوصيل غير موجودة.");
                }

                _mapper.Map(dto, method);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم تحديث وسيلة التوصيل. Id: {Id}, Name: {Name}", method.Id, method.Name);
                return new ApiResponse<bool>(200, "تم تحديث وسيلة التوصيل بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تحديث وسيلة التوصيل. Id: {Id}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث وسيلة التوصيل.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var method = await _context.DeliveryMethods.FindAsync(id);
                if (method == null)
                {
                    _logger.LogWarning("لم يتم العثور على وسيلة التوصيل للحذف. Id: {Id}", id);
                    return new ApiResponse<bool>(404, "وسيلة التوصيل غير موجودة.");
                }

                _context.DeliveryMethods.Remove(method);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف وسيلة التوصيل. Id: {Id}", id);
                return new ApiResponse<bool>(200, "تم حذف وسيلة التوصيل بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف وسيلة التوصيل. Id: {Id}", id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف وسيلة التوصيل.");
            }
        }
    }
}
