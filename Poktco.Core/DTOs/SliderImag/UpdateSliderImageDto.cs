using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.SliderImag
{
    public class UpdateSliderImageDto
    {
        public int Id { get; set; }

        public IFormFile? ImageFile { get; set; }
        public string? ImageUrl { get; set; }
        public string? Caption { get; set; }
        public bool IsActive { get; set; }

        public int SliderId { get; set; } 
    }
}
