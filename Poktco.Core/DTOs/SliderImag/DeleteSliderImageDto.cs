using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.DTOs.SliderImag
{
    public class DeleteSliderImageDto
    {
        public int Id { get; set; }         // image id
        public int SliderId { get; set; }   // slider id 
    }

}
