using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Favorite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminFavoriteService
    {
        Task<ApiResponse<PaginatedResult<FavoriteAdminDto>>> GetAllFavoritesForAdminAsync(QueryOptions options);
    }
}
