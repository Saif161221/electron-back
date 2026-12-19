using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.DeliveryMethod;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class DeliveryMethodService : IDeliveryMethodService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<DeliveryMethodService> _logger;

        public DeliveryMethodService(StoreContext context, IMapper mapper, ILogger<DeliveryMethodService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<List<DeliveryMethodDto>>> GetAllAsync()
        {
            try
            {
                var methods = await _context.DeliveryMethods.ToListAsync();
                var result = _mapper.Map<List<DeliveryMethodDto>>(methods);

                _logger.LogInformation("تم استرجاع عدد {Count} من وسائل التوصيل", result.Count);
                return new ApiResponse<List<DeliveryMethodDto>>(200, "تم استرجاع وسائل التوصيل بنجاح", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع وسائل التوصيل.");
                return new ApiResponse<List<DeliveryMethodDto>>(500, "حدث خطأ أثناء استرجاع وسائل التوصيل.");
            }
        }

        public async Task<ApiResponse<DeliveryMethodDto>> GetByIdAsync(int id)
        {
            try
            {
                var method = await _context.DeliveryMethods.FindAsync(id);
                if (method == null)
                {
                    _logger.LogWarning("لم يتم العثور على وسيلة التوصيل. Id: {Id}", id);
                    return new ApiResponse<DeliveryMethodDto>(404, "لم يتم العثور على وسيلة التوصيل.");
                }

                var dto = _mapper.Map<DeliveryMethodDto>(method);
                return new ApiResponse<DeliveryMethodDto>(200, "تم استرجاع وسيلة التوصيل بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء استرجاع وسيلة التوصيل. Id: {Id}", id);
                return new ApiResponse<DeliveryMethodDto>(500, "حدث خطأ أثناء استرجاع وسيلة التوصيل.");
            }
        }
    }
}
