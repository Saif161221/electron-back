using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class CategoryService : ICategoryService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(StoreContext context, IMapper mapper, IFileService fileService, ILogger<CategoryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id)
        {
            try
            {
                var category = await _context.Categories
                    .Include(c => c.Image)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                {
                    _logger.LogWarning("Category not found. Id: {CategoryId}", id);
                    return new ApiResponse<CategoryDto>(404, "Category not found.");
                }

                var dto = _mapper.Map<CategoryDto>(category);
                _logger.LogInformation("Category retrieved. Id: {CategoryId}", id);
                return new ApiResponse<CategoryDto>(200, "Category retrieved successfully", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving category. Id: {CategoryId}", id);
                return new ApiResponse<CategoryDto>(500, "An error occurred while retrieving the category.");
            }
        }

        public async Task<ApiResponse<PaginatedResult<CategoryDto>>> GetAllCategoriesAsync(QueryOptions options)
        {
            try
            {
                var query = _context.Categories.Include(c => c.Image).AsQueryable();

                if (!string.IsNullOrWhiteSpace(options.Search))
                    query = query.Where(c => c.Name.Contains(options.Search));

                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
                        _ => options.SortDescending ? query.OrderByDescending(c => c.Id) : query.OrderBy(c => c.Id)
                    };
                }

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var data = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToListAsync();

                var result = _mapper.Map<List<CategoryDto>>(data);

                _logger.LogInformation("Retrieved {Count} categories. Page: {PageNumber}, PageSize: {PageSize}",
                    result.Count, options.PageNumber, options.PageSize);

                return new ApiResponse<PaginatedResult<CategoryDto>>(200, "Categories retrieved successfully",
                    new PaginatedResult<CategoryDto>(result, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving categories.");
                return new ApiResponse<PaginatedResult<CategoryDto>>(500, "An error occurred while retrieving categories.");
            }
        }

        public async Task<ApiResponse<CategoryWithProductsDto>> GetCategoryWithProductsAsync(int id)
        {
            try
            {
                var category = await _context.Categories
                   .Include(c => c.Image) 
                   .Include(c => c.Products)
                       .ThenInclude(p => p.Images) 
                   .Include(c => c.Products)
                       .ThenInclude(p => p.Reviews) 
                   .Include(c => c.Products)
                       .ThenInclude(p => p.Discount) 
                   .FirstOrDefaultAsync(c => c.Id == id);

                if (category == null)
                {
                    _logger.LogWarning("Category with products not found. Id: {CategoryId}", id);
                    return new ApiResponse<CategoryWithProductsDto>(404, "Category not found.");
                }

                var result = _mapper.Map<CategoryWithProductsDto>(category);

                _logger.LogInformation("Category with products retrieved. Id: {CategoryId}, ProductsCount: {Count}",
                    category.Id, category.Products.Count);

                return new ApiResponse<CategoryWithProductsDto>(200, "Category with products retrieved successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving category with products. Id: {CategoryId}", id);
                return new ApiResponse<CategoryWithProductsDto>(500, "An error occurred while retrieving the category with products.");
            }
        }
    }
}
