namespace Poktco.Core.DTOs.Chatbot
{
    public class AiSettingsDto
    {
        public bool Enabled { get; set; }
        public string Provider { get; set; } = AiProviders.Gemini;
        public string Model { get; set; } = AiProviders.DefaultModel(AiProviders.Gemini);
        public string? ApiKeyMasked { get; set; }
        public bool HasApiKey { get; set; }
        public double Temperature { get; set; } = 0.6;
        public int MaxTokens { get; set; } = 1024;
        public string? SystemPrompt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class AiSettingsUpdateDto
    {
        public bool Enabled { get; set; }
        public string Provider { get; set; } = AiProviders.Gemini;
        public string Model { get; set; } = AiProviders.DefaultModel(AiProviders.Gemini);
        public string? ApiKey { get; set; }
        public bool ClearApiKey { get; set; }
        public double Temperature { get; set; } = 0.6;
        public int MaxTokens { get; set; } = 1024;
        public string? SystemPrompt { get; set; }
    }

    public class AiSettings
    {
        public bool Enabled { get; set; }
        public string Provider { get; set; } = AiProviders.Gemini;
        public string Model { get; set; } = AiProviders.DefaultModel(AiProviders.Gemini);
        public string? ApiKey { get; set; }
        public double Temperature { get; set; } = 0.6;
        public int MaxTokens { get; set; } = 1024;
        public string? SystemPrompt { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsUsable => Enabled && !string.IsNullOrWhiteSpace(ApiKey);
    }

    public static class AiProviders
    {
        public const string Gemini = "Gemini";
        public const string OpenRouter = "OpenRouter";

        public static readonly string[] All = { Gemini, OpenRouter };

        public static string DefaultModel(string? provider) =>
            string.Equals(provider, OpenRouter, StringComparison.OrdinalIgnoreCase)
                ? "openai/gpt-4o-mini"
                : "gemini-3.5-flash-lite";

        public static string Normalize(string? provider)
        {
            if (string.Equals(provider, OpenRouter, StringComparison.OrdinalIgnoreCase))
                return OpenRouter;

            return Gemini;
        }
    }
}
