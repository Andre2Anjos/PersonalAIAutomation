using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PersonalAIAutomation.Api.Interfaces;

namespace PersonalAIAutomation.Api.Adapters;

public class SystemProcessExecutor : IProcessExecutor
{
    public async Task<bool> ExecuteAsync(ProcessStartInfo startInfo, TimeSpan timeout)
    {
        Process? process;
        try
        {
            process = Process.Start(startInfo);
            if (process == null) return false;
        }
        catch
        {
            return false;
        }

        using var cts = new CancellationTokenSource(timeout);
        
        try
        {
            await process.WaitForExitAsync(cts.Token);
            var success = process.ExitCode == 0;
            process.Dispose();
            return success;
        }
        catch (OperationCanceledException)
        {
            _ = Task.Run(async () => 
            {
                try { await process.WaitForExitAsync(); }
                catch { }
                finally { process.Dispose(); }
            });
            return true;
        }
    }

    public async Task<(bool Success, string Output)> ExecuteAndWaitAsync(ProcessStartInfo startInfo)
    {
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;

        Process? process;
        try
        {
            process = Process.Start(startInfo);
            if (process == null) return (false, "");
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();
        
        var output = await outputTask;
        var error = await errorTask;
        
        var success = process.ExitCode == 0;
        process.Dispose();

        return (success, string.IsNullOrWhiteSpace(output) ? error : output);
    }
}
