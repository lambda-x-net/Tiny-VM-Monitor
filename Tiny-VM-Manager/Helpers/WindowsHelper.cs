using System.Diagnostics;
using System.Runtime.Versioning;

namespace Tiny_VM_Manager.Helpers;

[SupportedOSPlatform("windows")]
public class WindowsHelper
{
    private const string APPNAME = "TinyVMManager";
    private const string LOG_FILENAME = "ErrorLogs.txt";

    private string StartupPath { get; set; }
    private string ExecutablePath { get; set; }

    public WindowsHelper()
    {
        StartupPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        if (string.IsNullOrEmpty(StartupPath))
            throw new Exception("Can not load user's Startup folder.");

        ExecutablePath = Application.ExecutablePath;
        if (string.IsNullOrEmpty(ExecutablePath))
            throw new Exception("Can not load Tiny-VM-Manager's executable path.");
    }

    public bool GetStartUpState()
    {
        var result = RunProcess("schtasks", $"/query /tn \"{APPNAME}\"");
        return result.ExitCode == 0;
    }

    public void SetStartupState(bool startupValue)
    {
        if (startupValue)
        {
            var args = $"/create /tn \"{APPNAME}\" /tr \"\\\"{ExecutablePath}\\\"\" /sc onlogon /rl highest /f";
            var result = RunProcess("schtasks", args);
            if (result.ExitCode != 0)
                throw new InvalidOperationException(
                    $"Failed to create scheduled task (exit {result.ExitCode}): {result.Error}");
        }
        else
        {
            var result = RunProcess("schtasks", $"/delete /tn \"{APPNAME}\" /f");
            if (result.ExitCode != 0 && result.ExitCode != 1)
                throw new InvalidOperationException(
                    $"Failed to delete scheduled task (exit {result.ExitCode}): {result.Error}");
        }
    }

    private static (int ExitCode, string Output, string Error) RunProcess(string fileName, string arguments)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException($"Failed to start process: {fileName}");

        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, output, error);
    }

    public static void WriteToLog(string message)
    {
        if (string.IsNullOrEmpty(message)) return;

        string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ": " + message + Environment.NewLine;
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LOG_FILENAME);
        File.AppendAllText(filePath, text);
    }
}