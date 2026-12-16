using System;
public class ReportMenu{   // Class to handle the report menu functionality
 private List<LogEntry> logs;

    public ReportMenu(List<LogEntry> logs)
    {
        this.logs = logs;
    }
    public void ReportMenu1()
    {
        while (true)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine("Report Menu:");
            Console.WriteLine("1. Generate Report");
            Console.WriteLine("2. Clear Report Logs");
            Console.WriteLine("3. Back to Main Menu");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    GenerateReport();
                    break;
                case "2":
                    ClearReportLogs();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    public void GenerateReport()
    {
        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine("Generating report...");
        
        var logLevelCounts = logs.GroupBy(log => log.LogLevel)
                                 .Select(group => new { LogLevel = group.Key, Count = group.Count() })
                                 .ToList();
        
        Console.WriteLine("Log Level Report:");
        
        foreach (var logLevelCount in logLevelCounts)
        {
            Console.WriteLine($"Log Level: {logLevelCount.LogLevel}, Count: {logLevelCount.Count}");
        }
          //  File.AppendAllText("LogReport.txt", $"Log Level: {logLevelCount.LogLevel}, Count: {logLevelCount.Count}\n");
            string report = "LOG REPORT\n";
            report += $"Total logs: {logs.Count}\n";
            report += $"Report generated: {DateTime.Now}";

            var ErrorLogs = logs.Where(log => log.LogLevel == "ERROR").ToList();
            if (ErrorLogs.Count > 0)
            {
                report += "\n\nError Logs:\n";
                foreach (var errorLog in ErrorLogs)
                {
                    report += $"Timestamp: {errorLog.Timestamp}, Message: {errorLog.Message}\n";
                }
            }
            else
            {
                report += "\n\nNo error logs found.";
            }   

            var WarningLogs = logs.Where(log => log.LogLevel == "WARNING").ToList();
            if (WarningLogs.Count > 0)
            {
                report += "\n\nWarning Logs:\n";
                foreach (var warningLog in WarningLogs)
                {
                    report += $"Timestamp: {warningLog.Timestamp}, Message: {warningLog.Message}\n";
                }
            }
            else
            {
                report += "\n\nNo warning logs found.";
            }

            var DebugLogs = logs.Where(log => log.LogLevel == "DEBUG").ToList();
            if (DebugLogs.Count > 0)
            {
                report += "\n\nDebug Logs:\n";
                foreach (var debugLog in DebugLogs)
                {
                    report += $"Timestamp: {debugLog.Timestamp}, Message: {debugLog.Message}\n";
                }
            }
            else
            {
                report += "\n\nNo debug logs found.";
            }

        
            File.WriteAllText("LogReport.txt", report.ToString());
            Console.WriteLine($"Report saved to LogReport.txt");
    }
    public void ClearReportLogs()
    {
        if(IsEmptyLogReportFile())
        {
            Console.WriteLine("Log file is already empty.");
            return;
        }
        else
        {
            File.WriteAllText("LogReport.txt", string.Empty);
            Console.WriteLine("Log file cleared successfully.");
        }
    }

    public bool IsEmptyLogReportFile()
    {
        string empty = File.ReadAllText("LogReport.txt");

        if (string.IsNullOrWhiteSpace(empty))
        {
            return true;
        }
        else
        {
            return false;
        }

    }
}


