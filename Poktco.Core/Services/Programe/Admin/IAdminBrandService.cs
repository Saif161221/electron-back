using Poktco.Core.Common;
using Poktco.Core.DTOs.Brands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminBrandService
    {
        Task<ApiResponse<int>> CreateBrandAsync(CreateBrandDto dto);
        Task<ApiResponse<bool>> UpdateBrandAsync(int id, UpdateBrandDto dto);
        Task<ApiResponse<bool>> DeleteBrandAsync(int id);
    }
}
