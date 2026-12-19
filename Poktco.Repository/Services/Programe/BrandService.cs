using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Brands;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class BrandService : IBrandService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<BrandService> _logger;

        public BrandService(StoreContext context, IMapper mapper, ILogger<BrandService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<BrandDto>> GetBrandByIdAsync(int id)
        {
            try
            {

                var brand = await _context.Brands
                    .Include(b => b.Image)
                    .FirstOrDefaultAsync(b => b.Id == id); if (brand == null)
                {
                    _logger.LogWarning("Brand not found. Id: {BrandId}", id);
                    return new ApiResponse<BrandDto>(404, "Brand not found.");
                }

                var dto = _mapper.Map<BrandDto>(brand);
                _logger.LogInformation("Brand retrieved. Id: {BrandId}", id);
                return new ApiResponse<BrandDto>(200, "Brand retrieved successfully", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving brand. Id: {BrandId}", id);
                return new ApiResponse<BrandDto>(500, "An error occurred while retrieving the brand.");
            }
        }

        public async Task<ApiResponse<PaginatedResult<BrandDto>>> GetAllBrandsAsync(QueryOptions options)
        {
            try
            {
                var query = _context.Brands
                    .Include(b => b.Image)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(options.Search))
                    query = query.Where(b => b.Name.Contains(options.Search));

                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending ? query.OrderByDescending(b => b.Name) : query.OrderBy(b => b.Name),
                        _ => options.SortDescending ? query.OrderByDescending(b => b.Id) : query.OrderBy(b => b.Id)
                    };
                }

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var data = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToListAsync();

                var result = _mapper.Map<List<BrandDto>>(data);

                _logger.LogInformation("Retrieved {Count} brands. Page: {PageNumber}, PageSize: {PageSize}",
                    result.Count, options.PageNumber, options.PageSize);

                return new ApiResponse<PaginatedResult<BrandDto>>(200, "Brands retrieved successfully",
                    new PaginatedResult<BrandDto>(result, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving paginated list of brands.");
                return new ApiResponse<PaginatedResult<BrandDto>>(500, "An error occurred while retrieving brands.");
            }
        }

        public async Task<ApiResponse<BrandWithProductsDto>> GetBrandWithProductsAsync(int id)
        {
            try
            {
                //var brand = await _context.Brands
                //    .Include(b => b.Products)
                //       .ThenInclude(p => p.Images)
                //    .FirstOrDefaultAsync(b => b.Id == id);

                var brand = await _context.Brands
                   .Include(b => b.Products)
                       .ThenInclude(p => p.Images)
                   .Include(b => b.Products)
                       .ThenInclude(p => p.Reviews)
                   .FirstOrDefaultAsync(b => b.Id == id);


                if (brand == null)
                {
                    _logger.LogWarning("Brand with products not found. Id: {BrandId}", id);
                    return new ApiResponse<BrandWithProductsDto>(404, "Brand not found.");
                }

                var result = _mapper.Map<BrandWithProductsDto>(brand);
                _logger.LogInformation("Brand with products retrieved. Id: {BrandId}, ProductsCount: {Count}",
                    brand.Id, brand.Products.Count);

                return new ApiResponse<BrandWithProductsDto>(200, "Brand with products retrieved successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving brand with products. Id: {BrandId}", id);
                return new ApiResponse<BrandWithProductsDto>(500, "An error occurred while retrieving the brand with products.");
            }
        }
    }
}
