using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace RestartManager
{
    public static class RestartLogic
    {
        // P/Invoke to get system uptime in milliseconds
        [DllImport("kernel32")]
        extern static ulong GetTickCount64();

        public static TimeSpan GetUptime()
        {
            return TimeSpan.FromMilliseconds(GetTickCount64());
        }

        public static void Log(string message)
        {
            try
            {
                string logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "RestartManager", "logs");
                Directory.CreateDirectory(logPath);
                string logFile = Path.Combine(logPath, "RestartLog.txt");
                File.AppendAllText(logFile, $"{DateTime.Now}: {message}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                // Fallback to user temp if common app data fails (e.g. permission issues)
                try
                {
                    string logPath = Path.Combine(Path.GetTempPath(), "RestartManager_Logs");
                    Directory.CreateDirectory(logPath);
                    string logFile = Path.Combine(logPath, "RestartLog.txt");
                    File.AppendAllText(logFile, $"{DateTime.Now}: {message} (Fallback) - Original Error: {ex.Message}{Environment.NewLine}");
                }
                catch
                {
                    // If logging fails entirely, we can't do much.
                }
            }
        }

        public static void ForceRestart(int delaySeconds)
        {
            Log($"Initiating forced restart with delay {delaySeconds} seconds.");
            try
            {
                Process.Start(new ProcessStartInfo("shutdown", $"/r /f /t {delaySeconds}")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            catch (Exception ex)
            {
                Log($"ERROR: Failed to initiate restart: {ex.Message}");
            }
        }
    }
}
