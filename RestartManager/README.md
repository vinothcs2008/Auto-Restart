# Restart Manager

A robust C# application to manage system restarts based on uptime.

## Features
- **Uptime Monitoring**: Checks how long the system has been running.
- **Gradual Warnings**:
  - **7-10 Days**: Friendly reminder (can be postponed).
  - **10-14 Days**: Required restart (cannot be postponed, but has a timer).
  - **14+ Days**: Critical restart (short timer, forced).
- **Headless Support**: Works safely in Task Scheduler (Session 0) by only forcing restarts if absolutely critical (>14 days).
- **Logging**: Logs all actions to `%ProgramData%\RestartManager\logs`.

## Installation
1. Compile the application (or use the provided exe).
2. Place the folder `RestartManager` in a permanent location (e.g., `C:\Program Files\RestartManager`).

## Task Scheduler Configuration
To ensure the UI is visible to users:
1. Open **Task Scheduler**.
2. Create a new Task.
3. **General** Tab:
   - Name: "Daily Restart Check"
   - Security Options: **"Run only when user is logged on"** (Crucial for UI visibility).
   - *Note: If you need it to run even when no one is logged in (to force restarts on servers), create a SECOND task set to "Run whether user is logged on or not", but know that it will only act on Critical (>14 days) uptime.*
4. **Triggers** Tab:
   - New -> On a schedule -> Daily -> At 9:00 AM (or desired time).
5. **Actions** Tab:
   - New -> Start a program -> Browse to `RestartManager.exe`.

## Troubleshooting
- Check logs at `C:\ProgramData\RestartManager\logs\RestartLog.txt`.
