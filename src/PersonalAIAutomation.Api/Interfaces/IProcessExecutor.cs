using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace PersonalAIAutomation.Api.Interfaces;

public interface IProcessExecutor
{
    Task<bool> ExecuteAsync(ProcessStartInfo startInfo, TimeSpan timeout);
    Task<(bool Success, string Output)> ExecuteAndWaitAsync(ProcessStartInfo startInfo);
}
