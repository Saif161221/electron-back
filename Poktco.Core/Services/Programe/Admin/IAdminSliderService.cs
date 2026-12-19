using Poktco.Core.Common;
using Poktco.Core.DTOs.Slider;
using Poktco.Core.DTOs.SliderImag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe.Admin
{
    public interface IAdminSliderService
    {
        Task<ApiResponse<int>> CreateSliderAsync(CreateSliderDto dto);
        Task<ApiResponse<bool>> UpdateSliderAsync(UpdateSliderDto dto);
        Task<ApiResponse<bool>> AddSliderImagesAsync(CreateSliderImageDto dto);
        Task<ApiResponse<bool>> UpdateSliderImageAsync(UpdateSliderImageDto dto);
        Task<ApiResponse<bool>> DeleteSliderImageAsync(DeleteSliderImageDto dto);
        Task<ApiResponse<bool>> DeleteAllSliderImagesAsync(int sliderId);
        Task<ApiResponse<bool>> DeleteSliderAsync(int sliderId);

    }
}
