// LogManager.cs
// Manages log entries, including loading, viewing, filtering, searching, generating reports, and clearing logs.
public class LogManager
{
    private List<LogEntry> logs = new List<LogEntry>();
    
    public void LoadLog()
    {
        logs.Clear();
        string[] log1 = File.ReadAllLines("TestLog.log");
        foreach (string log in log1)
        {
            string[] parts = log.Split('|', 3);
            if (parts.Length == 3)
            {
                DateTime timestamp;
                if (DateTime.TryParse(parts[0], out timestamp))
                {
                    string logLevel = parts[1];
                    string message = parts[2];
                    LogEntry logEntry = new LogEntry(timestamp, logLevel, message);
                    logs.Add(logEntry);
                }
            }
        }
    }
    public void ViewAllLogs()
    {
        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine("All Logs:");
        
        foreach (LogEntry logEntry in logs)
        {
            Console.WriteLine($"Timestamp: {logEntry.Timestamp}, Log Level: {logEntry.LogLevel}, Message: {logEntry.Message}");
        }
    }
    
    public void FilterLogs()
    {
        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine("Enter a log level to filter (INFO, WARNING, ERROR, DEBUG):");

        string filter = Console.ReadLine() ?? string.Empty;
        
                var filtered = logs.Where(log => log.LogLevel == filter).ToList();
                if (filtered.Count == 0)
                {
                    Console.WriteLine($"-----------------------------------------------------");
                    Console.WriteLine($"No logs found for Log Level: {filter}");
                }
                else
                {
                    foreach (LogEntry filteredLog in filtered)
                    {
                        Console.WriteLine($"Timestamp: {filteredLog.Timestamp}, Log Level: {filteredLog.LogLevel}, Message: {filteredLog.Message}");
                    }
                }
    }

    public void SearchMessages()
    {
        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine("Enter a keyword to search in log messages:");
        
        string keyword = Console.ReadLine() ?? string.Empty;
        
        var searchResults = logs.Where(log => log.Message.Contains(keyword)).ToList();
        
        if(searchResults.Count == 0)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine($"No logs found containing the keyword: {keyword}");
        }
        else
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine($"Logs containing the keyword '{keyword}':");
        }

        foreach (LogEntry logEntry in searchResults)
        {
            Console.WriteLine($"Timestamp: {logEntry.Timestamp}, Log Level: {logEntry.LogLevel}, Message: {logEntry.Message}");
        }
    }

    public void GenerateReport()
    {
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

    public void mostpopularLogLevel()
    {
        var mostPopularLogLevel = logs.GroupBy(log => log.LogLevel)
                                      .OrderByDescending(group => group.Count())
                                      .FirstOrDefault();

        if (mostPopularLogLevel != null)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine($"Most popular log level: {mostPopularLogLevel.Key} with {mostPopularLogLevel.Count()} occurrences.");
        }
        else
        {
            Console.WriteLine("No logs available to determine the most popular log level.");
        }
    }

}

