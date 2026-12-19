using Poktco.Core.Common;
using Poktco.Core.DTOs.PhoneNumber;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IPhoneNumberService
    {
        Task<ApiResponse<int>> AddPhoneNumberAsync(CreatePhoneNumberDto dto, string userId);
        Task<ApiResponse<string>> UpdatePhoneNumberAsync(UpdatePhoneNumberDto dto, string userId);
        Task<ApiResponse<string>> DeletePhoneNumberAsync(int id, string userId);
        Task<ApiResponse<PhoneNumberDto>> GetPhoneNumberByIdAsync(int id, string userId);
        Task<ApiResponse<List<PhoneNumberDto>>> GetAllPhoneNumbersForUserAsync(string userId);
    }
}
