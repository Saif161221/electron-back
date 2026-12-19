using AutoMapper;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Favorite;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Poktco.Repository.Services.Programe
{
    public class FavoriteService : IFavoriteService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<FavoriteService> _logger;

        public FavoriteService(StoreContext context, IMapper mapper, ILogger<FavoriteService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> AddFavoriteAsync(CreateFavoriteDto dto, string userId)
        {
            try
            {
                var exists = await _context.Favorites
                    .AnyAsync(f => f.ProductId == dto.ProductId && f.UserId == userId);

                if (exists)
                    return new ApiResponse<int>(400, "Product already added to favorites");

                var favorite = new Favorite
                {
                    ProductId = dto.ProductId,
                    UserId = userId
                };

                _context.Favorites.Add(favorite);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Favorite added: User {UserId} → Product {ProductId}", userId, dto.ProductId);

                return new ApiResponse<int>(200, "Favorite added successfully", favorite.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding favorite for User {UserId}", userId);
                return new ApiResponse<int>(500, "An error occurred while adding to favorites");
            }
        }

        public async Task<ApiResponse<bool>> RemoveFavoriteAsync(int productId, string userId)
        {
            try
            {
                var favorite = await _context.Favorites
                    .FirstOrDefaultAsync(f => f.ProductId == productId && f.UserId == userId);

                if (favorite == null)
                    return new ApiResponse<bool>(404, "هذا المنتج غير موجود في المفضلة.");

                _context.Favorites.Remove(favorite);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم إزالة المنتج من المفضلة. رقم المنتج: {ProductId}, رقم المستخدم: {UserId}", productId, userId);

                return new ApiResponse<bool>(200, "تم حذف المنتج من المفضلة بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء حذف المنتج من المفضلة. رقم المنتج: {ProductId}, رقم المستخدم: {UserId}", productId, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف المنتج من المفضلة.");
            }
        }


        public async Task<ApiResponse<PaginatedResult<FavoriteDto>>> GetUserFavoritesAsync(string userId, QueryOptions options)
        {
            try
            {
                //var query = _context.Favorites
                //   .Include(f => f.Product)!.ThenInclude(p => p.Images)
                //   .Where(f => f.UserId == userId)
                //   .AsQueryable();

                var query = _context.Favorites
                    .Include(f => f.Product)!.ThenInclude(p => p.Images)
                    .Include(f => f.Product)!.ThenInclude(p => p.Reviews)
                    .Include(f => f.Product)!.ThenInclude(p => p.Discount)
                    .Where(f => f.UserId == userId)
                    .AsQueryable();



                // Optional search by product name
                if (!string.IsNullOrWhiteSpace(options.Search))
                {
                    query = query.Where(f => f.Product!.Name.Contains(options.Search));
                }

                // Optional sorting
                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending
                            ? query.OrderByDescending(f => f.Product!.Name)
                            : query.OrderBy(f => f.Product!.Name),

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

                var result = _mapper.Map<List<FavoriteDto>>(data);

                _logger.LogInformation("Favorites retrieved for User {UserId} - Count: {Count}", userId, result.Count);

                return new ApiResponse<PaginatedResult<FavoriteDto>>(200, "Favorites retrieved successfully",
                    new PaginatedResult<FavoriteDto>(result, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving favorites for user {UserId}", userId);
                return new ApiResponse<PaginatedResult<FavoriteDto>>(500, "An error occurred while retrieving favorites");
            }
        }
    }
}