using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.DTOs.Cart;
using Poktco.Core.Enums;
using Poktco.Core.Helpers;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe
{
    public class CartService : ICartService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CartService> _logger;
        
        public CartService(StoreContext context, IMapper mapper, ILogger<CartService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<CartResultWithTotalDto>> GetUserCartAsync(string userId, QueryOptions options)
        {
            try
            {
                var cart = await _context.Carts
                   .Include(c => c.Items)
                       .ThenInclude(i => i.Product)
                           .ThenInclude(p => p.Images)
                   .Include(c => c.Items)
                       .ThenInclude(i => i.Product)
                           .ThenInclude(p => p.Discount) 
                   .FirstOrDefaultAsync(c => c.UserId == userId);


                if (cart == null || cart.Items == null || !cart.Items.Any())
                    return new ApiResponse<CartResultWithTotalDto>(404, "عربة التسوق فارغة أو غير موجودة.");


                var totalAmount = cart.Items.Sum(i =>
                {
                    var discountedPrice = i.Product.GetLiveDiscountedPrice();
                    return discountedPrice * i.Quantity;
                });


                var query = cart.Items.AsQueryable();

                if (!string.IsNullOrWhiteSpace(options.Search))
                    query = query.Where(i => i.Product != null && i.Product.Name != null && i.Product.Name.Contains(options.Search));


                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending
                            ? query.OrderByDescending(i => i.Product.Name)
                            : query.OrderBy(i => i.Product.Name),

                        "price" => options.SortDescending
                            ? query.OrderByDescending(i => i.Product.Price)
                            : query.OrderBy(i => i.Product.Price),

                        "quantity" => options.SortDescending
                            ? query.OrderByDescending(i => i.Quantity)
                            : query.OrderBy(i => i.Quantity),

                        _ => options.SortDescending
                            ? query.OrderByDescending(i => i.Id)
                            : query.OrderBy(i => i.Id)
                    };
                }

                var totalCount = query.Count();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var paginatedItems = query
                    .Skip(skip)
                    .Take(options.PageSize)
                    .ToList();


                foreach (var item in paginatedItems)
                {
                    item.OriginalPrice = item.Product.Price;
                }

                var mappedItems = _mapper.Map<List<CartItemDto>>(paginatedItems);

                var paginatedResult = new PaginatedResult<CartItemDto>(
                    mappedItems, totalCount, options.PageNumber, options.PageSize
                );

                var result = new CartResultWithTotalDto
                {
                    TotalAmount = totalAmount,
                    PaginatedItems = paginatedResult
                };

                return new ApiResponse<CartResultWithTotalDto>(200, "تم جلب عناصر العربة بنجاح.", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء جلب عناصر العربة للمستخدم {UserId}", userId);
                return new ApiResponse<CartResultWithTotalDto>(500, "حدث خطأ أثناء جلب عناصر العربة.");
            }
        }




        public async Task<ApiResponse<int>> AddToCartAsync(AddToCartDto dto, string userId)
        {
            try
            {
                var cart = await _context.Carts
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                {
                    cart = new Cart { UserId = userId };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();
                }

                var product = await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Discount)
                    .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

                if (product == null)
                    return new ApiResponse<int>(404, "المنتج غير موجود.");

                var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
                var currentQuantity = existingItem?.Quantity ?? 0;
                var totalRequested = currentQuantity + dto.Quantity;

                if (totalRequested > product.StockQuantity)
                {
                    return new ApiResponse<int>(
                        400,
                        $"الكمية المتوفرة من المنتج \"{product.Name}\" هي {product.StockQuantity}. لا يمكن طلب {totalRequested}."
                    );
                }

                if (existingItem != null)
                {
                    existingItem.Quantity += dto.Quantity;
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        ProductId = product.Id,
                        Quantity = dto.Quantity,
                        ProductNameSnapshot = product.Name ?? "",
                        ProductImageSnapshot = product.Images?.FirstOrDefault()?.ImageLink,
                        CreatedAt = DateTime.UtcNow
                    };

                    cart.Items.Add(cartItem);
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<int>(200, "تم إضافة المنتج إلى العربة بنجاح.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إضافة منتج للعربة للمستخدم {UserId}", userId);
                return new ApiResponse<int>(500, "حدث خطأ أثناء إضافة المنتج للعربة.");
            }
        }




        public async Task<ApiResponse<bool>> UpdateCartItemAsync(UpdateCartItemDto dto, string userId)
        {
            try
            {
                var cart = await _context.Carts
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                    return new ApiResponse<bool>(404, "العربة غير موجودة.");

                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.ProductId == dto.ProductId && ci.CartId == cart.Id);

                if (cartItem == null)
                    return new ApiResponse<bool>(404, "العنصر غير موجود في العربة.");

                var product = await _context.Products.FindAsync(dto.ProductId);
                if (product == null)
                    return new ApiResponse<bool>(404, "المنتج غير موجود.");

                if (dto.Quantity > product.StockQuantity)
                {
                    return new ApiResponse<bool>(
                        400,
                        $"الكمية المتوفرة من المنتج \"{product.Name}\" هي {product.StockQuantity}. لا يمكن طلب {dto.Quantity}."
                    );
                }

                cartItem.Quantity = dto.Quantity;
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم تحديث الكمية بنجاح.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث الكمية للمنتج {ProductId} للمستخدم {UserId}", dto.ProductId, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تحديث الكمية.");
            }
        }


        public async Task<ApiResponse<bool>> RemoveCartItemAsync(int productId, string userId)
        {
            try
            {
                var cart = await _context.Carts
                   .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                    return new ApiResponse<bool>(404, "العربة غير موجودة.");

                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.ProductId == productId && ci.CartId == cart.Id);

                if (cartItem == null)
                    return new ApiResponse<bool>(404, "العنصر غير موجود في العربة.");

                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم حذف العنصر بنجاح.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف العنصر للمنتج {ProductId} للمستخدم {UserId}", productId, userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف العنصر.");
            }
        }


        public async Task<ApiResponse<bool>> ClearCartAsync(string userId)
        {
            try
            {
                var cart = await _context.Carts
                    .Include(c => c.Items)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.Items.Any())
                    return new ApiResponse<bool>(404, "العربة فارغة بالفعل.");

                _context.CartItems.RemoveRange(cart.Items);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(200, "تم إفراغ العربة بنجاح.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إفراغ العربة للمستخدم {UserId}", userId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء إفراغ العربة.");
            }
        }
    }
}
