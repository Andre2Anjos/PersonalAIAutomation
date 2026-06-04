using System.Threading.Tasks;

namespace PersonalAIAutomation.Api.Interfaces;

public interface ISessionManager
{
    Task AppendUserMessageAsync(string prompt);
    Task AppendAiMessageAsync(string response);
    Task<string> GetContextAsync();
}
