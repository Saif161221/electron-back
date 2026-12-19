using Poktco.Core.Common;
using Poktco.Core.DTOs.DeliveryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminDeliveryMethodService
    {
        Task<ApiResponse<int>> CreateAsync(CreateDeliveryMethodDto dto);
        Task<ApiResponse<bool>> UpdateAsync(UpdateDeliveryMethodDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);

       
    }
}
