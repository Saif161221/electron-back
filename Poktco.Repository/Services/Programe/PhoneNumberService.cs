using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.PhoneNumber;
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
    public class PhoneNumberService : IPhoneNumberService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<PhoneNumberService> _logger;

        public PhoneNumberService(StoreContext context, IMapper mapper, ILogger<PhoneNumberService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> AddPhoneNumberAsync(CreatePhoneNumberDto dto, string userId)
        {
            try
            {
                if (dto.IsPrimary)
                {
                    var existingPrimary = await _context.PhoneNumbers
                        .AnyAsync(p => p.UserId == userId && p.IsPrimary);

                    if (existingPrimary)
                    {
                        return new ApiResponse<int>(400, "يوجد رقم أساسي بالفعل. لا يمكن إضافة أكثر من رقم أساسي.");
                    }
                }

                var phone = _mapper.Map<PhoneNumber>(dto);
                phone.UserId = userId;

                _context.PhoneNumbers.Add(phone);
                await _context.SaveChangesAsync();

                return new ApiResponse<int>(200, "تم إضافة رقم الهاتف بنجاح.", phone.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إضافة رقم الهاتف");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إضافة رقم الهاتف.");
            }
        }


        public async Task<ApiResponse<string>> UpdatePhoneNumberAsync(UpdatePhoneNumberDto dto, string userId)
        {
            var phone = await _context.PhoneNumbers
                .FirstOrDefaultAsync(p => p.Id == dto.Id && p.UserId == userId);

            if (phone == null)
                return new ApiResponse<string>(404, "رقم الهاتف غير موجود.");

            if (dto.IsPrimary && !phone.IsPrimary)
            {
                var existingPrimary = await _context.PhoneNumbers
                    .AnyAsync(p => p.UserId == userId && p.IsPrimary && p.Id != dto.Id);

                if (existingPrimary)
                {
                    return new ApiResponse<string>(400, "لا يمكن تعيين هذا الرقم كأساسي. يوجد رقم أساسي بالفعل.");
                }
            }

            phone.Number = dto.Number;
            phone.IsPrimary = dto.IsPrimary;

            await _context.SaveChangesAsync();

            return new ApiResponse<string>(200, "تم تحديث رقم الهاتف بنجاح.");
        }



        public async Task<ApiResponse<string>> DeletePhoneNumberAsync(int id, string userId)
        {
            try
            {
                var phone = await _context.PhoneNumbers
                    .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

                if (phone == null)
                    return new ApiResponse<string>(404, "رقم الهاتف غير موجود.");

                var affectedOrders = await _context.Orders
                    .Where(o => o.PhoneNumberId == id)
                    .ToListAsync();

                foreach (var order in affectedOrders)
                {
                    order.PhoneNumberId = null;
                }

                _context.PhoneNumbers.Remove(phone);
                await _context.SaveChangesAsync();

                return new ApiResponse<string>(200, "تم حذف رقم الهاتف بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف رقم الهاتف");
                return new ApiResponse<string>(500, "حدث خطأ أثناء حذف رقم الهاتف.");
            }
        }



        public async Task<ApiResponse<PhoneNumberDto>> GetPhoneNumberByIdAsync(int id, string userId)
        {
            var phone = await _context.PhoneNumbers
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (phone == null)
                return new ApiResponse<PhoneNumberDto>(404, "رقم الهاتف غير موجود.");

            var dto = _mapper.Map<PhoneNumberDto>(phone);
            return new ApiResponse<PhoneNumberDto>(200, "تم جلب رقم الهاتف بنجاح.", dto);
        }


        public async Task<ApiResponse<List<PhoneNumberDto>>> GetAllPhoneNumbersForUserAsync(string userId)
        {
            var phones = await _context.PhoneNumbers
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync();

            var dtos = _mapper.Map<List<PhoneNumberDto>>(phones);
            return new ApiResponse<List<PhoneNumberDto>>(200, "تم تحميل أرقام الهاتف بنجاح.", dtos);
        }

    }
}
