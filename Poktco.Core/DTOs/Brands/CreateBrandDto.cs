using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Brands
{
    public class CreateBrandDto
    {
        public string? Name { get; set; }
        public IFormFile? ImageFile { get; set; } 
        public string? ImageUrl { get; set; }     
    }
}
