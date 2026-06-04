using System.Threading.Tasks;

namespace PersonalAIAutomation.Api.Interfaces;

public interface IAiEngineAdapter
{
    string EngineName { get; }
    Task<bool> EnqueuePromptAsync(string prompt);
    Task<(bool Success, string Output)> ExecutePromptAndWaitAsync(string prompt);
}
