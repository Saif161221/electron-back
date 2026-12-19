using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Poktco.Core.DTOs.Chatbot;
using Poktco.Core.Services;

namespace Poktco.Api.Services
{
    public class AiChatClient : IAiChatClient
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AiChatClient> _logger;

        public AiChatClient(IHttpClientFactory httpClientFactory, ILogger<AiChatClient> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<string?> GenerateAsync(
            string systemPrompt,
            string userPrompt,
            AiSettings settings,
            CancellationToken cancellationToken = default)
        {
            if (settings == null || string.IsNullOrWhiteSpace(settings.ApiKey))
                return null;

            try
            {
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                linked.CancelAfter(TimeSpan.FromSeconds(45));

                return AiProviders.Normalize(settings.Provider) == AiProviders.OpenRouter
                    ? await CallOpenRouterAsync(systemPrompt, userPrompt, settings, linked.Token)
                    : await CallGeminiAsync(systemPrompt, userPrompt, settings, linked.Token);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("AI request timed out or was cancelled (provider: {Provider})", settings.Provider);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI request failed (provider: {Provider}, model: {Model})", settings.Provider, settings.Model);
                return null;
            }
        }

        private async Task<string?> CallGeminiAsync(
            string systemPrompt,
            string userPrompt,
            AiSettings settings,
            CancellationToken cancellationToken)
        {
            var model = (settings.Model ?? string.Empty).Trim();
            if (model.StartsWith("models/", StringComparison.OrdinalIgnoreCase))
                model = model["models/".Length..];
            if (string.IsNullOrWhiteSpace(model))
                model = AiProviders.DefaultModel(AiProviders.Gemini);

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Uri.EscapeDataString(model)}:generateContent";

            var body = new
            {
                systemInstruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = userPrompt } }
                    }
                },
                generationConfig = new
                {
                    temperature = settings.Temperature,
                    maxOutputTokens = settings.MaxTokens
                }
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("x-goog-api-key", settings.ApiKey);
            request.Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");

            var client = _httpClientFactory.CreateClient();
            var response = await client.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Gemini call failed with {Status}. Body: {Body}",
                    (int)response.StatusCode,
                    Truncate(content, 600));
                return null;
            }

            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            if (!root.TryGetProperty("candidates", out var candidates) ||
                candidates.ValueKind != JsonValueKind.Array ||
                candidates.GetArrayLength() == 0)
            {
                return null;
            }

            var candidate = candidates[0];
            if (!candidate.TryGetProperty("content", out var contentElement) ||
                !contentElement.TryGetProperty("parts", out var parts) ||
                parts.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            var builder = new StringBuilder();
            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var textElement))
                    builder.Append(textElement.GetString());
            }

            var text = builder.ToString().Trim();
            return text.Length == 0 ? null : text;
        }

        private async Task<string?> CallOpenRouterAsync(
            string systemPrompt,
            string userPrompt,
            AiSettings settings,
            CancellationToken cancellationToken)
        {
            const string url = "https://openrouter.ai/api/v1/chat/completions";

            var model = string.IsNullOrWhiteSpace(settings.Model)
                ? AiProviders.DefaultModel(AiProviders.OpenRouter)
                : settings.Model.Trim();

            var body = new
            {
                model,
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = settings.Temperature,
                max_tokens = settings.MaxTokens
            };

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
            request.Headers.Add("X-Title", "Poktco AI Assistant");
            request.Headers.Add("HTTP-Referer", "https://poktco.com");
            request.Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");

            var client = _httpClientFactory.CreateClient();
            var response = await client.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "OpenRouter call failed with {Status}. Body: {Body}",
                    (int)response.StatusCode,
                    Truncate(content, 600));
                return null;
            }

            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            if (!root.TryGetProperty("choices", out var choices) ||
                choices.ValueKind != JsonValueKind.Array ||
                choices.GetArrayLength() == 0)
            {
                return null;
            }

            if (!choices[0].TryGetProperty("message", out var messageElement) ||
                !messageElement.TryGetProperty("content", out var contentValue))
            {
                return null;
            }

            var text = ReadContentValue(contentValue);
            text = text.Trim();
            return text.Length == 0 ? null : text;
        }

        private static string ReadContentValue(JsonElement contentValue)
        {
            if (contentValue.ValueKind == JsonValueKind.String)
                return contentValue.GetString() ?? string.Empty;

            if (contentValue.ValueKind == JsonValueKind.Array)
            {
                var builder = new StringBuilder();
                foreach (var item in contentValue.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String)
                    {
                        builder.Append(item.GetString());
                    }
                    else if (item.ValueKind == JsonValueKind.Object &&
                             item.TryGetProperty("text", out var text))
                    {
                        builder.Append(text.GetString());
                    }
                }

                return builder.ToString();
            }

            return string.Empty;
        }

        private static string Truncate(string value, int max)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= max)
                return value ?? string.Empty;

            return value[..max] + "...";
        }
    }
}
