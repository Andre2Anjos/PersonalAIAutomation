using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using PersonalAIAutomation.Api.Interfaces;
using PersonalAIAutomation.Api.Services;
using Xunit;

namespace PersonalAIAutomation.Tests;

public class AiOrchestratorServiceTests
{
    [Fact]
    public async Task EnqueueExecutionAsync_ShouldReturnTrue_WhenAdapterReturnsTrue()
    {
        // Arrange
        var adapterMock = new Mock<IAiEngineAdapter>();
        adapterMock.Setup(a => a.EngineName).Returns("testEngine");
        adapterMock.Setup(a => a.EnqueuePromptAsync(It.IsAny<string>())).ReturnsAsync(true);

        var loggerMock = new Mock<ILogger<AiOrchestratorService>>();
        var sessionManagerMock = new Mock<ISessionManager>();
        var orchestrator = new AiOrchestratorService(new[] { adapterMock.Object }, loggerMock.Object, sessionManagerMock.Object);

        // Act
        var result = await orchestrator.EnqueueExecutionAsync("testEngine", "test prompt");

        // Assert
        Assert.True(result);
        adapterMock.Verify(a => a.EnqueuePromptAsync("test prompt"), Times.Once);
        sessionManagerMock.Verify(s => s.AppendUserMessageAsync("test prompt"), Times.Once);
    }

    [Fact]
    public async Task EnqueueExecutionAsync_ShouldReturnFalse_WhenAdapterReturnsFalse()
    {
        // Arrange
        var adapterMock = new Mock<IAiEngineAdapter>();
        adapterMock.Setup(a => a.EngineName).Returns("testEngine");
        adapterMock.Setup(a => a.EnqueuePromptAsync(It.IsAny<string>())).ReturnsAsync(false);

        var loggerMock = new Mock<ILogger<AiOrchestratorService>>();
        var sessionManagerMock = new Mock<ISessionManager>();
        var orchestrator = new AiOrchestratorService(new[] { adapterMock.Object }, loggerMock.Object, sessionManagerMock.Object);

        // Act
        var result = await orchestrator.EnqueueExecutionAsync("testEngine", "test prompt");

        // Assert
        Assert.False(result);
        adapterMock.Verify(a => a.EnqueuePromptAsync("test prompt"), Times.Once);
        sessionManagerMock.Verify(s => s.AppendUserMessageAsync("test prompt"), Times.Once);
    }

    [Fact]
    public async Task EnqueueExecutionAsync_ShouldThrowArgumentException_WhenEngineDoesNotExist()
    {
        // Arrange
        var adapterMock = new Mock<IAiEngineAdapter>();
        adapterMock.Setup(a => a.EngineName).Returns("otherEngine");

        var loggerMock = new Mock<ILogger<AiOrchestratorService>>();
        var sessionManagerMock = new Mock<ISessionManager>();
        var orchestrator = new AiOrchestratorService(new[] { adapterMock.Object }, loggerMock.Object, sessionManagerMock.Object);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => orchestrator.EnqueueExecutionAsync("testEngine", "test prompt"));
    }

    [Fact]
    public async Task ExecutePromptAsync_ShouldUseSuperPromptAndCallSessionManager()
    {
        // Arrange
        var adapterMock = new Mock<IAiEngineAdapter>();
        adapterMock.Setup(a => a.EngineName).Returns("testEngine");
        adapterMock.Setup(a => a.ExecutePromptAndWaitAsync(It.IsAny<string>())).ReturnsAsync((true, "fallbackOutput"));

        var loggerMock = new Mock<ILogger<AiOrchestratorService>>();
        var sessionManagerMock = new Mock<ISessionManager>();
        var orchestrator = new AiOrchestratorService(new[] { adapterMock.Object }, loggerMock.Object, sessionManagerMock.Object);

        var prompt = "What is the meaning of life?";

        // Act
        var result = await orchestrator.ExecutePromptAsync("testEngine", prompt);

        // Assert
        sessionManagerMock.Verify(s => s.AppendUserMessageAsync(prompt), Times.Once);
        
        adapterMock.Verify(a => a.ExecutePromptAndWaitAsync(It.Is<string>(s => s.Contains("sessao.md") && s.Contains("resposta.txt"))), Times.Once);

        // Clean up any test files that might have been generated
        if (File.Exists("resposta.txt")) File.Delete("resposta.txt");
    }
}
