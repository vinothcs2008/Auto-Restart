Option Explicit

Dim objWMIService, objOS, colOS, lastBootUpTime, currentTime, uptimeDays
Dim objShell, response, logFile, logText, timeout, messageTitle, messageText

' Set logging file path
Dim LOG_FILE
LOG_FILE = CreateObject("WScript.Shell").ExpandEnvironmentStrings("%USERPROFILE%") & "\AppData\Local\RestartLog.txt"

' Get WMI object
On Error Resume Next
Set objWMIService = GetObject("winmgmts:\\.\root\CIMV2")
If Err.Number <> 0 Then
    WriteLog LOG_FILE, Now & " - ERROR: WMI Connection Failed: " & Err.Description & vbCrLf
    Err.Clear
    Wscript.Quit
End If

Set colOS = objWMIService.ExecQuery("SELECT * FROM Win32_OperatingSystem")
If Err.Number <> 0 Then
    WriteLog LOG_FILE, Now & " - ERROR: WMI Query Failed: " & Err.Description & vbCrLf
    Err.Clear
    Wscript.Quit
End If
On Error Goto 0 'disable error resume next.

For Each objOS In colOS
    lastBootUpTime = objOS.LastBootUpTime
    currentTime = Now

    ' Debugging: Check the uptimeDays value
    WriteLog LOG_FILE, Now & " - DEBUG: lastBootUpTime (WMI) = " & lastBootUpTime & vbCrLf
    WriteLog LOG_FILE, Now & " - DEBUG: currentTime = " & currentTime & vbCrLf

    uptimeDays = DateDiff("d", WMIDateStringToDate(lastBootUpTime), currentTime)
    WriteLog LOG_FILE, Now & " - DEBUG: uptimeDays = " & uptimeDays & vbCrLf

    ' Determine escalation level
    If uptimeDays >= 14 Then
        messageTitle = "[CRITICAL] Mandatory Restart in 5 Minutes!"
        messageText = "Your system has been running for " & uptimeDays & " days." & vbCrLf & vbCrLf & _
                      "For security and performance reasons, an automatic restart is scheduled in 5 minutes." & vbCrLf & _
                      "Please save your work now!" & vbCrLf & vbCrLf & _
                      "The system will restart automatically."
        timeout = 300 ' 5 minutes
        MsgBox messageText, vbCritical, messageTitle
        ForceRestart 300
        WriteLog LOG_FILE, Now & " - CRITICAL: System Forced Restart (14+ days of uptime)" & vbCrLf
    ElseIf uptimeDays >= 10 Then
        messageTitle = "[WARNING] Restart Required (Auto Restart in 5 Minutes)"
        messageText = "Your system has been running for " & uptimeDays & " days." & vbCrLf & vbCrLf & _
                      "A restart is required for security updates and performance optimization." & vbCrLf & _
                      "Please restart now to avoid disruption." & vbCrLf & vbCrLf & _
                      "Click OK to restart immediately. If ignored, the system will restart in 5 minutes."
        timeout = 300 ' 5 minutes
        MsgBox messageText, vbCritical, messageTitle
        response = MsgBox(messageText, vbOKOnly + vbCritical, messageTitle)
        If response = vbOK Then
            ForceRestart 60
            WriteLog LOG_FILE, Now & " - WARNING: User Restarted (10+ days uptime)" & vbCrLf
        Else
            ForceRestart 300
            WriteLog LOG_FILE, Now & " - WARNING: User Ignored Restart (10+ days uptime, auto restart in 5 minutes)" & vbCrLf
        End If
    ElseIf uptimeDays >= 7 Then
        messageTitle = "[REMINDER] System Restart Recommended (Auto Restart in 24 Hours)"
        messageText = "Your system has been running for " & uptimeDays & " days." & vbCrLf & vbCrLf & _
                      "To ensure performance, security updates, and system stability, a restart is recommended." & vbCrLf & _
                      "Would you like to restart now?" & vbCrLf & vbCrLf & _
                      "Click OK to restart now or Cancel to postpone. System will automatically restart in 24 hours."
        timeout = 0 ' No forced restart at this stage
        MsgBox messageText, vbInformation, messageTitle
        response = MsgBox(messageText, vbOKCancel + vbInformation, messageTitle)
        If response = vbOK Then
            ForceRestart 60
            WriteLog LOG_FILE, Now & " - Reminder: User Restarted (7+ days uptime)" & vbCrLf
        Else
            ForceRestart 86400 ' 24 hours
            WriteLog LOG_FILE, Now & " - Reminder: User Postponed Restart (7+ days uptime, auto restart in 24 hours)" & vbCrLf
        End If
    End If
Next

' Convert WMI time format to standard date/time
Function WMIDateStringToDate(dtmBootDate)
    Dim year, month, day, hour, minute, second
    year = Left(dtmBootDate, 4)
    month = Mid(dtmBootDate, 5, 2)
    day = Mid(dtmBootDate, 7, 2)
    hour = Mid(dtmBootDate, 9, 2)
    minute = Mid(dtmBootDate, 11, 2)
    second = Mid(dtmBootDate, 13, 2)
    WMIDateStringToDate = DateSerial(year, month, day) + TimeSerial(hour, minute, second)
End Function

' Function to force restart with a delay
Sub ForceRestart(delay)
    Set objShell = CreateObject("WScript.Shell")
    objShell.Run "shutdown /r /f /t " & delay, 0, False
    Set objShell = Nothing
End Sub

' Function to write logs
Sub WriteLog(filePath, logEntry)
    Dim objFSO, objFile
    Set objFSO = CreateObject("Scripting.FileSystemObject")
    If Not objFSO.FileExists(filePath) Then
        Set objFile = objFSO.CreateTextFile(filePath)
    Else
        Set objFile = objFSO.OpenTextFile(filePath, 8) ' Append mode
    End If
    objFile.WriteLine logEntry
    objFile.Close
    Set objFile = Nothing
    Set objFSO = Nothing
End Sub