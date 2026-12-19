using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Favorite;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminFavoriteService : IAdminFavoriteService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AdminFavoriteService> _logger;

        public AdminFavoriteService(StoreContext context, IMapper mapper, ILogger<AdminFavoriteService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PaginatedResult<FavoriteAdminDto>>> GetAllFavoritesForAdminAsync(QueryOptions options)
        {
            try
            {
                var query = _context.Favorites
                    .Where(f => f.Product != null && f.User != null) 
                    .Include(f => f.Product)!.ThenInclude(p => p.Images)
                    .Include(f => f.User)
                    .AsQueryable();

                // Search
                if (!string.IsNullOrWhiteSpace(options.Search))
                {
                    query = query.Where(f =>
                        f.Product != null && f.Product.Name.Contains(options.Search) ||
                        f.User != null && f.User.Email.Contains(options.Search));
                }

                // Sorting
                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "product" => options.SortDescending
                            ? query.OrderByDescending(f => f.Product!.Name)
                            : query.OrderBy(f => f.Product!.Name),

                        "user" => options.SortDescending
                            ? query.OrderByDescending(f => f.User!.FirstName)
                            : query.OrderBy(f => f.User!.FirstName),

                        "createdat" => options.SortDescending
                            ? query.OrderByDescending(f => f.CreatedAt)
                            : query.OrderBy(f => f.CreatedAt),

                        _ => options.SortDescending
                            ? query.OrderByDescending(f => f.Id)
                            : query.OrderBy(f => f.Id)
                    };
                }

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var data = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToListAsync();

                var result = _mapper.Map<List<FavoriteAdminDto>>(data);

                return new ApiResponse<PaginatedResult<FavoriteAdminDto>>(200, "Favorites loaded successfully",
                    new PaginatedResult<FavoriteAdminDto>(result, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all favorites for admin");
                return new ApiResponse<PaginatedResult<FavoriteAdminDto>>(500, "An error occurred while loading favorites");
            }
        }

    }
}
