using Poktco.Core.Common;
using Poktco.Core.DTOs.FixedPage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IFixedPageService
    {
        Task<ApiResponse<FixedPageDto>> GetFixedPageByIdAsync(int id);
        Task<ApiResponse<List<FixedPageDto>>> GetAllFixedPagesAsync();
    }
}
