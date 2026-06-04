using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Moq;
using PersonalAIAutomation.Api.Adapters;
using PersonalAIAutomation.Api.Interfaces;
using Xunit;

namespace PersonalAIAutomation.Tests;

public class AntigravityCliAdapterTests
{
    [Fact]
    public async Task EnqueuePromptAsync_ShouldCallProcessExecutor_WithCorrectArgumentsAndTimeout()
    {
        // Arrange
        var processExecutorMock = new Mock<IProcessExecutor>();
        processExecutorMock
            .Setup(p => p.ExecuteAsync(It.IsAny<ProcessStartInfo>(), It.IsAny<TimeSpan>()))
            .ReturnsAsync(true);

        var adapter = new AntigravityCliAdapter(processExecutorMock.Object);
        var prompt = "make me a sandwich";

        // Act
        var result = await adapter.EnqueuePromptAsync(prompt);

        // Assert
        Assert.True(result);
        processExecutorMock.Verify(p => p.ExecuteAsync(It.Is<ProcessStartInfo>(info =>
            info.FileName == "agy" &&
            info.Arguments == $"-p \"{prompt}\" --dangerously-skip-permissions" &&
            info.UseShellExecute == false &&
            info.CreateNoWindow == true
        ), TimeSpan.FromSeconds(10)), Times.Once);
    }

    [Fact]
    public async Task ExecutePromptAndWaitAsync_ShouldCallProcessExecutor_WithCorrectArguments()
    {
        // Arrange
        var processExecutorMock = new Mock<IProcessExecutor>();
        processExecutorMock
            .Setup(p => p.ExecuteAndWaitAsync(It.IsAny<ProcessStartInfo>()))
            .ReturnsAsync((true, "test output"));

        var adapter = new AntigravityCliAdapter(processExecutorMock.Object);
        var prompt = "test wait prompt";

        // Act
        var result = await adapter.ExecutePromptAndWaitAsync(prompt);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("test output", result.Output);
        processExecutorMock.Verify(p => p.ExecuteAndWaitAsync(It.Is<ProcessStartInfo>(info =>
            info.FileName == "agy" &&
            info.Arguments == $"-p \"{prompt}\" --dangerously-skip-permissions" &&
            info.UseShellExecute == false &&
            info.CreateNoWindow == true
        )), Times.Once);
    }
}
