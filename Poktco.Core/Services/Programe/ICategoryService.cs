using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface ICategoryService
    {
       
        Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id);
        Task<ApiResponse<PaginatedResult<CategoryDto>>> GetAllCategoriesAsync(QueryOptions options);
        Task<ApiResponse<CategoryWithProductsDto>> GetCategoryWithProductsAsync(int id);
    }
}
