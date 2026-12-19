using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Poktco.Core.Services;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Service
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        //private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private const string UploadsFolder = "Images";

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        //public async Task<(bool Success, string FileName, string Message)> SaveImageAsync(IFormFile imageFile, string subFolder)
        //{
        //    if (imageFile == null || imageFile.Length == 0)
        //        return (false, string.Empty, "No file uploaded.");

        //    var extension = Path.GetExtension(imageFile.FileName)?.ToLowerInvariant();
        //    if (!_allowedExtensions.Contains(extension))
        //        return (false, string.Empty, $"Invalid file type. Allowed types are: {string.Join(", ", _allowedExtensions)}");

        //    var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        //    var folderPath = Path.Combine(_environment.WebRootPath, UploadsFolder, subFolder);

        //    try
        //    {
        //        if (!Directory.Exists(folderPath))
        //            Directory.CreateDirectory(folderPath);

        //        var fullPath = Path.Combine(folderPath, uniqueFileName);

        //        using var stream = new FileStream(fullPath, FileMode.Create);
        //        await imageFile.CopyToAsync(stream);

        //        return (true, uniqueFileName, "Image uploaded successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return (false, string.Empty, $"An error occurred while uploading the file: {ex.Message}");
        //    }
        //}

        public async Task<(bool Success, string FileName, string Message)> SaveImageAsync(IFormFile imageFile, string subFolder)
        {
            if (imageFile == null || imageFile.Length == 0)
                return (false, string.Empty, "No file uploaded.");

            var extension = Path.GetExtension(imageFile.FileName)?.ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return (false, string.Empty, $"Invalid file type. Allowed types are: {string.Join(", ", _allowedExtensions)}");

            var uniqueFileName = $"{Guid.NewGuid()}.webp"; // نستخدم WebP بدل الامتداد الأصلي
            var folderPath = Path.Combine(_environment.WebRootPath, UploadsFolder, subFolder);

            try
            {
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var fullPath = Path.Combine(folderPath, uniqueFileName);

                using (var image = await Image.LoadAsync(imageFile.OpenReadStream()))
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Mode = ResizeMode.Max,
                        Size = new Size(800, 800) 
                    }));

                    await image.SaveAsWebpAsync(fullPath, new WebpEncoder { Quality = 80 });
                }

                return (true, uniqueFileName, "Image uploaded successfully as WebP.");
            }
            catch (Exception ex)
            {
                return (false, string.Empty, $"An error occurred while uploading the file: {ex.Message}");
            }
        }

        public async Task DeleteImageAsync(string fileName, string subFolder)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(subFolder))
                return;

            //  Protection against path traversal attacks
            if (fileName.Contains("..") || subFolder.Contains(".."))
                return;

            fileName = Path.GetFileName(fileName); 

            var filePath = Path.Combine(_environment.WebRootPath, UploadsFolder, subFolder, fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                await Task.CompletedTask;
            }
        }
    }
}
