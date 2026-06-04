using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using PersonalAIAutomation.Api.Interfaces;

namespace PersonalAIAutomation.Api.Adapters;

public class AntigravityCliAdapter : IAiEngineAdapter
{
    private readonly IProcessExecutor _processExecutor;

    public AntigravityCliAdapter(IProcessExecutor processExecutor)
    {
        _processExecutor = processExecutor;
    }

    public string EngineName => "antigravity";

    public async Task<bool> EnqueuePromptAsync(string prompt)
    {
        var startInfo = CreateStartInfo(prompt);
        return await _processExecutor.ExecuteAsync(startInfo, TimeSpan.FromSeconds(10));
    }

    public async Task<(bool Success, string Output)> ExecutePromptAndWaitAsync(string prompt)
    {
        var startInfo = CreateStartInfo(prompt);
        // Não é mais necessário usar um batch ou ler do standard output 
        // porque a saída real é processada via arquivo resposta.txt no orchestrator
        return await _processExecutor.ExecuteAndWaitAsync(startInfo);
    }

    private ProcessStartInfo CreateStartInfo(string prompt)
    {
        return new ProcessStartInfo
        {
            FileName = "agy", // Presuming 'agy' is available in PATH
            Arguments = $"-p \"{prompt}\" --dangerously-skip-permissions", // Basic quoting and permissions flag
            UseShellExecute = false,
            CreateNoWindow = true
        };
    }
}
