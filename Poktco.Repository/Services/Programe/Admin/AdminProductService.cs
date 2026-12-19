using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Product;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Core.Services;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Poktco.Core.Common.Poktco.Core.Common;
using Poktco.Core.Enums;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminProductService : IAdminProductService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILogger<AdminProductService> _logger;

        public AdminProductService(StoreContext context, IMapper mapper, IFileService fileService, ILogger<AdminProductService> logger)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateProductAsync(CreateProductDto dto)
        {
            try
            {
                if (!await _context.Brands.AnyAsync(b => b.Id == dto.BrandId))
                {
                    _logger.LogWarning("الماركة غير موجودة. BrandId: {BrandId}", dto.BrandId);
                    return new ApiResponse<int>(404, "الماركة غير موجودة");
                }

                if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
                {
                    _logger.LogWarning("الفئة غير موجودة. CategoryId: {CategoryId}", dto.CategoryId);
                    return new ApiResponse<int>(404, "الفئة غير موجودة");
                }

                if (await _context.Products.AnyAsync(p => p.Name == dto.Name))
                {
                    _logger.LogWarning("اسم المنتج موجود بالفعل: {ProductName}", dto.Name);
                    return new ApiResponse<int>(400, $"يوجد منتج بنفس الاسم: {dto.Name}");
                }

                var product = _mapper.Map<Product>(dto);
                product.Slug = SlugHelper.GenerateSlug(dto.Name) + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);

                var images = new List<Image>();
                if (dto.ImageFiles != null)
                {
                    foreach (var file in dto.ImageFiles)
                    {
                        var result = await _fileService.SaveImageAsync(file, "Products");
                        if (!result.Success)
                        {
                            _logger.LogWarning("فشل رفع الصورة: {FileName}", file.FileName);
                            return new ApiResponse<int>(400, result.Message);
                        }
                        images.Add(new Image { ImageLink = $"/Images/Products/{result.FileName}", IsActive = true });
                    }
                }
                if (dto.ImageUrls != null)
                {
                    foreach (var url in dto.ImageUrls)
                    {
                        images.Add(new Image { ImageLink = url, IsActive = true });
                    }
                }
                product.Images = images;

                if (dto.Discount != null && dto.Discount.DiscountType != DiscountType.None)
                {
                    if (dto.Discount.Value <= 0)
                        return new ApiResponse<int>(400, "قيمة الخصم يجب أن تكون أكبر من صفر");

                    if (dto.Discount.EndDate <= dto.Discount.StartDate)
                        return new ApiResponse<int>(400, "تاريخ نهاية الخصم يجب أن يكون بعد تاريخ البدء");

                    if (dto.Discount.DiscountType == DiscountType.Value && dto.Discount.Value == dto.Price)
                        return new ApiResponse<int>(400, "قيمة الخصم لا يجب أن تساوي سعر المنتج");

                    if (dto.Discount.DiscountType == DiscountType.Percentage && dto.Discount.Value == 100)
                        return new ApiResponse<int>(400, "نسبة الخصم لا يجب أن تكون 100%");

                    dto.Discount.StartDate = dto.Discount.StartDate.ToUniversalTime();
                    dto.Discount.EndDate = dto.Discount.EndDate.ToUniversalTime();

                    product.Discount = _mapper.Map<Discount>(dto.Discount);
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                _logger.LogInformation("تم إنشاء المنتج بنجاح. ProductId: {ProductId}", product.Id);
                return new ApiResponse<int>(200, "تم إنشاء المنتج بنجاح", product.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء المنتج");
                return new ApiResponse<int>(500, "حدث خطأ أثناء إنشاء المنتج");
            }
        }

        //public async Task<ApiResponse<bool>> UpdateProductAsync(UpdateProductDto dto)
        //{
        //    try
        //    {
        //        var product = await _context.Products.Include(p => p.Images).Include(p => p.Discount).FirstOrDefaultAsync(p => p.Id == dto.Id);
        //        if (product == null)
        //            return new ApiResponse<bool>(404, "المنتج غير موجود");


        //        if (await _context.Products.AnyAsync(p => p.Name == dto.Name && p.Id != dto.Id))
        //        {
        //            _logger.LogWarning("اسم المنتج مستخدم في منتج آخر: {ProductName}", dto.Name);
        //            return new ApiResponse<bool>(400, $"يوجد منتج آخر بنفس الاسم: {dto.Name}");
        //        }


        //        _mapper.Map(dto, product);
        //        product.Slug = SlugHelper.GenerateSlug(dto.Name) + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);

        //        // If user send new photo Delete old image
        //        if ((dto.NewImageFiles != null && dto.NewImageFiles.Any()) ||
        //            (dto.NewImageUrls != null && dto.NewImageUrls.Any()))
        //        {
        //            if (product.Images != null && product.Images.Any())
        //            {
        //                _context.Images.RemoveRange(product.Images);
        //            }
        //        }


        //        if (dto.NewImageFiles != null)
        //        {
        //            foreach (var file in dto.NewImageFiles)
        //            {
        //                var result = await _fileService.SaveImageAsync(file, "Products");
        //                if (!result.Success)
        //                    return new ApiResponse<bool>(400, result.Message);
        //                product.Images.Add(new Image { ImageLink = $"/Images/Products/{result.FileName}", IsActive = true });
        //            }
        //        }
        //        if (dto.NewImageUrls != null)
        //        {
        //            foreach (var url in dto.NewImageUrls)
        //            {
        //                product.Images.Add(new Image { ImageLink = url, IsActive = true });
        //            }
        //        }

        //        if (dto.Discount != null)
        //        {
        //            if (dto.Discount.Value <= 0)
        //                return new ApiResponse<bool>(400, "قيمة الخصم يجب أن تكون أكبر من صفر");

        //            if (dto.Discount.EndDate <= dto.Discount.StartDate)
        //                return new ApiResponse<bool>(400, "تاريخ نهاية الخصم يجب أن يكون بعد تاريخ البدء");

        //            if (dto.Discount.DiscountType == DiscountType.Value && dto.Discount.Value == dto.Price)
        //                return new ApiResponse<bool>(400, "قيمة الخصم لا يجب أن تساوي سعر المنتج");

        //            if (dto.Discount.DiscountType == DiscountType.Percentage && dto.Discount.Value == 100)
        //                return new ApiResponse<bool>(400, "نسبة الخصم لا يجب أن تكون 100%");

        //            dto.Discount.StartDate = dto.Discount.StartDate.ToUniversalTime();
        //            dto.Discount.EndDate = dto.Discount.EndDate.ToUniversalTime();

        //            if (product.Discount != null)
        //                _mapper.Map(dto.Discount, product.Discount);
        //            else
        //                product.Discount = _mapper.Map<Discount>(dto.Discount);
        //        }
        //        else
        //        {
        //            product.Discount = null;
        //        }


        //        await _context.SaveChangesAsync();
        //        return new ApiResponse<bool>(200, "تم تعديل المنتج بنجاح", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "خطأ أثناء تعديل المنتج Id: {ProductId}", dto.Id);
        //        return new ApiResponse<bool>(500, "حدث خطأ أثناء تعديل المنتج");
        //    }
        //}

        public async Task<ApiResponse<bool>> UpdateProductAsync(UpdateProductDto dto)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Discount)
                    .FirstOrDefaultAsync(p => p.Id == dto.Id);

                if (product == null)
                    return new ApiResponse<bool>(404, "المنتج غير موجود");

                if (await _context.Products.AnyAsync(p => p.Name == dto.Name && p.Id != dto.Id))
                {
                    _logger.LogWarning("اسم المنتج مستخدم في منتج آخر: {ProductName}", dto.Name);
                    return new ApiResponse<bool>(400, $"يوجد منتج آخر بنفس الاسم: {dto.Name}");
                }

                _mapper.Map(dto, product);
                product.Slug = SlugHelper.GenerateSlug(dto.Name) + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);

                // If user send new photo Delete old image
                if ((dto.NewImageFiles != null && dto.NewImageFiles.Any()) ||
                    (dto.NewImageUrls != null && dto.NewImageUrls.Any()))
                {
                    if (product.Images != null && product.Images.Any())
                    {
                        _context.Images.RemoveRange(product.Images);
                    }
                }

                if (dto.NewImageFiles != null)
                {
                    foreach (var file in dto.NewImageFiles)
                    {
                        var result = await _fileService.SaveImageAsync(file, "Products");
                        if (!result.Success)
                            return new ApiResponse<bool>(400, result.Message);

                        product.Images.Add(new Image
                        {
                            ImageLink = $"/Images/Products/{result.FileName}",
                            IsActive = true
                        });
                    }
                }

                if (dto.NewImageUrls != null)
                {
                    foreach (var url in dto.NewImageUrls)
                    {
                        product.Images.Add(new Image
                        {
                            ImageLink = url,
                            IsActive = true
                        });
                    }
                }

                #region Discount
                if (dto.Discount != null && dto.Discount.IsActive)
                {
                    if (dto.Discount.Value <= 0)
                        return new ApiResponse<bool>(400, "قيمة الخصم يجب أن تكون أكبر من صفر");

                    if (dto.Discount.EndDate <= dto.Discount.StartDate)
                        return new ApiResponse<bool>(400, "تاريخ نهاية الخصم يجب أن يكون بعد تاريخ البدء");

                    if (dto.Discount.DiscountType == DiscountType.Value && dto.Discount.Value == dto.Price)
                        return new ApiResponse<bool>(400, "قيمة الخصم لا يجب أن تساوي سعر المنتج");

                    if (dto.Discount.DiscountType == DiscountType.Percentage && dto.Discount.Value == 100)
                        return new ApiResponse<bool>(400, "نسبة الخصم لا يجب أن تكون 100%");

                    dto.Discount.StartDate = dto.Discount.StartDate.ToUniversalTime();
                    dto.Discount.EndDate = dto.Discount.EndDate.ToUniversalTime();

                    if (product.Discount != null)
                        _mapper.Map(dto.Discount, product.Discount);
                    else
                        product.Discount = _mapper.Map<Discount>(dto.Discount);
                }
                else
                {
                    product.Discount = null;
                }
                #endregion

                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(200, "تم تعديل المنتج بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تعديل المنتج Id: {ProductId}", dto.Id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تعديل المنتج");
            }
        }


        #region Delete 
        //public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
        //{
        //    try
        //    {
        //        var product = await _context.Products
        //            .Include(p => p.Images)
        //            .FirstOrDefaultAsync(p => p.Id == id);

        //        if (product == null)
        //        {
        //            _logger.LogWarning("محاولة حذف منتج غير موجود. ProductId: {ProductId}", id);
        //            return new ApiResponse<bool>(404, "المنتج غير موجود");
        //        }

        //        var favorites = await _context.Favorites
        //            .Where(f => f.ProductId == id)
        //            .ToListAsync();

        //        if (favorites.Any())
        //        {
        //            _context.Favorites.RemoveRange(favorites);
        //            _logger.LogInformation("تم حذف {Count} من المفضلات المرتبطة بالمنتج. ProductId: {ProductId}", favorites.Count, id);
        //        }

        //        _context.Products.Remove(product);
        //        await _context.SaveChangesAsync();

        //        _logger.LogInformation("تم حذف المنتج بنجاح. ProductId: {ProductId}", id);
        //        return new ApiResponse<bool>(200, "تم حذف المنتج وجميع المفضلات المرتبطة به بنجاح", true);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "خطأ أثناء حذف المنتج. ProductId: {ProductId}", id);
        //        return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف المنتج");
        //    }
        //} 
        #endregion

        public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                {
                    _logger.LogWarning("محاولة حذف منتج غير موجود. ProductId: {ProductId}", id);
                    return new ApiResponse<bool>(404, "المنتج غير موجود");
                }

                var cartItems = await _context.CartItems
                    .Where(ci => ci.ProductId == id)
                    .ToListAsync();

                if (cartItems.Any())
                {
                    _context.CartItems.RemoveRange(cartItems);
                    _logger.LogInformation("تم حذف {Count} من العناصر المرتبطة بالمنتج في العربيات. ProductId: {ProductId}", cartItems.Count, id);
                }

                var favorites = await _context.Favorites
                    .Where(f => f.ProductId == id)
                    .ToListAsync();

                if (favorites.Any())
                {
                    _context.Favorites.RemoveRange(favorites);
                    _logger.LogInformation("تم حذف {Count} من المفضلات المرتبطة بالمنتج. ProductId: {ProductId}", favorites.Count, id);
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف المنتج بنجاح. ProductId: {ProductId}", id);
                return new ApiResponse<bool>(200, "تم حذف المنتج وجميع العلاقات المرتبطة به بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف المنتج. ProductId: {ProductId}", id);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف المنتج");
            }
        }


        public async Task<ApiResponse<ProductAdminDetailsDto>> GetProductDetailsForAdminAsync(int id)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Reviews).ThenInclude(r => r.User)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Include(p => p.Discount)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (product == null)
                    return new ApiResponse<ProductAdminDetailsDto>(404, "المنتج غير موجود");

                var dto = _mapper.Map<ProductAdminDetailsDto>(product);
                return new ApiResponse<ProductAdminDetailsDto>(200, "تم جلب بيانات المنتج بنجاح", dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب تفاصيل المنتج للوحة التحكم Id: {ProductId}", id);
                return new ApiResponse<ProductAdminDetailsDto>(500, "حدث خطأ أثناء جلب المنتج");
            }
        }

        public async Task<ApiResponse<PaginatedResult<ProductAdminDetailsDto>>> GetAllProductDetailsForAdminAsync(QueryOptions options)
        {
            try
            {
                var query = _context.Products
                    .Include(p => p.Images)
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Include(p => p.Discount)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(options.Search))
                    query = query.Where(p => p.Name.Contains(options.Search));

                if (!string.IsNullOrWhiteSpace(options.SortField))
                {
                    query = options.SortField.ToLower() switch
                    {
                        "name" => options.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                        "price" => options.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                        _ => options.SortDescending ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
                    };
                }

                var totalCount = await query.CountAsync();
                var skip = (options.PageNumber - 1) * options.PageSize;

                var data = await query.Skip(skip).Take(options.PageSize).ToListAsync();

                var dtoList = _mapper.Map<List<ProductAdminDetailsDto>>(data);
                var paginatedResult = new PaginatedResult<ProductAdminDetailsDto>(dtoList, totalCount, options.PageNumber, options.PageSize);

                return new ApiResponse<PaginatedResult<ProductAdminDetailsDto>>(200, "تم جلب المنتجات بنجاح", paginatedResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء جلب جميع المنتجات للوحة التحكم");
                return new ApiResponse<PaginatedResult<ProductAdminDetailsDto>>(500, "حدث خطأ أثناء جلب المنتجات");
            }
        }

        public async Task<ApiResponse<bool>> AddOrUpdateDiscountAsync(int productId, ProductDiscountDto dto)
        {
            try
            {
                var product = await _context.Products.Include(p => p.Discount).FirstOrDefaultAsync(p => p.Id == productId);
                if (product == null)
                    return new ApiResponse<bool>(404, "المنتج غير موجود");

                dto.StartDate = dto.StartDate.ToUniversalTime();
                dto.EndDate = dto.EndDate.ToUniversalTime();

                if (product.Discount != null)
                {
                    _mapper.Map(dto, product.Discount);
                }
                else
                {
                    product.Discount = _mapper.Map<Discount>(dto);
                }

                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(200, "تم إضافة/تحديث الخصم بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تعديل الخصم للمنتج Id: {ProductId}", productId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء تعديل الخصم");
            }
        }

        public async Task<ApiResponse<bool>> RemoveDiscountAsync(int productId)
        {
            try
            {
                var product = await _context.Products.Include(p => p.Discount).FirstOrDefaultAsync(p => p.Id == productId);
                if (product == null)
                    return new ApiResponse<bool>(404, "المنتج غير موجود");

                product.Discount = null;
                await _context.SaveChangesAsync();
                return new ApiResponse<bool>(200, "تم إزالة الخصم بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء إزالة الخصم من المنتج Id: {ProductId}", productId);
                return new ApiResponse<bool>(500, "حدث خطأ أثناء إزالة الخصم");
            }
        }

        public async Task<ApiResponse<byte[]>> ExportProductsToExcelAsync()
        {
            try
            {
                var products = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Include(p => p.Discount)
                    .Include(p => p.Images)
                    .Include(p => p.Reviews)
                    .ToListAsync();

                var productDtos = _mapper.Map<List<ProductAdminDetailsDto>>(products);

                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("Products");

                // Create headers
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "الاسم";
                worksheet.Cell(1, 3).Value = "الوصف";
                worksheet.Cell(1, 4).Value = "السعر قبل الخصم";
                worksheet.Cell(1, 5).Value = "السعر بعد الخصم";
                worksheet.Cell(1, 6).Value = "نوع الخصم";
                worksheet.Cell(1, 7).Value = "قيمة الخصم";
                worksheet.Cell(1, 8).Value = "تاريخ بداية الخصم";
                worksheet.Cell(1, 9).Value = "تاريخ نهاية الخصم";
                worksheet.Cell(1, 10).Value = "اسم الفئة";
                worksheet.Cell(1, 11).Value = "اسم الماركة";
                worksheet.Cell(1, 12).Value = "الكمية بالمخزون";
                worksheet.Cell(1, 13).Value = "الكود SKU";
                worksheet.Cell(1, 14).Value = "تاريخ الإنشاء";
                worksheet.Cell(1, 15).Value = "مفعل؟";
                worksheet.Cell(1, 16).Value = "عدد المراجعات";
                worksheet.Cell(1, 17).Value = "متوسط التقييم";
                worksheet.Cell(1, 18).Value = "العدد المباع (وهمي)";
                worksheet.Cell(1, 19).Value = "العدد المباع (حقيقي)";

                int row = 2;
                foreach (var p in productDtos)
                {
                    var originalProduct = products[row - 2]; // Same index mapping
                    var price = originalProduct.Price;

                    worksheet.Cell(row, 1).Value = p.Id;
                    worksheet.Cell(row, 2).Value = p.Name;
                    worksheet.Cell(row, 3).Value = p.Description;
                    worksheet.Cell(row, 4).Value = price;

                    var discountedPrice = p.HasDiscount && p.DiscountDto.IsActive
                        ? (p.DiscountDto.DiscountType == DiscountType.Percentage
                            ? price - (price * p.DiscountDto.Value / 100)
                            : price - p.DiscountDto.Value)
                        : price;

                    worksheet.Cell(row, 5).Value = discountedPrice;
                    worksheet.Cell(row, 6).Value = p.DiscountDto.DiscountType.ToString();
                    worksheet.Cell(row, 7).Value = p.DiscountDto.Value;
                    worksheet.Cell(row, 8).Value = p.DiscountDto.StartDate.ToString("yyyy-MM-dd");
                    worksheet.Cell(row, 9).Value = p.DiscountDto.EndDate.ToString("yyyy-MM-dd");
                    worksheet.Cell(row, 10).Value = p.CategoryName;
                    worksheet.Cell(row, 11).Value = p.BrandName;
                    worksheet.Cell(row, 12).Value = p.StockQuantity;
                    worksheet.Cell(row, 13).Value = p.SKU;
                    worksheet.Cell(row, 14).Value = p.CreatedAt.ToString("yyyy-MM-dd");
                    worksheet.Cell(row, 15).Value = p.IsActive ? "نعم" : "لا";
                    worksheet.Cell(row, 16).Value = p.ReviewCount;
                    worksheet.Cell(row, 17).Value = p.MainRating;
                    worksheet.Cell(row, 18).Value = p.SoldCount;
                    worksheet.Cell(row, 19).Value = p.RealSoldCount;

                    row++;
                }

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);

                var fileBytes = stream.ToArray();

                return new ApiResponse<byte[]>(200, "تم تصدير البيانات بنجاح", fileBytes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تصدير المنتجات إلى ملف Excel");
                return new ApiResponse<byte[]>(500, "حدث خطأ أثناء تصدير المنتجات");
            }
        }

        public async Task<ApiResponse<List<CreateProductDto>>> ImportProductsFromExcelAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new ApiResponse<List<CreateProductDto>>(400, "الملف غير صالح");

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                using var workbook = new XLWorkbook(stream);
                var worksheet = workbook.Worksheet(1);

                var productDtos = new List<CreateProductDto>();

                foreach (var row in worksheet.RowsUsed().Skip(1))
                {
                    try
                    {
                        var name = row.Cell(1).GetValue<string>()?.Trim();
                        var description = row.Cell(2).GetValue<string>()?.Trim();

                        decimal.TryParse(row.Cell(3).GetValue<string>()?.Trim(), out var price);
                        int.TryParse(row.Cell(4).GetValue<string>()?.Trim(), out var stockQuantity);

                        var sku = row.Cell(5).GetValue<string>()?.Trim();
                        var isActive = row.Cell(6).GetValue<string>()?.Trim() == "نعم";

                        var categoryName = row.Cell(7).GetValue<string>()?.Trim();
                        var brandName = row.Cell(8).GetValue<string>()?.Trim();

                        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == categoryName);
                        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Name == brandName);

                        if (category == null || brand == null)
                        {
                            _logger.LogWarning("لم يتم العثور على الفئة أو الماركة للمنتج: {Name}", name);
                            continue;
                        }

                        ProductDiscountDto? discountDto = null;
                        var discountTypeStr = row.Cell(9).GetValue<string>()?.Trim();

                        if (!string.IsNullOrWhiteSpace(discountTypeStr))
                        {
                            DiscountType discountType = discountTypeStr == "نسبة" ? DiscountType.Percentage : DiscountType.Value;

                            decimal.TryParse(row.Cell(10).GetValue<string>()?.Trim(), out var discountValue);

                            DateTime.TryParse(row.Cell(11).GetValue<string>()?.Trim(), out var startDate);
                            DateTime.TryParse(row.Cell(12).GetValue<string>()?.Trim(), out var endDate);

                            var discountIsActiveStr = row.Cell(13).GetValue<string>()?.Trim();
                            var discountIsActive = discountIsActiveStr == "نعم";

                            discountDto = new ProductDiscountDto
                            {
                                DiscountType = discountType,
                                Value = discountValue,
                                StartDate = startDate,
                                EndDate = endDate,
                                IsActive = discountIsActive
                            };
                        }

                        int.TryParse(row.Cell(14).GetValue<string>()?.Trim(), out var soldCount);

                        var existingProduct = await _context.Products
                             .Include(p => p.Discount)
                             .FirstOrDefaultAsync(p => p.Name == name);


                        if (existingProduct != null)
                        {
                            existingProduct.Description = description;
                            existingProduct.Price = price;
                            existingProduct.StockQuantity = stockQuantity;
                            existingProduct.IsActive = isActive;
                            existingProduct.CategoryId = category.Id;
                            existingProduct.BrandId = brand.Id;
                            existingProduct.FakeSoldCount = soldCount;

                            if (discountDto != null)
                            {
                                if (existingProduct.Discount != null)
                                {
                                    _mapper.Map(discountDto, existingProduct.Discount);
                                }
                                else
                                {
                                    existingProduct.Discount = _mapper.Map<Discount>(discountDto);
                                    existingProduct.Discount.Product = existingProduct;
                                    _context.Discounts.Add(existingProduct.Discount);
                                }
                            }
                            else
                            {
                                if (existingProduct.Discount != null)
                                {
                                    _context.Discounts.Remove(existingProduct.Discount);
                                    existingProduct.Discount = null;
                                }
                            }

                            _context.Products.Update(existingProduct);
                        }
                        else
                        {
                            // إضافة منتج جديد
                            var dto = new CreateProductDto
                            {
                                Name = name,
                                Description = description,
                                Price = price,
                                StockQuantity = stockQuantity,
                                SKU = sku,
                                IsActive = isActive,
                                CategoryId = category.Id,
                                BrandId = brand.Id,
                                Discount = discountDto,
                                ImageFiles = null,
                                ImageUrls = null,
                                SoldCount = soldCount
                            };

                            productDtos.Add(dto);

                            var product = _mapper.Map<Product>(dto);

                            if (product.Discount != null)
                            {
                                product.Discount.Product = product;
                                _context.Discounts.Add(product.Discount);
                            }

                            _context.Products.Add(product);
                        }
                    }
                    catch (Exception innerEx)
                    {
                        _logger.LogWarning(innerEx, "خطأ أثناء معالجة صف في ملف الإكسل");
                        continue;
                    }
                }

                await _context.SaveChangesAsync();

                return new ApiResponse<List<CreateProductDto>>(200, $"تم استيراد وتحديث المنتجات بنجاح. عدد المنتجات الجديدة: {productDtos.Count}", productDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء استيراد المنتجات من Excel");
                return new ApiResponse<List<CreateProductDto>>(500, "حدث خطأ أثناء استيراد المنتجات");
            }
        }

        public async Task<ApiResponse<bool>> DeleteMultipleProductsAsync(List<int> ids)
        {
            try
            {
                if (ids == null || !ids.Any())
                    return new ApiResponse<bool>(400, "يجب تحديد المنتجات المطلوب حذفها");

                var products = await _context.Products
                    .Include(p => p.Images)
                    .Where(p => ids.Contains(p.Id))
                    .ToListAsync();

                if (!products.Any())
                    return new ApiResponse<bool>(404, "لم يتم العثور على أي منتجات");

                _context.Products.RemoveRange(products);
                await _context.SaveChangesAsync();

                _logger.LogInformation("تم حذف {Count} منتج بنجاح", products.Count);
                return new ApiResponse<bool>(200, "تم حذف المنتجات بنجاح", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء حذف مجموعة من المنتجات");
                return new ApiResponse<bool>(500, "حدث خطأ أثناء حذف المنتجات");
            }
        }


    }
}

