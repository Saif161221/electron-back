using Poktco.Core.Common;
using Poktco.Core.DTOs.Address;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IAddressService
    {
        Task<ApiResponse<int>> CreateAsync(CreateAddressDto dto, string userId);
        Task<ApiResponse<bool>> UpdateAsync(UpdateAddressDto dto, string userId);
        Task<ApiResponse<bool>> DeleteAsync(int id, string userId);
        Task<ApiResponse<AddressDto>> GetByIdAsync(int id, string userId);
        Task<ApiResponse<List<AddressDto>>> GetUserAddressesAsync(string userId);
    }
}
