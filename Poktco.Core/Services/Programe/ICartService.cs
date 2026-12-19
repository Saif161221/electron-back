using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface ICartService
    {
        //Task<ApiResponse<CartDto>> GetUserCartAsync(string userId);
        Task<ApiResponse<CartResultWithTotalDto>> GetUserCartAsync(string userId, QueryOptions options);
        Task<ApiResponse<int>> AddToCartAsync(AddToCartDto dto, string userId);
        Task<ApiResponse<bool>> UpdateCartItemAsync(UpdateCartItemDto dto, string userId);
        Task<ApiResponse<bool>> RemoveCartItemAsync(int cartItemId, string userId);
        Task<ApiResponse<bool>> ClearCartAsync(string userId);
    }
}
