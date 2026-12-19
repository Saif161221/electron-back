using Poktco.Core.DTOs.SliderImag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.Slider
{
    public class SliderWithImagesDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public List<SliderImageDto> Images { get; set; } = new();
    }
}
