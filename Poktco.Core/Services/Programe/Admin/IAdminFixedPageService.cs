using Poktco.Core.Common;
using Poktco.Core.DTOs.FixedPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminFixedPageService
    {
        Task<ApiResponse<int>> CreateFixedPageAsync(CreateFixedPageDto dto);
        Task<ApiResponse<bool>> UpdateFixedPageAsync(UpdateFixedPageDto dto);
        Task<ApiResponse<bool>> DeleteFixedPageAsync(int id);
    }
}
