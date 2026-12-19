using Microsoft.AspNetCore.Http;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminProductService
    {
        Task<ApiResponse<int>> CreateProductAsync(CreateProductDto dto);
        Task<ApiResponse<bool>> UpdateProductAsync(UpdateProductDto dto);
        Task<ApiResponse<bool>> DeleteProductAsync(int id);
        Task<ApiResponse<ProductAdminDetailsDto>> GetProductDetailsForAdminAsync(int id);
        Task<ApiResponse<PaginatedResult<ProductAdminDetailsDto>>> GetAllProductDetailsForAdminAsync(QueryOptions options);


        Task<ApiResponse<bool>> AddOrUpdateDiscountAsync(int productId, ProductDiscountDto dto);
        Task<ApiResponse<bool>> RemoveDiscountAsync(int productId);

        Task<ApiResponse<byte[]>> ExportProductsToExcelAsync();
        Task<ApiResponse<List<CreateProductDto>>> ImportProductsFromExcelAsync(IFormFile file);

        Task<ApiResponse<bool>> DeleteMultipleProductsAsync(List<int> ids);

    }

}
