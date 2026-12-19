using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Categories;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Repository.Services.Programe.Admin
{
    public class AdminCategoryService : IAdminCategoryService
    {
        private readonly StoreContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        private readonly ILogger<AdminCategoryService> _logger;

        public AdminCategoryService(StoreContext context, IMapper mapper, IFileService fileService, ILogger<AdminCategoryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task<ApiResponse<int>> CreateCategoryAsync(CreateCategoryDto dto)
        {
            try
            {
                var image = new Image();

                if (dto.ImageFile != null)
                {
                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "Categories");
                    if (!result.Success)
                        return new ApiResponse<int>(400, result.Message);

                    image.ImageLink = $"/Images/Categories/{result.FileName}";
                }
                else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                {
                    image.ImageLink = dto.ImageUrl;
                }

                var category = _mapper.Map<Category>(dto);
                category.Image = image;

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Category created. Id: {CategoryId}, Name: {CategoryName}", category.Id, category.Name);

                return new ApiResponse<int>(200, "Category created successfully", category.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating category.");
                return new ApiResponse<int>(500, "An error occurred while creating the category.");
            }
        }

        public async Task<ApiResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto dto)
        {
            try
            {
                var category = await _context.Categories.Include(c => c.Image).FirstOrDefaultAsync(c => c.Id == dto.Id);
                if (category == null)
                {
                    _logger.LogWarning("Category not found. Id: {CategoryId}", dto.Id);
                    return new ApiResponse<bool>(404, "Category not found.");
                }

                // Update name and description
                category.Name = dto.Name;
                category.Description = dto.Description;

                if (dto.ImageFile != null)
                {
                    // Delete old image if local
                    if (category.Image != null && category.Image.ImageLink?.StartsWith("/Images/Categories/") == true)
                    {
                        var oldFileName = Path.GetFileName(category.Image.ImageLink);
                        await _fileService.DeleteImageAsync(oldFileName, "Categories");

                        _context.Images.Remove(category.Image);
                    }

                    var result = await _fileService.SaveImageAsync(dto.ImageFile, "Categories");
                    if (!result.Success)
                        return new ApiResponse<bool>(400, result.Message);

                    var newImage = new Image { ImageLink = $"/Images/Categories/{result.FileName}" };
                    category.Image = newImage;
                }
                else if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
                {
                    // Just update image URL
                    if (category.Image == null)
                        category.Image = new Image();

                    category.Image.ImageLink = dto.ImageUrl;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Category updated. Id: {CategoryId}, Name: {CategoryName}", category.Id, category.Name);

                return new ApiResponse<bool>(200, "Category updated successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating category. Id: {CategoryId}", dto.Id);
                return new ApiResponse<bool>(500, "An error occurred while updating the category.");
            }
        }


        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _context.Categories.Include(c => c.Image).FirstOrDefaultAsync(c => c.Id == id);
                if (category == null)
                {
                    _logger.LogWarning("Category not found for deletion. Id: {CategoryId}", id);
                    return new ApiResponse<bool>(404, "Category not found.");
                }

                // Delete image file if local
                if (category.Image != null && category.Image.ImageLink?.StartsWith("/Images/Categories/") == true)
                {
                    var oldFileName = Path.GetFileName(category.Image.ImageLink);
                    await _fileService.DeleteImageAsync(oldFileName, "Categories");

                    _context.Images.Remove(category.Image);
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Category deleted. Id: {CategoryId}", id);
                return new ApiResponse<bool>(200, "Category deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting category. Id: {CategoryId}", id);
                return new ApiResponse<bool>(500, "An error occurred while deleting the category.");
            }
        }

    }
}
