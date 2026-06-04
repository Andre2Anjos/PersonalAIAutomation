using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PersonalAIAutomation.Api.Interfaces;

namespace PersonalAIAutomation.Api.Services;

public class SessionManagerService : ISessionManager
{
    private readonly string _sessionFilePath;
    private const int MaxInteractions = 10;

    public SessionManagerService()
    {
        _sessionFilePath = Path.Combine(Directory.GetCurrentDirectory(), "sessao.md");
    }

    public async Task AppendUserMessageAsync(string prompt)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var message = $"\n**Usuário ({timestamp}):**\n{prompt}\n";
        await AppendMessageInternalAsync(message);
    }

    public async Task AppendAiMessageAsync(string response)
    {
        var message = $"\n**Agente:**\n{response}\n---\n";
        await AppendMessageInternalAsync(message);
    }

    public async Task<string> GetContextAsync()
    {
        if (!File.Exists(_sessionFilePath))
        {
            return string.Empty;
        }

        return await File.ReadAllTextAsync(_sessionFilePath);
    }

    private async Task AppendMessageInternalAsync(string message)
    {
        string content = "";
        if (File.Exists(_sessionFilePath))
        {
            content = await File.ReadAllTextAsync(_sessionFilePath);
        }

        content += message;

        // Sliding window: keep only the last MaxInteractions.
        // We can split the text by the separator "---" which denotes the end of an interaction (a pair of User + AI usually).
        // Since the requirement is 10 interactions (pairs), each pair ends with "---".
        
        var interactions = content.Split(new[] { "\n---\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
        
        if (interactions.Count > MaxInteractions)
        {
            interactions = interactions.Skip(interactions.Count - MaxInteractions).ToList();
            content = string.Join("\n---\n", interactions) + "\n---\n"; // Re-add the separator for the last item if it had one
            
            // Clean up formatting
            content = content.TrimStart();
        }

        await File.WriteAllTextAsync(_sessionFilePath, content);
    }
}
