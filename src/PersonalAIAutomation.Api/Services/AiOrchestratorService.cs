using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PersonalAIAutomation.Api.Interfaces;

namespace PersonalAIAutomation.Api.Services;

public class AiOrchestratorService
{
    private readonly IEnumerable<IAiEngineAdapter> _adapters;
    private readonly ILogger<AiOrchestratorService> _logger;
    private readonly ISessionManager _sessionManager;

    public AiOrchestratorService(IEnumerable<IAiEngineAdapter> adapters, ILogger<AiOrchestratorService> logger, ISessionManager sessionManager)
    {
        _adapters = adapters;
        _logger = logger;
        _sessionManager = sessionManager;
    }

    public async Task<bool> EnqueueExecutionAsync(string engineName, string prompt)
    {
        var adapter = _adapters.FirstOrDefault(a => a.EngineName.Equals(engineName, StringComparison.OrdinalIgnoreCase));

        if (adapter == null)
        {
            throw new ArgumentException($"AI Engine '{engineName}' is not supported.", nameof(engineName));
        }

        try
        {
            _logger.LogInformation("Starting execution for engine {EngineName}.", adapter.EngineName);
            await _sessionManager.AppendUserMessageAsync(prompt);
            var success = await adapter.EnqueuePromptAsync(prompt);
            
            if (success)
            {
                _logger.LogInformation("Execution for engine {EngineName} started successfully.", adapter.EngineName);
            }
            else
            {
                _logger.LogWarning("Execution for engine {EngineName} failed to start or exited with an error.", adapter.EngineName);
            }
            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during execution for engine {EngineName}.", adapter.EngineName);
            return false;
        }
    }

    public async Task<(bool Success, string Output)> ExecutePromptAsync(string engineName, string prompt)
    {
        var adapter = _adapters.FirstOrDefault(a => a.EngineName.Equals(engineName, StringComparison.OrdinalIgnoreCase));

        if (adapter == null)
        {
            throw new ArgumentException($"AI Engine '{engineName}' is not supported.", nameof(engineName));
        }

        try
        {
            _logger.LogInformation("Starting execution for engine {EngineName}.", adapter.EngineName);

            // Adiciona a mensagem do usuário na sessão
            await _sessionManager.AppendUserMessageAsync(prompt);

            // Gera os caminhos absolutos
            var rootDir = Directory.GetCurrentDirectory();
            var sessionFilePath = Path.Combine(rootDir, "sessao.md");
            var responseFilePath = Path.Combine(rootDir, "resposta.txt");

            // Constrói o Super Prompt
            var superPrompt = $"Leia o histórico da nossa conversa no arquivo '{sessionFilePath}'. Responda à última pergunta do usuário considerando este contexto. Caso a tarefa solicite criar um arquio, fala e responda o que foi feito. Ao finalizar, salve a sua resposta (não o artefato gerado) final EXCLUSIVAMENTE dentro do arquivo '{responseFilePath}'. Não adicione formatações de bloco de código no arquivo de texto, apenas o conteúdo.";

            // Aciona o Adapter
            var result = await adapter.ExecutePromptAndWaitAsync(superPrompt);
            
            string conteudoResposta = string.Empty;
            if (result.Success && File.Exists(responseFilePath))
            {
                conteudoResposta = await File.ReadAllTextAsync(responseFilePath);
                
                // Adiciona a resposta da IA na sessão
                await _sessionManager.AppendAiMessageAsync(conteudoResposta);
                
                // Limpa o arquivo de resposta
                File.Delete(responseFilePath);
                
                _logger.LogInformation("Execution for engine {EngineName} completed successfully.", adapter.EngineName);
            }
            else
            {
                _logger.LogWarning("Execution for engine {EngineName} exited with an error or without output.", adapter.EngineName);
                conteudoResposta = string.IsNullOrWhiteSpace(result.Output) ? "No response output file was found or generated." : result.Output;
            }

            return (result.Success, conteudoResposta);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during execution for engine {EngineName}.", adapter.EngineName);
            return (false, ex.Message);
        }
    }
}
