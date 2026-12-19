using Poktco.Core.Common;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface ISliderService
    {
        Task<ApiResponse<List<SliderWithImagesDto>>> GetAllSliderImagesAsync(); // For Users
        Task<ApiResponse<SliderImageDto>> GetSliderImageByIdAsync(int imageId);

        Task<ApiResponse<List<SliderDto>>> GetAllSlidersAsync();
        Task<ApiResponse<SliderDto>> GetSliderByIdAsync(int id);

    }
}
