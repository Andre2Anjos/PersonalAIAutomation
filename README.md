# Personal AI Automation

Este é um projeto de estudos focado em criar uma API (ASP.NET Core) capaz de orquestrar chamadas para ferramentas de Inteligência Artificial via linha de comando (CLI), gerenciando estado (memória de conversa) localmente de forma *stateless*.

## Contexto

Muitos motores de IA baseados em CLI (como a ferramenta `agy` utilizada neste projeto) não mantêm o contexto da conversa entre execuções isoladas. O objetivo desta aplicação de estudo é explorar como construir um orquestrador que atue como middleware: ele recebe os *prompts* do usuário via API HTTP, injeta memória e contexto de conversas passadas e extrai a resposta final do motor.

## Arquitetura do Sistema

A aplicação segue um padrão simples com separação de responsabilidades (Adapters e Services) utilizando Injeção de Dependência no .NET 8.

### Componentes Principais:

1. **Endpoints API (`AiEndpoints.cs`)**
   - `/api/ai/promptAsync`: Endpoint assíncrono (fire-and-forget). Apenas enfileira o prompt e retorna um `HTTP 202 Accepted`.
   - `/api/ai/prompt`: Endpoint síncrono. Aguarda a execução completa do motor e devolve a resposta real gerada no corpo do response (`HTTP 200 OK`).

2. **Orquestrador (`AiOrchestratorService.cs`)**
   - É o coração do sistema. Ele intercepta o prompt do usuário e usa o `ISessionManager` para registrar a interação no histórico.
   - Constrói um "Super Prompt" orientando a CLI a ler o arquivo de histórico (`sessao.md`) e escrever sua resposta final estritamente em um arquivo designado (`resposta.txt`).
   - Após a execução, ele consome a resposta do arquivo, apaga os rastros temporários e retorna os dados.

3. **Gerenciador de Sessão (`SessionManagerService.cs`)**
   - Atua como a "memória de curto prazo" do modelo.
   - Salva o histórico de interações entre Usuário e Agente no arquivo texto `sessao.md`.
   - Possui um mecanismo de **Janela Deslizante (Sliding Window)** que trunca o arquivo mantendo apenas as últimas 10 interações. Isso evita que o arquivo cresça infinitamente, poupando limite de tokens de contexto da IA.

4. **Adapters CLI (`AntigravityCliAdapter.cs`)**
   - Implementa a interface `IAiEngineAdapter`.
   - Executa chamadas headless para o executável CLI (por exemplo, `agy -p "prompt" --dangerously-skip-permissions`).

5. **Executor de Processos (`SystemProcessExecutor.cs`)**
   - Isola a classe estática nativa `System.Diagnostics.Process`.
   - Facilita os testes de unidade permitindo mockar completamente a execução de comandos do sistema operacional (cmd/bat/sh).

## Estrutura de Pastas

```text
PersonalAIAutomation/
├── .gitignore
├── README.md
├── PersonalAIAutomation.sln
├── src/
│   └── PersonalAIAutomation.Api/
│       ├── Adapters/
│       │   ├── AntigravityCliAdapter.cs
│       │   └── SystemProcessExecutor.cs
│       ├── DTOs/
│       ├── Endpoints/
│       │   └── AiEndpoints.cs
│       ├── Interfaces/
│       │   ├── IAiEngineAdapter.cs
│       │   ├── IProcessExecutor.cs
│       │   └── ISessionManager.cs
│       ├── Services/
│       │   ├── AiOrchestratorService.cs
│       │   └── SessionManagerService.cs
│       ├── Program.cs
│       └── PersonalAIAutomation.Api.csproj
└── PersonalAIAutomation.Tests/
    ├── AiOrchestratorServiceTests.cs
    ├── AntigravityCliAdapterTests.cs
    └── PersonalAIAutomation.Tests.csproj
```


## Como Executar

O projeto pode ser executado facilmente via .NET CLI:
```bash
# Na raiz do projeto
dotnet run --project src/PersonalAIAutomation.Api
```

Você também pode executar a suíte de testes unitários:
```bash
dotnet test
```

## Arquivos Dinâmicos
A aplicação gera arquivos em tempo de execução na raiz para gerenciar contexto e respostas:
- `sessao.md` (Histórico de conversas limitadas por sliding window).
- `resposta.txt` (Arquivo temporário onde a CLI despeja seu output textual, sendo deletado após a extração).
