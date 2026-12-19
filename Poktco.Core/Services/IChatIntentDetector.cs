using Poktco.Core.Enums;

namespace Poktco.Core.Services
{
    public interface IChatIntentDetector
    {
        (ChatIntentType Intent, string Language, Dictionary<string, string> Entities) DetectIntent(string message);
        string DetectLanguage(string message);
    }
}
