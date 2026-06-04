using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PersonalAIAutomation.Api.DTOs;
using PersonalAIAutomation.Api.Services;

namespace PersonalAIAutomation.Api.Endpoints;

public static class AiEndpoints
{
    public static void MapAiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/ai/promptAsync", async (AiAutomationRequest request, AiOrchestratorService orchestrator) =>
        {
            if (string.IsNullOrWhiteSpace(request.Engine) || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return Results.BadRequest(new AiAutomationResponse("Engine and Prompt are required.", "Error"));
            }

            try
            {
                var success = await orchestrator.EnqueueExecutionAsync(request.Engine, request.Prompt);
                
                if (success)
                {
                    return Results.Accepted("", new AiAutomationResponse($"Processing started successfully on engine '{request.Engine}'.", "Started"));
                }
                else
                {
                    return Results.BadRequest(new AiAutomationResponse($"Failed to start or execute engine '{request.Engine}'.", "Error"));
                }
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new AiAutomationResponse(ex.Message, "Error"));
            }
        });

        app.MapPost("/api/ai/prompt", async (AiAutomationRequest request, AiOrchestratorService orchestrator) =>
        {
            if (string.IsNullOrWhiteSpace(request.Engine) || string.IsNullOrWhiteSpace(request.Prompt))
            {
                return Results.BadRequest(new AiAutomationResponse("Engine and Prompt are required.", "Error"));
            }

            try
            {
                var result = await orchestrator.ExecutePromptAsync(request.Engine, request.Prompt);
                
                if (result.Success)
                {
                    return Results.Ok(new AiAutomationResponse(result.Output, "Completed"));
                }
                else
                {
                    return Results.BadRequest(new AiAutomationResponse($"Failed to execute engine '{request.Engine}'. Output: {result.Output}", "Error"));
                }
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new AiAutomationResponse(ex.Message, "Error"));
            }
        });
    }
}
