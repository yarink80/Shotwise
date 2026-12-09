using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Shotwise.App;

/// <summary>
/// Recovery from a dead WPF render channel. When the GPU driver resets (or DWM restarts) under a running process,
/// WPF's composition channel is lost for good: every later window show / move throws
/// <c>UCEERR_RENDERTHREADFAILURE (0x88980406)</c>, which used to surface as an endless stream of "Something went wrong"
/// dialogs with an unusable app. The channel cannot be repaired in-process, so the app restarts itself instead.
/// </summary>
public static class RenderFailureRecovery
{
    /// <summary>Switch given to the replacement process: wait for the old process (PID) to exit before the single-instance check.</summary>
    public const string WaitForPidSwitch = "--wait-for-pid";

    /// <summary>UCEERR_RENDERTHREADFAILURE: the WPF render thread / DWM channel is gone.</summary>
    private const int UceErrRenderThreadFailure = unchecked((int)0x88980406);

    /// <summary>A process that fails this soon after starting is not restarted again: a restart would just hit the same state (no loop).</summary>
    public static readonly TimeSpan MinUptimeForRestart = TimeSpan.FromMinutes(2);

    private static int _recoveryStarted;

    public static bool IsRenderChannelFailure(Exception? ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
            if (e.HResult == UceErrRenderThreadFailure) return true;
        return false;
    }

    /// <summary>
    /// Launches a replacement instance and returns true if one was started. Returns false when a restart is not
    /// appropriate (already restarting, or this process only just started).
    /// </summary>
    public static bool TryStartReplacement(ILogger log, TimeSpan processUptime)
    {
        if (processUptime < MinUptimeForRestart)
        {
            log.LogWarning("Render channel failed {Uptime:F0}s after start; not restarting automatically", processUptime.TotalSeconds);
            return false;
        }
        if (Interlocked.Exchange(ref _recoveryStarted, 1) == 1) return true;   // restart already under way
        try
        {
            var exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe)) { Volatile.Write(ref _recoveryStarted, 0); return false; }
            using var self = Process.GetCurrentProcess();
            var psi = new ProcessStartInfo(exe) { UseShellExecute = false };
            psi.ArgumentList.Add("--background");
            psi.ArgumentList.Add($"{WaitForPidSwitch}={self.Id}");
            Process.Start(psi)?.Dispose();
            log.LogWarning("Render channel lost (UCEERR_RENDERTHREADFAILURE); restarting Shotwise to recover");
            return true;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or System.IO.IOException)
        {
            log.LogError(ex, "Could not start a replacement Shotwise instance");
            Volatile.Write(ref _recoveryStarted, 0);
            return false;
        }
    }

    /// <summary>Removes <c>--wait-for-pid=N</c> from the arguments and, if present, waits (bounded) for that process to exit.</summary>
    public static string[] ConsumeWaitSwitch(string[] args)
    {
        var rest = new List<string>(args.Length);
        int? pid = null;
        foreach (var a in args)
        {
            if (a.StartsWith(WaitForPidSwitch + "=", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(a[(WaitForPidSwitch.Length + 1)..], out var p)) pid = p;
                continue;
            }
            rest.Add(a);
        }
        if (pid is { } id)
        {
            try
            {
                using var old = Process.GetProcessById(id);
                old.WaitForExit(TimeSpan.FromSeconds(20));
            }
            catch (ArgumentException) { /* already gone */ }
            catch (InvalidOperationException) { /* already gone */ }
            catch (System.ComponentModel.Win32Exception) { /* cannot wait: carry on, the single-instance check decides */ }
        }
        return rest.ToArray();
    }
}
