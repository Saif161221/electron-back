using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services
{
    public interface IFileService
    {
        Task<(bool Success, string FileName, string Message)> SaveImageAsync(IFormFile imageFile, string subFolder);
        Task DeleteImageAsync(string fileName, string subFolder);

    }
}
