using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.Models.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Poktco.Core.DTOs.Users;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminAccountService
    {
        Task<ApiResponse<PaginatedResult<UsersDto>>> GetAllUsersAsync(QueryOptions options);
        Task<ApiResponse<UsersDto>> GetUserByIdAsync(string userId);
        Task<ApiResponse<bool>> DeleteUserAsync(string userId);
        Task<ApiResponse<bool>> ChangeUserRoleAsync(string userId, string newRole);
    }
}
