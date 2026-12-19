using System.Text.Json;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Services;

namespace Poktco.Api.Services
{
    public class AiSettingsService : IAiSettingsService
    {
        private const int DefaultMaxTokens = 1024;
        private const double DefaultTemperature = 0.6;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly IConfiguration _configuration;
        private readonly ILogger<AiSettingsService> _logger;
        private readonly SemaphoreSlim _lock = new(1, 1);
        private readonly string _filePath;

        public AiSettingsService(
            IWebHostEnvironment environment,
            IConfiguration configuration,
            ILogger<AiSettingsService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _filePath = ResolveStoragePath(environment);
        }

        public string GetStorageLocation() => _filePath;

        public async Task<AiSettingsDto> GetAsync(CancellationToken cancellationToken = default)
        {
            var settings = await GetRawAsync(cancellationToken);
            return ToMaskedDto(settings);
        }

        public async Task<AiSettings> GetRawAsync(CancellationToken cancellationToken = default)
        {
            await _lock.WaitAsync(cancellationToken);
            try
            {
                return await LoadUnlockedAsync(cancellationToken);
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<AiSettingsDto> UpdateAsync(AiSettingsUpdateDto dto, CancellationToken cancellationToken = default)
        {
            await _lock.WaitAsync(cancellationToken);
            try
            {
                var current = await LoadUnlockedAsync(cancellationToken);

                current.Enabled = dto.Enabled;
                current.Provider = AiProviders.Normalize(dto.Provider);
                current.Model = string.IsNullOrWhiteSpace(dto.Model)
                    ? AiProviders.DefaultModel(current.Provider)
                    : dto.Model.Trim();

                if (dto.ClearApiKey)
                {
                    current.ApiKey = null;
                }
                else if (!string.IsNullOrWhiteSpace(dto.ApiKey) && !IsMasked(dto.ApiKey))
                {
                    current.ApiKey = dto.ApiKey.Trim();
                }

                current.Temperature = dto.Temperature;
                current.MaxTokens = dto.MaxTokens;
                current.SystemPrompt = string.IsNullOrWhiteSpace(dto.SystemPrompt) ? null : dto.SystemPrompt.Trim();
                current.UpdatedAt = DateTime.UtcNow;

                Normalize(current);

                await PersistUnlockedAsync(current, cancellationToken);
                return ToMaskedDto(current);
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task<AiSettings> LoadUnlockedAsync(CancellationToken cancellationToken)
        {
            var settings = await TryReadUnlockedAsync(cancellationToken);

            if (settings == null)
            {
                settings = BuildFromConfiguration();
                Normalize(settings);

                try
                {
                    await PersistUnlockedAsync(settings, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Could not persist the default AI settings to {Path}", _filePath);
                }
            }

            Normalize(settings);
            return settings;
        }

        private async Task<AiSettings?> TryReadUnlockedAsync(CancellationToken cancellationToken)
        {
            try
            {
                if (!File.Exists(_filePath))
                    return null;

                var json = await File.ReadAllTextAsync(_filePath, cancellationToken);
                if (string.IsNullOrWhiteSpace(json))
                    return null;

                return JsonSerializer.Deserialize<AiSettings>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not read AI settings from {Path}", _filePath);
                return null;
            }
        }

        private async Task PersistUnlockedAsync(AiSettings settings, CancellationToken cancellationToken)
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var json = JsonSerializer.Serialize(settings, JsonOptions);
            await File.WriteAllTextAsync(_filePath, json, cancellationToken);
        }

        private AiSettings BuildFromConfiguration()
        {
            var provider = AiProviders.Normalize(_configuration["AI:Provider"]);

            return new AiSettings
            {
                Enabled = _configuration.GetValue("AI:Enabled", false),
                Provider = provider,
                Model = _configuration["AI:Model"] ?? AiProviders.DefaultModel(provider),
                ApiKey = _configuration["AI:ApiKey"],
                Temperature = _configuration.GetValue("AI:Temperature", DefaultTemperature),
                MaxTokens = _configuration.GetValue("AI:MaxTokens", DefaultMaxTokens),
                SystemPrompt = _configuration["AI:SystemPrompt"],
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static void Normalize(AiSettings settings)
        {
            settings.Provider = AiProviders.Normalize(settings.Provider);

            if (string.IsNullOrWhiteSpace(settings.Model))
                settings.Model = AiProviders.DefaultModel(settings.Provider);

            settings.Model = settings.Model.Trim();

            if (settings.Provider == AiProviders.Gemini &&
                (settings.Model.StartsWith("gemini-1.", StringComparison.OrdinalIgnoreCase) ||
                 settings.Model.StartsWith("gemini-2.", StringComparison.OrdinalIgnoreCase)))
            {
                settings.Model = AiProviders.DefaultModel(AiProviders.Gemini);
            }

            if (settings.Temperature < 0)
                settings.Temperature = 0;
            if (settings.Temperature > 2)
                settings.Temperature = 2;

            if (settings.MaxTokens < 64)
                settings.MaxTokens = 64;
            if (settings.MaxTokens > 8192)
                settings.MaxTokens = 8192;

            if (settings.SystemPrompt != null && settings.SystemPrompt.Length > 6000)
                settings.SystemPrompt = settings.SystemPrompt[..6000];

            if (settings.ApiKey != null)
                settings.ApiKey = settings.ApiKey.Trim();
        }

        private static bool IsMasked(string value) =>
            value.Contains('•') || value.Contains('*');

        private static AiSettingsDto ToMaskedDto(AiSettings settings)
        {
            var key = settings.ApiKey;
            string? masked = null;

            if (!string.IsNullOrWhiteSpace(key))
            {
                masked = key.Length <= 4 ? "••••" : $"••••{key[^4..]}";
            }

            return new AiSettingsDto
            {
                Enabled = settings.Enabled,
                Provider = settings.Provider,
                Model = settings.Model,
                ApiKeyMasked = masked,
                HasApiKey = !string.IsNullOrWhiteSpace(key),
                Temperature = settings.Temperature,
                MaxTokens = settings.MaxTokens,
                SystemPrompt = settings.SystemPrompt,
                UpdatedAt = settings.UpdatedAt
            };
        }

        private static string ResolveStoragePath(IWebHostEnvironment environment)
        {
            var candidates = new[]
            {
                Path.Combine(environment.ContentRootPath, "App_Data"),
                Path.Combine(AppContext.BaseDirectory, "App_Data"),
                Path.Combine(Path.GetTempPath(), "Poktco", "App_Data")
            };

            foreach (var directory in candidates)
            {
                try
                {
                    Directory.CreateDirectory(directory);

                    var probe = Path.Combine(directory, $".write-test-{Guid.NewGuid():N}");
                    File.WriteAllText(probe, "ok");
                    File.Delete(probe);

                    return Path.Combine(directory, "ai-settings.json");
                }
                catch
                {
                }
            }

            return Path.Combine(Path.GetTempPath(), "poktco-ai-settings.json");
        }
    }
}
