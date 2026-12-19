using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Product;
using Poktco.Core.Enums;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class ProductService : IProductService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(StoreContext context, IMapper mapper, ILogger<ProductService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        #region Get All
        //public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryOptions options)
        //{
        //    try
        //    {
        //        var query = _context.Products
        //            .Include(p => p.Images)
        //            .Include(p => p.Discount)
        //            .Include(p => p.Reviews)
        //            .AsQueryable();

        //        if (!string.IsNullOrWhiteSpace(options.Search))
        //            query = query.Where(p => p.Name.Contains(options.Search));

        //        if (options.BrandId.HasValue)
        //            query = query.Where(p => p.BrandId == options.BrandId.Value);

        //        if (options.CategoryId.HasValue)
        //            query = query.Where(p => p.CategoryId == options.CategoryId.Value);

        //        if (!string.IsNullOrWhiteSpace(options.SortField))
        //        {
        //            query = options.SortField.ToLower() switch
        //            {
        //                "name" => options.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
        //                "price" => options.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
        //                _ => options.SortDescending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
        //            };
        //        }

        //        var totalCount = await query.CountAsync();
        //        var skip = (options.PageNumber - 1) * options.PageSize;

        //        var data = await query.Skip(skip).Take(options.PageSize).ToListAsync();
        //        var dtoList = _mapper.Map<List<ProductDto>>(data);

        //        return new ApiResponse<PaginatedResult<ProductDto>>(200, "تم جلب المنتجات بنجاح",
        //            new PaginatedResult<ProductDto>(dtoList, totalCount, options.PageNumber, options.PageSize));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء جلب جميع المنتجات.");
        //        return new ApiResponse<PaginatedResult<ProductDto>>(500, "حدث خطأ أثناء جلب المنتجات.");
        //    }
        //} 
        #endregion

        public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryOptions options)
        {
            try
            {
                var now = DateTime.UtcNow;

                // check if CategoryId is provided and exists
                if (options.CategoryId.HasValue)
                {
                    var categoryExists = await _context.Categories
                        .AnyAsync(c => c.Id == options.CategoryId.Value);

                    if (!categoryExists)
                        return new ApiResponse<PaginatedResult<ProductDto>>(404, "التصنيف غير موجود.");
                }

                // check if BrandId is provided and exists
                if (options.BrandId.HasValue)
                {
                    var brandExists = await _context.Brands
                        .AnyAsync(b => b.Id == options.BrandId.Value);

                    if (!brandExists)
                        return new ApiResponse<PaginatedResult<ProductDto>>(404, "الماركة غير موجودة.");
                }

                // select products with FinalPrice calculated
                //var query = _context.Products
                //    .Include(p => p.Images)
                //    .Include(p => p.Discount)
                //    .Include(p => p.Reviews)
                //    .Select(p => new
                //    {
                //        Product = p,
                //        FinalPrice = p.Discount != null && p.Discount.IsActive &&
                //                     p.Discount.StartDate <= now && p.Discount.EndDate >= now
                //            ? (p.Discount.DiscountType == DiscountType.Percentage
                //                ? p.Price - (p.Price * (p.Discount.Value / 100))
                //                : p.Price - p.Discount.Value)
                //            : p.Price
                //    });

                var query = _context.Products
                   .Include(p => p.Images)
                   .Include(p => p.Discount)
                   .Include(p => p.Reviews)
                   
                   .Select(p => new ProductDto
                   {
                       Id = p.Id,
                       Name = p.Name,
                       Slug = p.Slug,
                       Price = p.Price,
                       DiscountType = p.Discount != null && p.Discount.IsActive &&
                                      p.Discount.StartDate <= now && p.Discount.EndDate >= now
                           ? p.Discount.DiscountType
                           : null,
                       DiscountValue = p.Discount != null && p.Discount.IsActive &&
                                       p.Discount.StartDate <= now && p.Discount.EndDate >= now
                           ? p.Discount.Value
                           : null,
                       DiscountedPrice = p.Discount != null && p.Discount.IsActive &&
                                         p.Discount.StartDate <= now && p.Discount.EndDate >= now
                           ? (p.Discount.DiscountType == DiscountType.Percentage
                               ? p.Price - (p.Price * p.Discount.Value / 100)
                               : p.Price - p.Discount.Value)
                           : p.Price,
                       ImageUrl = p.Images.FirstOrDefault(i => i.IsActive).ImageLink ?? string.Empty,
                       ReviewCount = p.Reviews.Count,
                       MainRating = p.Reviews.Any() ? (decimal)p.Reviews.Average(r => (int)r.Rating) : 0,
                       StockQuantity = p.StockQuantity,
                       IsActive = p.IsActive,
                       SoldCount = p.FakeSoldCount,
                       BrandId = p.BrandId,
                       CategoryId = p.CategoryId,

                   });


                // Filter With name or search term
                if (!string.IsNullOrWhiteSpace(options.Search))
                    query = query.Where(p => p.Name.Contains(options.Search));

                // Filter With BrandId
                if (options.BrandId.HasValue)
                    query = query.Where(p => p.BrandId == options.BrandId.Value);

                // Filter With CategoryId
                if (options.CategoryId.HasValue)
                    query = query.Where(p => p.CategoryId == options.CategoryId.Value);

                // Filter With Min and Max Amount
                if (options.MinAmount.HasValue)
                    query = query.Where(p => p.DiscountedPrice >= options.MinAmount.Value);

                if (options.MaxAmount.HasValue)
                    query = query.Where(p => p.DiscountedPrice <= options.MaxAmount.Value);


                // ordering
                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending
                            ? query.OrderByDescending(p => p.Name)
                            : query.OrderBy(p => p.Name),

                        "price" => options.SortDescending
                            ? query.OrderByDescending(p => p.DiscountedPrice)
                            : query.OrderBy(p => p.DiscountedPrice),

                        "date" => options.SortDescending
                            ? query.OrderByDescending(p => p.Id) 
                            : query.OrderBy(p => p.Id),

                        _ => options.SortDescending
                            ? query.OrderByDescending(p => p.Id)
                            : query.OrderBy(p => p.Id)
                    };
                }


                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                // retrieve products with FinalPrice
                var data = await query
                  .Skip(skip)
                  .Take(options.PageSize)
                  .ToListAsync();


                var dtoList = _mapper.Map<List<ProductDto>>(data);

                return new ApiResponse<PaginatedResult<ProductDto>>(200, "تم جلب المنتجات بنجاح",
                    new PaginatedResult<ProductDto>(dtoList, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب جميع المنتجات.");
                return new ApiResponse<PaginatedResult<ProductDto>>(500, "حدث خطأ أثناء جلب المنتجات.");
            }
        }


        public async Task<ApiResponse<ProductDetailsDto>> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Reviews).ThenInclude(r => r.User)
                    .Include(p => p.Category)
                    .Include(p => p.Favorites)
                    .AsSplitQuery()
                    .Include(p => p.Brand)
                    .Include(p => p.Discount)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                {
                    _logger.LogWarning("المنتج غير موجود. Id: {ProductId}", id);
                    return new ApiResponse<ProductDetailsDto>(404, "المنتج غير موجود.");
                }

                var dto = _mapper.Map<ProductDetailsDto>(product);
                _logger.LogInformation("تم جلب المنتج بنجاح. Id: {ProductId}", id);
                return new ApiResponse<ProductDetailsDto>(200, "تم جلب المنتج بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب المنتج. Id: {ProductId}", id);
                return new ApiResponse<ProductDetailsDto>(500, "حدث خطأ أثناء جلب المنتج.");
            }
        }

        #region Get Discounted
        //public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetDiscountedProductsAsync(QueryOptions options)
        //{
        //    try
        //    {
        //        var now = DateTime.UtcNow;

        //        var query = _context.Products
        //            .Include(p => p.Images)
        //            .Include(p => p.Discount)
        //            .Include(p => p.Reviews)
        //            .Where(p =>
        //                p.IsActive &&
        //                p.Discount != null &&
        //                p.Discount.IsActive &&
        //                p.Discount.StartDate <= now &&
        //                p.Discount.EndDate >= now
        //            );

        //        if (!string.IsNullOrWhiteSpace(options.Search))
        //            query = query.Where(p => p.Name.Contains(options.Search));

        //        if (!string.IsNullOrWhiteSpace(options.SortField))
        //        {
        //            query = options.SortField.ToLower() switch
        //            {
        //                "name" => options.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
        //                "price" => options.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
        //                _ => options.SortDescending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
        //            };
        //        }

        //        var totalCount = await query.CountAsync();
        //        var skip = (options.PageNumber - 1) * options.PageSize;

        //        var products = await query.Skip(skip).Take(options.PageSize).ToListAsync();
        //        var dtoList = _mapper.Map<List<ProductDto>>(products);

        //        return new ApiResponse<PaginatedResult<ProductDto>>(200, "تم جلب المنتجات المخفضة بنجاح",
        //            new PaginatedResult<ProductDto>(dtoList, totalCount, options.PageNumber, options.PageSize));
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "حدث خطأ أثناء جلب المنتجات المخفضة.");
        //        return new ApiResponse<PaginatedResult<ProductDto>>(500, "حدث خطأ أثناء جلب المنتجات المخفضة.");
        //    }
        //}

        #endregion

        public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetDiscountedProductsAsync(ProductQueryOptions options)
        {
            try
            {
                var now = DateTime.UtcNow;

                // check if CategoryId is provided and exists
                if (options.CategoryId.HasValue)
                {
                    var categoryExists = await _context.Categories
                        .AnyAsync(c => c.Id == options.CategoryId.Value);

                    if (!categoryExists)
                        return new ApiResponse<PaginatedResult<ProductDto>>(404, "التصنيف غير موجود.");
                }

                // check if BrandId is provided and exists
                if (options.BrandId.HasValue)
                {
                    var brandExists = await _context.Brands
                        .AnyAsync(b => b.Id == options.BrandId.Value);

                    if (!brandExists)
                        return new ApiResponse<PaginatedResult<ProductDto>>(404, "الماركة غير موجودة.");
                }
                // Select products with FinalPrice calculated
                var query = _context.Products
                  .Include(p => p.Images)
                  .Include(p => p.Discount)
                  .Include(p => p.Reviews)
                  .Where(p =>
                      p.IsActive &&
                      p.Discount != null &&
                      p.Discount.IsActive &&
                      p.Discount.StartDate <= now &&
                      p.Discount.EndDate >= now
                  )
                  .Select(p => new
                  {
                      Product = p,
                      FinalPrice = p.Discount != null
                          ? (p.Discount.DiscountType == DiscountType.Percentage
                              ? p.Price - (p.Price * (p.Discount.Value / 100))
                              : p.Price - p.Discount.Value)
                          : p.Price
                  });


                //  Filter With Name or Search Term
                if (!string.IsNullOrWhiteSpace(options.Search))
                    query = query.Where(p => p.Product.Name.Contains(options.Search));

                // Filter With CategoryId
                if (options.CategoryId.HasValue)
                    query = query.Where(p => p.Product.CategoryId == options.CategoryId.Value);

                // Filter With BrandId
                if (options.BrandId.HasValue)
                    query = query.Where(p => p.Product.BrandId == options.BrandId.Value);

                // Filter With Min and Max Amount
                if (options.MinAmount.HasValue)
                    query = query.Where(p => p.FinalPrice >= options.MinAmount.Value);

                if (options.MaxAmount.HasValue)
                    query = query.Where(p => p.FinalPrice <= options.MaxAmount.Value);

                // Ordering
                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending
                           ? query.OrderByDescending(p => p.Product.Name)
                           : query.OrderBy(p => p.Product.Name),

                        "price" => options.SortDescending
                            ? query.OrderByDescending(p => p.FinalPrice)
                            : query.OrderBy(p => p.FinalPrice),

                        "date" => options.SortDescending
                            ? query.OrderByDescending(p => p.Product.CreatedAt)
                            : query.OrderBy(p => p.Product.CreatedAt),

                        _ => options.SortDescending
                            ? query.OrderByDescending(p => p.Product.Id)
                            : query.OrderBy(p => p.Product.Id)
                    };
                }

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                // Fetch Products with FinalPrice
                var products = await query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .Select(x => x.Product)
                    .ToListAsync();

                var dtoList = _mapper.Map<List<ProductDto>>(products);

                return new ApiResponse<PaginatedResult<ProductDto>>(200, "تم جلب المنتجات المخفضة بنجاح",
                    new PaginatedResult<ProductDto>(dtoList, totalCount, options.PageNumber, options.PageSize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب المنتجات المخفضة.");
                return new ApiResponse<PaginatedResult<ProductDto>>(500, "حدث خطأ أثناء جلب المنتجات المخفضة.");
            }
        }

    }
}
