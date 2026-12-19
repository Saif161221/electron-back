using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Address;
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
    public class AddressService : IAddressService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AddressService> _logger;

        public AddressService(StoreContext context, IMapper mapper, ILogger<AddressService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateAsync(CreateAddressDto dto, string userId)
        {
            try
            {
                if (dto.IsPrimary)
                {
                    var hasPrimary = await _context.Addresses
                        .AnyAsync(a => a.UserId == userId && a.IsPrimary);

                    if (hasPrimary)
                        return new ApiResponse<int>(400, "يوجد بالفعل عنوان أساسي، لا يمكن تعيين أكثر من عنوان كعنوان أساسي.");
                }

                var address = _mapper.Map<Address>(dto);
                address.UserId = userId;

                _context.Addresses.Add(address);
                await _context.SaveChangesAsync();

                _logger.LogInformation(" تم إنشاء عنوان للمستخدم {UserId} بالرقم التعريفي {AddressId}", userId, address.Id);
                return new ApiResponse<int>(200, "تم إنشاء العنوان بنجاح.", address.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " حدث خطأ أثناء إنشاء العنوان للمستخدم {UserId}", userId);
                return new ApiResponse<int>(500, "حدث خطأ أثناء إنشاء العنوان.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateAsync(UpdateAddressDto dto, string userId)
        {
            try
            {
                var address = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.Id == dto.Id && a.UserId == userId);

                if (address == null)
                    return new ApiResponse<bool>(404, "العنوان غير موجود.");

                if (dto.IsPrimary && !address.IsPrimary)
                {
                    var hasPrimary = await _context.Addresses
                        .AnyAsync(a => a.UserId == userId && a.IsPrimary && a.Id != dto.Id);

                    if (hasPrimary)
                        return new ApiResponse<bool>(400, "يوجد بالفعل عنوان أساسي، لا يمكن تعيين أكثر من عنوان كعنوان أساسي.");
                }

                _mapper.Map(dto, address);
                await _context.SaveChangesAsync();

                _logger.LogInformation(" تم تحديث العنوان للمستخدم {UserId}، رقم العنوان: {AddressId}", userId, dto.Id);
                return new ApiResponse<bool>(200, "تم تحديث العنوان بنجاح.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, " حدث خطأ أثناء تحديث العنوان {Id} للمستخدم {UserId}", dto.Id, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث العنوان.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id, string userId)
        {
            try
            {
                var address = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

                if (address == null)
                    return new ApiResponse<bool>(404, "العنوان غير موجود.");

                var relatedOrders = await _context.Orders
                    .Where(o => o.AddressId == id)
                    .ToListAsync();

                foreach (var order in relatedOrders)
                {
                    order.AddressId = null;
                }

                _context.Addresses.Remove(address);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم حذف العنوان بنجاح.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ حدث خطأ أثناء حذف العنوان {Id} للمستخدم {UserId}", id, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف العنوان.");
            }
        }



        public async Task<ApiResponse<AddressDto>> GetByIdAsync(int id, string userId)
        {
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (address == null)
                return new ApiResponse<AddressDto>(404, "العنوان غير موجود.");

            var dto = _mapper.Map<AddressDto>(address);
            return new ApiResponse<AddressDto>(200, "تم جلب بيانات العنوان بنجاح.", dto);
        }

        public async Task<ApiResponse<List<AddressDto>>> GetUserAddressesAsync(string userId)
        {
            var addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .ToListAsync();

            var result = _mapper.Map<List<AddressDto>>(addresses);
            return new ApiResponse<List<AddressDto>>(200, "تم جلب عناوين المستخدم بنجاح.", result);
        }
    }
}
