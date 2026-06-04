using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using PersonalAIAutomation.Api.Adapters;
using PersonalAIAutomation.Api.Endpoints;
using PersonalAIAutomation.Api.Interfaces;
using PersonalAIAutomation.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IProcessExecutor, SystemProcessExecutor>();
builder.Services.AddSingleton<ISessionManager, SessionManagerService>();
builder.Services.AddTransient<IAiEngineAdapter, AntigravityCliAdapter>();
builder.Services.AddSingleton<AiOrchestratorService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapAiEndpoints();

app.Run();

public partial class Program { }

