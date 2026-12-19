using Poktco.Core.Common;
using Poktco.Core.DTOs.HelpService;

namespace Poktco.Core.Interfaces
{
    public interface IHelpServiceRepository
    {
        Task<ApiResponse<IEnumerable<HelpServiceDto>>> GetAllAsync();
        Task<ApiResponse<HelpServiceDto>> GetByIdAsync(int id);
        Task<ApiResponse<HelpServiceDto>> CreateAsync(CreateHelpServiceDto dto);
        Task<ApiResponse<HelpServiceDto>> UpdateAsync(int id, UpdateHelpServiceDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}