using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IProductService
    {
        Task<ApiResponse<ProductDetailsDto>> GetProductByIdAsync(int id);
        Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryOptions options);

        Task<ApiResponse<PaginatedResult<ProductDto>>> GetDiscountedProductsAsync(ProductQueryOptions options);

    }

}
