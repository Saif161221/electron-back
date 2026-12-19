using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.Enums;
using Poktco.Core.Models.Account;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Core.DTOs.Users;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminAccountService : IAdminAccountService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminAccountService> _logger;

        public AdminAccountService(StoreContext context, IMapper mapper, ILogger<AdminAccountService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PaginatedResult<UsersDto>>> GetAllUsersAsync(QueryOptions options)
        {
            try
            {
                var query = _context.Users
                    .Include(u => u.PhoneNumbers)
                    .Include(u => u.Addresses)
                    .AsSplitQuery() 
                    .AsQueryable();

                // Search
                if (!string.IsNullOrWhiteSpace(options.Search))
                {
                    query = query.Where(u =>
                        u.Email.Contains(options.Search) || u.FirstName.Contains(options.Search));
                }

                var totalCount = await query.CountAsync();

                var skip = (options.PageNumber - 1) * options.PageSize;

                query = query.OrderBy(u => u.FirstName);

                var users = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToListAsync();

                var result = _mapper.Map<List<UsersDto>>(users);

                _logger.LogInformation("تم تحميل المستخدمين بنجاح. العدد: {Count}", result.Count);
                return new ApiResponse<PaginatedResult<UsersDto>>(200, "تم تحميل المستخدمين بنجاح",
                    new PaginatedResult<UsersDto>(result, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحميل المستخدمين.");
                return new ApiResponse<PaginatedResult<UsersDto>>(500, "حدث خطأ أثناء تحميل المستخدمين");
            }
        }


        public async Task<ApiResponse<UsersDto>> GetUserByIdAsync(string userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.PhoneNumbers)
                    .Include(u => u.Addresses)
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    _logger.LogWarning("لم يتم العثور على المستخدم. Id: {UserId}", userId);
                    return new ApiResponse<UsersDto>(404, "المستخدم غير موجود");
                }

                var dto = _mapper.Map<UsersDto>(user);
                return new ApiResponse<UsersDto>(200, "تم استرجاع بيانات المستخدم بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء استرجاع بيانات المستخدم. Id: {UserId}", userId);
                return new ApiResponse<UsersDto>(500, "حدث خطأ أثناء استرجاع بيانات المستخدم");
            }
        }

        public async Task<ApiResponse<bool>> DeleteUserAsync(string userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("المستخدم غير موجود للحذف. Id: {UserId}", userId);
                    return new ApiResponse<bool>(404, "المستخدم غير موجود");
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف المستخدم. Id: {UserId}", userId);
                return new ApiResponse<bool>(200, "تم حذف المستخدم بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف المستخدم. Id: {UserId}", userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف المستخدم");
            }
        }

        public async Task<ApiResponse<bool>> ChangeUserRoleAsync(string userId, string newRole)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("لم يتم العثور على المستخدم لتغيير الدور. Id: {UserId}", userId);
                    return new ApiResponse<bool>(404, "المستخدم غير موجود");
                }

                user.UserRole = Enum.Parse<UserRole>(newRole);
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم تغيير دور المستخدم. Id: {UserId}, Role: {Role}", userId, newRole);
                return new ApiResponse<bool>(200, "تم تغيير دور المستخدم بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء تغيير دور المستخدم. Id: {UserId}, Role: {Role}", userId, newRole);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تغيير دور المستخدم");
            }
        }
    }
}
