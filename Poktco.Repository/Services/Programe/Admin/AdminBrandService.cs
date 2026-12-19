using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Brands;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Repository.Data.Context;
using System;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminBrandService : IAdminBrandService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILogger<AdminBrandService> _logger;

        public AdminBrandService(StoreContext context, IMapper mapper, IFileService fileService, ILogger<AdminBrandService> logger)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateBrandAsync(CreateBrandDto dto)
        {
            try
            {
                var image = new Image();

                if (dto.ImageFile != null)
                {
                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "Brands");
                    if (!result.Success)
                        return new ApiResponse<int>(400, result.Message);

                    image.ImageLink = $"/Images/Brands/{result.FileName}";
                }
                else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                {
                    image.ImageLink = dto.ImageUrl;
                }

                var brand = _mapper.Map<Brand>(dto);
                brand.Image = image;

                _context.Brands.Add(brand);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Brand created successfully. Id: {BrandId}, Name: {BrandName}", brand.Id, brand.Name);

                return new ApiResponse<int>(200, "Brand created successfully", brand.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating brand. Name: {BrandName}", dto.Name);
                return new ApiResponse<int>(500, "An error occurred while creating the brand.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateBrandAsync(int id, UpdateBrandDto dto)
        {
            try
            {
                var brand = await _context.Brands.Include(b => b.Image).FirstOrDefaultAsync(b => b.Id == id);
                if (brand == null)
                {
                    _logger.LogWarning("Brand not found for update. Id: {BrandId}", id);
                    return new ApiResponse<bool>(404, "Brand not found.");
                }

                // update name
                brand.Name = dto.Name;

                if (dto.ImageFile != null)
                {
                    // delete old local image if exists
                    if (brand.Image != null && brand.Image.ImageLink?.StartsWith("/Images/Brands/") == true)
                    {
                        var oldFileName = Path.GetFileName(brand.Image.ImageLink);
                        await _fileService.DeleteImageAsync(oldFileName, "Brands");

                        _context.Images.Remove(brand.Image);
                    }

                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "Brands");
                    if (!result.Success)
                        return new ApiResponse<bool>(400, result.Message);

                    var newImage = new Image { ImageLink = $"/Images/Brands/{result.FileName}" };
                    brand.Image = newImage;
                }
                else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                {
                    if (brand.Image == null)
                        brand.Image = new Image();

                    brand.Image.ImageLink = dto.ImageUrl;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Brand updated successfully. Id: {BrandId}, Name: {BrandName}", brand.Id, brand.Name);

                return new ApiResponse<bool>(200, "Brand updated successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating brand. Id: {BrandId}", id);
                return new ApiResponse<bool>(500, "An error occurred while updating the brand.");
            }
        }

        public async Task<ApiResponse<bool>> DeleteBrandAsync(int id)
        {
            try
            {
                var brand = await _context.Brands.Include(b => b.Image).FirstOrDefaultAsync(b => b.Id == id);
                if (brand == null)
                {
                    _logger.LogWarning("Brand not found for deletion. Id: {BrandId}", id);
                    return new ApiResponse<bool>(404, "Brand not found.");
                }

                // delete image file if stored locally
                if (brand.Image != null && brand.Image.ImageLink?.StartsWith("/Images/Brands/") == true)
                {
                    var oldFileName = Path.GetFileName(brand.Image.ImageLink);
                    await _fileService.DeleteImageAsync(oldFileName, "Brands");

                    _context.Images.Remove(brand.Image);
                }

                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Brand deleted successfully. Id: {BrandId}", id);

                return new ApiResponse<bool>(200, "Brand deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting brand. Id: {BrandId}", id);
                return new ApiResponse<bool>(500, "An error occurred while deleting the brand.");
            }
        }
    }
}
