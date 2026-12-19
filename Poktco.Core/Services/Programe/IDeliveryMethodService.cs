using Poktco.Core.Common;
using Poktco.Core.DTOs.DeliveryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IDeliveryMethodService
    {

        Task<ApiResponse<List<DeliveryMethodDto>>> GetAllAsync();
        Task<ApiResponse<DeliveryMethodDto>> GetByIdAsync(int id);
    }
}
