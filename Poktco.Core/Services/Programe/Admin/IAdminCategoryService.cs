using Poktco.Core.Common;
using Poktco.Core.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminCategoryService
    {
        Task<ApiResponse<int>> CreateCategoryAsync(CreateCategoryDto dto);
        Task<ApiResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto dto);
        Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    }
}
