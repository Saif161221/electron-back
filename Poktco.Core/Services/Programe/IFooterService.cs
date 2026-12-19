using Poktco.Core.Common;
using Poktco.Core.DTOs.Footer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Poktco.Core.Services.Programe
{
    public interface IFooterService
    {
        Task<ApiResponse<FooterDto>> GetFooterAsync();
        Task<ApiResponse<FooterDto>> CreateFooterAsync(CreateFooterDto dto);
        Task<ApiResponse<FooterDto>> UpdateFooterAsync(int id, UpdateFooterDto dto);
        Task<ApiResponse<bool>> DeleteFooterAsync();
        //Task<ApiResponse<FooterDto>> UpdateFooterTogglesAsync(FooterToggleDto dto);
        Task<ApiResponse<FooterDto>> UpdateFooterTogglesAsync(int id, FooterToggleDto dto);

    }
}
