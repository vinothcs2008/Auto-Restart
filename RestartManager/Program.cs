using System;
using System.Windows.Forms;

namespace RestartManager
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                RunRestartLogic();
            }
            catch (Exception ex)
            {
                RestartLogic.Log($"FATAL ERROR: {ex.Message}\n{ex.StackTrace}");
            }
        }

        static void RunRestartLogic()
        {
            TimeSpan uptime = RestartLogic.GetUptime();
            double days = uptime.TotalDays;
            
            RestartLogic.Log($"Application started. System Uptime: {days:F2} days.");

            // Thresholds
            double warningDays = 7.0;
            double requiredDays = 10.0;
            double criticalDays = 14.0;

            if (days < warningDays)
            {
                RestartLogic.Log("Uptime is below warning threshold. Exiting.");
                return;
            }

            bool isInteractive = Environment.UserInteractive;
            
            // If running in Session 0 (SYSTEM/Task Scheduler non-interactive), we can't show UI.
            // We must decide to force restart or do nothing.
            // For safety, only force restart in headless mode if CRITICAL.
            if (!isInteractive)
            {
                RestartLogic.Log("Running in non-interactive mode (Session 0).");
                if (days >= criticalDays)
                {
                    RestartLogic.Log("Critical uptime reached in headless mode. Forcing restart.");
                    RestartLogic.ForceRestart(300); // 5 min warning for anyone logged in remotely?
                }
                else
                {
                    RestartLogic.Log("Uptime not critical enough for headless forced restart. Exiting.");
                }
                return;
            }

            // Interactive Mode (User logged in)
            if (days >= criticalDays)
            {
                RestartLogic.Log("Status: CRITICAL. Showing mandatory restart UI.");
                Application.Run(new MainForm(
                    "[CRITICAL] Mandatory Restart Required",
                    $"Your system has been running for {days:F1} days.\n\nFor security and performance, a restart is MANDATORY.\nPlease save your work immediately.",
                    300, // 5 minutes
                    false // No postpone
                ));
            }
            else if (days >= requiredDays)
            {
                RestartLogic.Log("Status: REQUIRED. Showing required restart UI.");
                Application.Run(new MainForm(
                    "[WARNING] Restart Required",
                    $"Your system has been running for {days:F1} days.\n\nA restart is required for updates.\nIf you do not restart now, it will be forced soon.",
                    900, // 15 minutes
                    false // No postpone (Plan said 10-14 is required. Let's make it strict but maybe allow a longer timer?)
                           // Actually, let's allow postpone for 10-14 but with a nag? 
                           // Plan said: "10-14 Days: Required. Countdown 15 mins. Auto-restart if no action."
                           // I'll stick to NO postpone button, but they can just let the timer run? 
                           // Wait, if no postpone, they MUST restart or wait for timer. That's fine.
                ));
            }
            else if (days >= warningDays)
            {
                RestartLogic.Log("Status: WARNING. Showing reminder UI.");
                Application.Run(new MainForm(
                    "[REMINDER] System Restart Recommended",
                    $"Your system has been running for {days:F1} days.\n\nPlease restart at your earliest convenience to ensure system stability.",
                    0, // No auto restart timer for warning? Or maybe just a long one?
                       // Plan said: "7-10 Days: Warning. Allow 'Snooze' (Close app)."
                       // So timer can be 0 (disabled) or just ignored.
                    true // Allow postpone
                ));
            }
        }
    }
}
