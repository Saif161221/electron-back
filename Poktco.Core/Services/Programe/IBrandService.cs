using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Brands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IBrandService
    {
        Task<ApiResponse<BrandDto>> GetBrandByIdAsync(int id);
        Task<ApiResponse<PaginatedResult<BrandDto>>> GetAllBrandsAsync(QueryOptions options);
        Task<ApiResponse<BrandWithProductsDto>> GetBrandWithProductsAsync(int id);
    }
}
