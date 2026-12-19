using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Poktco.Core.Common;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Services;

namespace Poktco.Api.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class AdminChatbotSettingsController : ApiBaseController
    {
        private readonly IAiSettingsService _settingsService;
        private readonly IAiChatClient _chatClient;

        public AdminChatbotSettingsController(
            IAiSettingsService settingsService,
            IAiChatClient chatClient)
        {
            _settingsService = settingsService;
            _chatClient = chatClient;
        }

        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var settings = await _settingsService.GetAsync(cancellationToken);
            return Ok(new ApiResponse<AiSettingsDto>(200, "تم جلب إعدادات المساعد", settings));
        }

        [HttpPut]
        public async Task<IActionResult> Update(
            [FromBody] AiSettingsUpdateDto dto,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse<AiSettingsDto>(400, "بيانات غير صالحة"));

            var settings = await _settingsService.UpdateAsync(dto, cancellationToken);
            return Ok(new ApiResponse<AiSettingsDto>(200, "تم حفظ إعدادات المساعد", settings));
        }

        [HttpPost("Test")]
        public async Task<IActionResult> Test(
            [FromBody] AiSettingsUpdateDto? dto,
            CancellationToken cancellationToken)
        {
            var settings = await _settingsService.GetRawAsync(cancellationToken);

            if (dto != null)
            {
                settings.Provider = AiProviders.Normalize(dto.Provider);
                settings.Model = string.IsNullOrWhiteSpace(dto.Model)
                    ? AiProviders.DefaultModel(settings.Provider)
                    : dto.Model.Trim();
                settings.Temperature = dto.Temperature;
                settings.MaxTokens = dto.MaxTokens;

                if (dto.ClearApiKey)
                {
                    settings.ApiKey = null;
                }
                else if (!string.IsNullOrWhiteSpace(dto.ApiKey) &&
                         !dto.ApiKey.Contains('•') &&
                         !dto.ApiKey.Contains('*'))
                {
                    settings.ApiKey = dto.ApiKey.Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(settings.ApiKey))
            {
                return BadRequest(new ApiResponse<string>(400, "يرجى إدخال مفتاح API أولاً"));
            }

            var reply = await _chatClient.GenerateAsync(
                "Reply with exactly: OK",
                "Test connection. Reply with exactly: OK",
                settings,
                cancellationToken);

            if (string.IsNullOrWhiteSpace(reply))
            {
                return StatusCode(502, new ApiResponse<string>(502, "فشل الاتصال بمزوّد الذكاء الاصطناعي. تحقق من المفتاح والنموذج."));
            }

            return Ok(new ApiResponse<string>(200, "الاتصال ناجح", reply.Trim()));
        }
    }
}
