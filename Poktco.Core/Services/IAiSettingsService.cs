using Poktco.Core.DTOs.Chatbot;

namespace Poktco.Core.Services
{
    public interface IAiSettingsService
    {
        Task<AiSettingsDto> GetAsync(CancellationToken cancellationToken = default);

        Task<AiSettingsDto> UpdateAsync(AiSettingsUpdateDto dto, CancellationToken cancellationToken = default);

        Task<AiSettings> GetRawAsync(CancellationToken cancellationToken = default);

        string GetStorageLocation();
    }
}
