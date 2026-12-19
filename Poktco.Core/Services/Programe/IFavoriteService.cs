using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Favorite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IFavoriteService
    {
        Task<ApiResponse<int>> AddFavoriteAsync(CreateFavoriteDto dto, string userId);
        Task<ApiResponse<bool>> RemoveFavoriteAsync(int productId, string userId);
        Task<ApiResponse<PaginatedResult<FavoriteDto>>> GetUserFavoritesAsync(string userId, QueryOptions options);
    }
}
